#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Автоматически создаёт Player и прикрепляет к нему Main Camera ещё в редакторе.
public static class IrtyshSceneSetup
{
    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.delayCall += () => Setup(false);
    }

    [MenuItem("Tools/Иртыш/Прикрепить камеру к Player")]
    private static void SetupMenu()
    {
        Setup(true);
    }

    private static void Setup(bool force)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) return;

        var playerGO = GameObject.Find("Player");
        Camera cam = Camera.main;
        if (cam == null) cam = Object.FindAnyObjectByType<Camera>();

        bool changed = false;

        if (playerGO == null)
        {
            playerGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            playerGO.name = "Player";
            playerGO.transform.position = new Vector3(0f, 1f, 2f);
            playerGO.transform.rotation = Quaternion.identity;
            changed = true;
        }

        if (cam == null)
        {
            var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGO.tag = "MainCamera";
            cam = camGO.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.05f, 0.12f);
            changed = true;
        }

        // Камера — дочерний объект Player, вид от первого лица
        if (cam.transform.parent != playerGO.transform)
        {
            cam.transform.SetParent(playerGO.transform, false);
            changed = true;
        }

        Vector3 cameraPosition = new Vector3(0f, 0.6f, 0.6f);
        if (cam.transform.localPosition != cameraPosition)
        {
            cam.transform.localPosition = cameraPosition;
            changed = true;
        }
        if (cam.transform.localRotation != Quaternion.identity)
        {
            cam.transform.localRotation = Quaternion.identity;
            changed = true;
        }
        cam.nearClipPlane = 0.05f;

        changed |= EnsureComponents(playerGO, cam);
        changed |= EnsureIceFloor();

        if (Object.FindAnyObjectByType<IrtyshGame>() == null)
        {
            var gm = GameObject.Find("GameManager");
            if (gm == null) gm = new GameObject("GameManager");
            gm.AddComponent<IrtyshGame>();
            changed = true;
        }

        if (changed || force)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = playerGO;
            Debug.Log("Иртыш: Player и камера от первого лица настроены.");
        }
    }

    private static bool EnsureIceFloor()
    {
        bool changed = false;
        var ice = GameObject.Find("IceFloor");
        if (ice == null)
        {
            ice = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ice.name = "IceFloor";
            ice.transform.position = Vector3.zero;
            ice.transform.rotation = Quaternion.identity;
            ice.transform.localScale = new Vector3(200f, 1f, 200f);
            changed = true;
        }

        var renderer = ice.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.sharedMaterial = IrtyshGame.CreateIceMaterial();

        return changed;
    }

    private static bool EnsureComponents(GameObject playerGO, Camera cam)
    {
        bool changed = false;

        var movement = playerGO.GetComponent<PlayerMovement>();
        if (movement == null)
        {
            movement = playerGO.AddComponent<PlayerMovement>();
            changed = true;
        }
        if (!Mathf.Approximately(movement.limit, PlayerMovement.DefaultLimit))
        {
            movement.limit = PlayerMovement.DefaultLimit;
            changed = true;
        }
        if (!Mathf.Approximately(movement.limitZ, PlayerMovement.DefaultLimitZ))
        {
            movement.limitZ = PlayerMovement.DefaultLimitZ;
            changed = true;
        }

        var look = playerGO.GetComponent<PlayerMouseLook>();
        if (look == null)
        {
            look = playerGO.AddComponent<PlayerMouseLook>();
            changed = true;
        }
        if (look.cameraTransform != cam.transform)
        {
            look.cameraTransform = cam.transform;
            changed = true;
        }

        return changed;
    }
}
#endif
