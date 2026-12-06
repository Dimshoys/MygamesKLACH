using UnityEngine;

// ===== Леска от кончика удочки к лунке =====
public partial class IrtyshGame
{
    private LineRenderer fishingLine;

    private void CreateFishingRig()
    {
        if (fishingLine != null) return;
        if (Camera.main == null) return;

        // Возвращаем прежнюю удочку-картинку (она уже создана в BuildUI).
        if (rodRect != null) rodRect.gameObject.SetActive(true);

        CreateFishingLine();
        UpdateFishingLine();
    }

    private void CreateFishingLine()
    {
        var lineGo = new GameObject("FishingLine");
        fishingLine = lineGo.AddComponent<LineRenderer>();
        fishingLine.useWorldSpace = true;
        fishingLine.positionCount = 18;
        fishingLine.startWidth = 0.012f;
        fishingLine.endWidth = 0.012f;
        fishingLine.numCapVertices = 3;
        fishingLine.numCornerVertices = 2;
        fishingLine.startColor = new Color(0.78f, 0.86f, 0.95f, 0.9f);
        fishingLine.endColor = new Color(0.6f, 0.72f, 0.85f, 0.65f);
        fishingLine.alignment = LineAlignment.View;
        fishingLine.textureMode = LineTextureMode.Stretch;
        fishingLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        fishingLine.receiveShadows = false;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        if (shader != null)
        {
            var material = new Material(shader);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.white);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            fishingLine.material = material;
        }

        fishingLine.enabled = false;
    }

    private void LateUpdate()
    {
        UpdateFishingLine();
    }

    private void UpdateFishingLine()
    {
        if (fishingLine == null) return;

        bool lineActive = fishingState == FishingState.Waiting || fishingState == FishingState.Fight;

        Camera cam = Camera.main;
        if (cam == null)
        {
            fishingLine.enabled = false;
            return;
        }

        Vector3 target = NearestHolePoint();
        target.y = 0.09f;

        if (lineActive)
        {
            Vector3 toTarget = target - cam.transform.position;
            if (Vector3.Dot(cam.transform.forward, toTarget) < 0.02f)
                lineActive = false;
        }

        if (!lineActive)
        {
            fishingLine.enabled = false;
            return;
        }

        Vector3 start = RodTipWorld(cam);
        float distance = Vector3.Distance(start, target);
        float sag = Mathf.Min(0.3f, distance * 0.055f + 0.06f);

        int count = fishingLine.positionCount;
        for (int i = 0; i < count; i++)
        {
            float t = i / (count - 1f);
            Vector3 point = Vector3.Lerp(start, target, t);
            point.y -= Mathf.Sin(t * Mathf.PI) * sag;

            if (fishingState == FishingState.Fight)
                point.x += Mathf.Sin(Time.time * 22f + t * 9f) * 0.025f * t;

            fishingLine.SetPosition(i, point);
        }

        fishingLine.enabled = true;
    }

    // Кончик удочки на экране: переводим точку спрайта удочки в мир,
    // чтобы леска начиналась ровно у кончика картинки.
    private Vector3 RodTipWorld(Camera cam)
    {
        if (rodRect != null)
        {
            float w = rodRect.rect.width;
            float h = rodRect.rect.height;

            // На картинке rod.png кончик удочки — в верхнем левом углу,
            // рукоять — в правом нижнем (pivot спрайта = 1,0).
            Vector3 local = new Vector3(-w * 0.95f, h * 0.95f, 0f);
            Vector3 world = rodRect.TransformPoint(local);
            Vector3 screen = RectTransformUtility.WorldToScreenPoint(null, world);
            return cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 1.15f));
        }

        return cam.transform.position + cam.transform.forward * 1.15f;
    }
}
