using UnityEngine;
using UnityEngine.UI;

public static class HudCanvas
{
    public static RectTransform Create(Transform parent, string name, Vector2 referenceResolution, int fallbackSortingOrder)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(parent, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = fallbackSortingOrder;

        DialogueManager dialogue = Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        Canvas dialogueCanvas = dialogue && dialogue.box ? dialogue.box.GetComponentInParent<Canvas>(true) : null;
        if (dialogueCanvas)
        {
            dialogueCanvas = dialogueCanvas.rootCanvas;
            canvas.renderMode = dialogueCanvas.renderMode;
            canvas.worldCamera = dialogueCanvas.worldCamera;
            canvas.planeDistance = dialogueCanvas.planeDistance;
            canvas.sortingLayerID = dialogueCanvas.sortingLayerID;
            canvas.sortingOrder = dialogueCanvas.sortingOrder - 1;
        }

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        return (RectTransform)canvasObject.transform;
    }
}
