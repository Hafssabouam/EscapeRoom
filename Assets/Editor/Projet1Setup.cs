using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Tools > Projet 1 > Installer le reste
public static class Projet1Setup
{
    private const string BookcaseName = "bookcase (5)";

    [MenuItem("Tools/Projet 1/Installer le reste")]
    private static void Install()
    {
        if (EditorApplication.isPlaying)
        {
            Fail("7bess Play qbel.");
            return;
        }

        GameObject bookcase = GameObject.Find(BookcaseName);
        GameObject canvas = GameObject.Find("Canvas");
        GameObject exitPivot = GameObject.Find("DoorPivot");
        GameObject spawnPoint = GameObject.Find("SymbolsPoint");
        GameObject gameManager = GameObject.Find("GameManager");
        ChestInteraction chest = Object.FindAnyObjectByType<ChestInteraction>();
        MemoryPuzzleManager puzzle = Object.FindAnyObjectByType<MemoryPuzzleManager>();
        Inventory player = Object.FindAnyObjectByType<Inventory>();

        if (bookcase == null || canvas == null || exitPivot == null ||
            spawnPoint == null || gameManager == null || chest == null ||
            puzzle == null || player == null)
        {
            Fail("Chi object ma tl9ach: " +
                Check(bookcase, BookcaseName) + Check(canvas, "Canvas") +
                Check(exitPivot, "DoorPivot") + Check(spawnPoint, "SymbolsPoint") +
                Check(gameManager, "GameManager") + Check(chest, "ChestInteraction") +
                Check(puzzle, "MemoryPuzzleManager") + Check(player, "Inventory"));
            return;
        }

        BoxCollider shelf = bookcase.GetComponent<BoxCollider>();
        Door exitDoor = exitPivot.GetComponent<Door>();
        Transform chestPanel = canvas.transform.Find("ChestCodePanel");
        Transform secretPanel = canvas.transform.Find("SecretCodePanel");
        SerializedObject chestData = new SerializedObject(chest);
        GameObject chestKey = chestData.FindProperty("key").objectReferenceValue as GameObject;

        if (shelf == null || exitDoor == null || chestPanel == null ||
            secretPanel == null || chestKey == null)
        {
            Fail("Na9es: " +
                Check(shelf, "Box Collider f " + BookcaseName) +
                Check(exitDoor, "Door f DoorPivot") +
                Check(chestPanel, "Canvas/ChestCodePanel") +
                Check(secretPanel, "Canvas/SecretCodePanel") +
                Check(chestKey, "Key f ChestInteraction"));
            return;
        }

        // Ila 3awdti l menu, kanms7o dakchi l9dim
        Remove(bookcase.transform.Find("ArmoirePivot"));
        Remove(bookcase.transform.Find("CodeNote"));
        Remove(bookcase.transform.Find("ArmoireLight"));
        RemoveByName("ExitZone");
        RemoveByName("SmallKeyReward");

        // ---------- Armoire ----------
        Vector3 playerLocal = bookcase.transform.InverseTransformPoint(
            player.transform.position);

        float side = playerLocal.z < shelf.center.z ? -1f : 1f;
        float front = shelf.center.z + side * shelf.size.z * 0.5f;

        Camera view = player.GetComponentInChildren<Camera>();
        if (view == null) view = Camera.main;

        float height = view != null
            ? bookcase.transform.InverseTransformPoint(view.transform.position).y - 0.2f
            : 1.8f;
        height = Mathf.Clamp(height, 1f, 4f);

        Material wood = CreateMaterial("ArmoireWood", new Color(0.22f, 0.11f, 0.045f));
        Material gold = CreateMaterial("ArmoireGold", new Color(0.85f, 0.62f, 0.2f));
        Material paper = CreateMaterial("NotePaper", new Color(0.85f, 0.74f, 0.5f));

        GameObject pivot = new GameObject("ArmoirePivot");
        pivot.transform.SetParent(bookcase.transform, false);
        pivot.transform.localPosition = new Vector3(-0.7f, height, front + side * 0.18f);

        GameObject door = CreateCube("ArmoireDoor", pivot.transform,
            new Vector3(0.7f, 0f, 0f), new Vector3(1.4f, 1.4f, 0.08f), wood);

        GameObject handle = CreateCube("Handle", pivot.transform,
            new Vector3(1.22f, 0f, side * 0.07f), new Vector3(0.1f, 0.22f, 0.06f), gold);
        Object.DestroyImmediate(handle.GetComponent<Collider>());

        Door armoire = pivot.AddComponent<Door>();
        SerializedObject armoireData = new SerializedObject(armoire);
        armoireData.FindProperty("requiredItem").stringValue = "SmallKey";
        armoireData.FindProperty("openAngle").floatValue = side < 0f ? 90f : -90f;
        armoireData.FindProperty("openDuration").floatValue = 1f;
        armoireData.ApplyModifiedPropertiesWithoutUndo();

        // ---------- Note ----------
        GameObject note = CreateCube("CodeNote", bookcase.transform,
            new Vector3(0f, height, front + side * 0.06f),
            new Vector3(0.7f, 0.9f, 0.03f), paper);

        CodeNote codeNote = note.AddComponent<CodeNote>();
        SetReference(codeNote, "armoire", armoire);
        SetReference(codeNote, "codePanel", secretPanel.gameObject);

        GameObject lightObject = new GameObject("ArmoireLight");
        lightObject.transform.SetParent(bookcase.transform, false);
        lightObject.transform.localPosition =
            new Vector3(0f, height + 0.9f, front + side * 0.7f);

        Light armoireLight = lightObject.AddComponent<Light>();
        armoireLight.type = LightType.Point;
        armoireLight.color = new Color(1f, 0.7f, 0.3f);
        armoireLight.intensity = 2f;
        armoireLight.range = 2.5f;
        armoireLight.enabled = false;

        // ---------- Small key mn be3d rmouz ----------
        SmallKeyReward reward =
            new GameObject("SmallKeyReward").AddComponent<SmallKeyReward>();
        SetReference(reward, "puzzle", puzzle);
        SetReference(reward, "keyTemplate", chestKey);
        SetReference(reward, "spawnPoint", spawnPoint.transform);
        SetReference(reward, "armoireLight", armoireLight);

        // ---------- Sarout dyal sondo9 = ExitKey ----------
        KeyPickup pickup = chestKey.GetComponentInChildren<KeyPickup>(true);

        if (pickup != null)
        {
            SerializedObject pickupData = new SerializedObject(pickup);
            pickupData.FindProperty("itemId").stringValue = "ExitKey";
            pickupData.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogError("KeyPickup ma kaynch f sarout dyal sondo9!", chestKey);
        }

        // ---------- Bab dyal l khrouj + zone ----------
        SerializedObject exitData = new SerializedObject(exitDoor);
        exitData.FindProperty("requiredItem").stringValue = "ExitKey";
        exitData.ApplyModifiedPropertiesWithoutUndo();

        CreateExitZone(exitDoor, player.transform.position);

        // ---------- Digicode ----------
        SetupKeypad(chestPanel.gameObject);

        if (gameManager.GetComponent<FrameRateTester>() == null)
            gameManager.AddComponent<FrameRateTester>();

        EditorSceneManager.MarkSceneDirty(bookcase.scene);
        Selection.activeGameObject = door;

        EditorUtility.DisplayDialog("Projet 1",
            "Sf! Kolchi tzad. Daba dir Ctrl+S.", "OK");
    }

