using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public abstract class Environmental : MonoBehaviour
{
    [SerializeField]
    public EnvLayer whichLayer;
    public enum EnvLayer { BG, FG }

    [Header("Depth of field")]
    [SerializeField]
    public bool isBlurred;
    protected float maxDepth = 9; // because background is currently at 10
    protected int maxSize = 2;
    [SerializeField]
    public float thisDepth = 1;
    protected float depthRatio;
    [SerializeField]
    public Material noBlur;
    [SerializeField]
    public Material halfBlur;
    [SerializeField]
    public Material fullBlur;

    //Alpha for the foreground
    private float noBlurAlpha = .85f;
    private float BlurAlpha = .5f;

    //Initial transform scale
    //if you want to change the plant's size in the scene manually, change these variables
    ///with it
    ///Divide your final scale by the scale that's set automatically by the editor script
    ///Put the resulting value in this field
    [SerializeField]
    public float manualscalex = 1;
    [SerializeField]
    public float manualscaley = 1;
    [SerializeField]
    public float manualscalez = 1;
    [SerializeField]
    public Color defaultColor = Color.white;

    [SerializeField]
    public SerializableDictionaryStringSprite lookups;

    public abstract string getSpriteName();

    private void OnEnable()
    {
        RefreshSprite(true);
    }

    public void RefreshSprite(bool forceColliderReset)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Sprite oldSprite = spriteRenderer.sprite;

        string spriteName = getSpriteName();
        if (lookups != null && spriteName != null &&
            lookups.toDictionary().TryGetValue(spriteName, out Sprite newSprite))
        {
            spriteRenderer.sprite = newSprite;
        }

        configureSprite();

        if (forceColliderReset || spriteRenderer.sprite != oldSprite)
        {
            ResetCollider(spriteRenderer.sprite);
        }
    }

    private void ResetCollider(Sprite sprite)
    {
        PolygonCollider2D polygon = GetComponent<PolygonCollider2D>();
        //No collider, or deliberately empty: leave it alone
        if (polygon == null || polygon.pathCount == 0 || sprite == null) return;

        List<Vector2> points = new List<Vector2>();
        polygon.pathCount = sprite.GetPhysicsShapeCount();
        for (int i = 0; i < polygon.pathCount; i++)
        {
            sprite.GetPhysicsShape(i, points);
            polygon.SetPath(i, points.ToArray());
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(polygon);
            UnityEditor.EditorUtility.SetDirty(polygon);
        }
#endif
    }

    public void configureSprite()
    {
        //Change position
        if (whichLayer == EnvLayer.BG)
        {
            this.transform.position = new Vector3(this.transform.position.x,
                this.transform.position.y, 1 * thisDepth);
            GetComponent<SpriteRenderer>().color = defaultColor;
        }
        else
        {
            this.transform.position = new Vector3(this.transform.position.x,
                this.transform.position.y, -1 * thisDepth);
            //Foreground objects should be slightly transparent
            //If you need opaue ones, change alpha to 254 to avoid hitting this clause.
            if (defaultColor.a == 1)
            {
                if (!isBlurred)
                {
                    GetComponent<SpriteRenderer>().color = new Color(defaultColor.r,
                    defaultColor.g, defaultColor.b, noBlurAlpha);
                }
                else
                {
                    GetComponent<SpriteRenderer>().color = new Color(defaultColor.r,
                    defaultColor.g, defaultColor.b, BlurAlpha);
                }
            }
        }
        //Change alpha if we use a custom one
        if (defaultColor.a != 1)
        {
            GetComponent<SpriteRenderer>().color = defaultColor;
        }

        //Depth of field
        if (isBlurred)
        {
            gameObject.layer = LayerMask.NameToLayer("Blur");
            depthRatio = thisDepth / maxDepth;
            //print("ratio " + depthRatio);
            Color c = defaultColor;
            c.a = GetComponent<SpriteRenderer>().color.a;
            c.r = c.r * 0.75f;
            c.g = c.b * 0.75f;
            c.b = c.b * 0.75f;
            GetComponent<SpriteRenderer>().color = c;
            //Debug.Log("set alpha to " + (0.5f - 0.5f * (1f - depthRatio)));
            Vector3 newScale = Vector3.zero;
            if (whichLayer == EnvLayer.BG)
            {
                //Make smaller
                newScale = new Vector3(
                    1 / ((maxSize - 1) * depthRatio + 1) * manualscalex,
                    1 / ((maxSize - 1) * depthRatio + 1) * manualscaley,
                    1f * manualscalez);

            }
            else if (whichLayer == EnvLayer.FG)
            {
                //Make larger
                newScale = new Vector3(
                    ((maxSize - 1) * depthRatio + 1) * manualscalex,
                    ((maxSize - 1) * depthRatio + 1) * manualscaley,
                    1f * manualscalez);
            }
            if (depthRatio >= 0.5f)
            {
                GetComponent<SpriteRenderer>().material = fullBlur;
            }
            else
            {
                GetComponent<SpriteRenderer>().material = halfBlur;
            }
            //GetComponent<Renderer>().material.SetFloat("_BlurAmount", 0.1f * depthRatio); // Blur more for more depth
            this.transform.localScale = newScale;
            //= newScale;
        }
        else
        {
            this.transform.localScale = new Vector3(manualscalex, manualscaley, manualscalez);
            GetComponent<SpriteRenderer>().material = noBlur;
        }
    }
}