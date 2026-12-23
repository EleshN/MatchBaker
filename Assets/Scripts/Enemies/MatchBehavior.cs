using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchBehavior : MonoBehaviour
{
    [SerializeField]
    float mwahDuration = 2f;

    [Header("Approach")]
    [SerializeField]
    float approachSpeed = 8f;

    [SerializeField]
    float sideOffset = 1f;

    [Header("Camera")]
    [SerializeField]
    float zoomedSize = 2.5f;

    [SerializeField]
    float zoomDuration = 0.5f;

    LineBehavior line;

    void Awake()
    {
        line = FindFirstObjectByType<LineBehavior>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CustomerBehavior customer = GetComponent<CustomerBehavior>();
        CustomerBehavior otherCustomer = other.gameObject.GetComponent<CustomerBehavior>();
        if (otherCustomer)
        {
            print("Gameobject " + gameObject.name + " found " + otherCustomer.gameObject.name);
            if (otherCustomer.LoverType == customer.MyType && otherCustomer.LoverFavoriteFood == customer.favoriteFood)
            {
                if (customer && customer.IsBaited() && otherCustomer && otherCustomer.IsServed())
                {
                    StartCoroutine(MwahCutscene(customer, otherCustomer));
                }
            }
        }

    }
    private void OTriggerStay2D(Collider2D collision)
    {
        CustomerBehavior customer = GetComponent<CustomerBehavior>();
        CustomerBehavior otherCustomer = collision.gameObject.GetComponent<CustomerBehavior>();
        if (otherCustomer)
        {
            print("Gameobject " + gameObject.name + " found " + otherCustomer.gameObject.name);
            if (otherCustomer.LoverType == customer.MyType && otherCustomer.LoverFavoriteFood == customer.favoriteFood)
            {
                if (customer && customer.IsBaited() && otherCustomer && otherCustomer.IsServed())
                {
                    StartCoroutine(MwahCutscene(customer, otherCustomer));
                }
            }
        }
    }

    IEnumerator MwahCutscene(CustomerBehavior customer, CustomerBehavior otherCustomer)
    {
        customer.StartMwah();
        otherCustomer.StartMwah();
        if (DialogueManager.instance)
        {
            DialogueManager.instance.SetDialogueEnabled(false);
        }
        TopDownPlayerMovement.DisableInputs();

        Vector3 spot = otherCustomer.transform.position + Vector3.right * sideOffset;
        while (customer.transform.position != spot)
        {
            customer.transform.position = Vector3.MoveTowards(customer.transform.position, spot, approachSpeed * Time.deltaTime);
            yield return null;
        }

        Camera cam = Camera.main;
        CameraFollow follow = cam ? cam.GetComponent<CameraFollow>() : null;
        Vector3 camStartPos = Vector3.zero;
        float camStartSize = 0f;
        if (cam)
        {
            if (follow)
            {
                follow.enabled = false;
            }
            camStartPos = cam.transform.position;
            camStartSize = cam.orthographicSize;

            Vector3 mid = (customer.transform.position + otherCustomer.transform.position) / 2f;
            Vector3 zoomPos = new Vector3(mid.x, mid.y, camStartPos.z);
            yield return MoveCamera(cam, camStartPos, zoomPos, camStartSize, zoomedSize);
        }

        yield return new WaitForSeconds(mwahDuration);

        if (cam)
        {
            Vector3 outPos = follow ? follow.getPos() : camStartPos;
            outPos.z = camStartPos.z;
            yield return MoveCamera(cam, cam.transform.position, outPos, cam.orthographicSize, camStartSize);
            if (follow)
            {
                follow.enabled = true;
            }
        }

        TopDownPlayerMovement.EnableInputs();
        if (DialogueManager.instance)
        {
            DialogueManager.instance.SetDialogueEnabled(true);
        }
        customer.Match();
        otherCustomer.Match();

        if (line)
        {
            line.MoveLineForward();
        }
    }

    IEnumerator MoveCamera(Camera cam, Vector3 fromPos, Vector3 toPos, float fromSize, float toSize)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = zoomDuration > 0f ? Mathf.Min(t + Time.deltaTime / zoomDuration, 1f) : 1f;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            cam.transform.position = Vector3.Lerp(fromPos, toPos, eased);
            cam.orthographicSize = Mathf.Lerp(fromSize, toSize, eased);
            yield return null;
        }
    }
}