    private static void CreateExitZone(Door exitDoor, Vector3 playerPosition)
    {
        Collider doorCollider = exitDoor.GetComponentInChildren<Collider>();
        Bounds bounds = doorCollider != null
            ? doorCollider.bounds
            : new Bounds(exitDoor.transform.position, new Vector3(1.5f, 2.5f, 0.2f));

        bool thinOnX = bounds.size.x < bounds.size.z;
        Vector3 axis = thinOnX ? Vector3.right : Vector3.forward;

        // Jiha li mora l bab (3kss la3eb)
        if (Vector3.Dot(bounds.center - playerPosition, axis) < 0f)
            axis = -axis;

        float thickness = thinOnX ? bounds.size.x : bounds.size.z;
        float start = -(thickness * 0.5f + 0.35f);
        float end = 1.5f;
        float depth = end - start;

        GameObject zone = new GameObject("ExitZone");
        zone.transform.position = bounds.center + axis * ((start + end) * 0.5f);

        BoxCollider box = zone.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = thinOnX
            ? new Vector3(depth, bounds.size.y, bounds.size.z)
            : new Vector3(bounds.size.x, bounds.size.y, depth);

        SetReference(zone.AddComponent<ExitZone>(), "exitDoor", exitDoor);
    }

    private static void SetupKeypad(GameObject panel)
    {
        Keypad keypad = panel.GetComponent<Keypad>();
        if (keypad == null) keypad = panel.AddComponent<Keypad>();

        ChestCodeController old = panel.GetComponent<ChestCodeController>();

        if (old == null) return;

        // Kan-copiw l assignments mn script l9dim
        SerializedObject from = new SerializedObject(old);

        Copy(from, "numberFont", keypad, "font");
        Copy(from, "mouseLook", keypad, "mouseLook");
        Copy(from, "fpsInput", keypad, "fpsInput");
        Copy(from, "interactor", keypad, "interactor");
        Copy(from, "interactionPrompt", keypad, "interactionPrompt");

        Object.DestroyImmediate(old);
    }

    private static void Copy(SerializedObject from, string fromName,
        Object target, string targetName)
    {
        SetReference(target, targetName,
            from.FindProperty(fromName).objectReferenceValue);
    }

    private static void SetReference(Object target, string field, Object value)
    {
        SerializedObject data = new SerializedObject(target);
        data.FindProperty(field).objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject CreateCube(string name, Transform parent,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = material;
        return cube;
    }

    private static Material CreateMaterial(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Projet1Materials"))
            AssetDatabase.CreateFolder("Assets", "Projet1Materials");

        string path = "Assets/Projet1Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null) return material;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        material = new Material(shader);
        material.color = color;
        AssetDatabase.CreateAsset(material, path);

        return material;
    }

    private static void Remove(Transform item)
    {
        if (item != null) Object.DestroyImmediate(item.gameObject);
    }

    private static void RemoveByName(string name)
    {
        GameObject item = GameObject.Find(name);
        if (item != null) Object.DestroyImmediate(item);
    }

    private static string Check(Object value, string name)
    {
        return value == null ? "\n- " + name : "";
    }

    private static void Fail(string message)
    {
        Debug.LogError("Projet 1: " + message);
        EditorUtility.DisplayDialog("Projet 1", message, "OK");
    }
}
