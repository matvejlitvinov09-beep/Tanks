using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AddDamageableTarget
{
    private const string MaterialsFolder = "Assets/Materials";

    private const float BaseHeight = 0.12f;
    private const float PostHeight = 1.2f;
    private const float ShieldRadius = 1.0f;
    private const float DiscThickness = 0.06f;
    private const float DiscStep = 0.02f;

    [MenuItem("Tools/Add Damageable Target")]
    public static void CreateTarget()
    {
        EnsureFolder(MaterialsFolder);

        Material red = GetOrCreateColorMaterial("Mat_TargetRed", new Color(0.78f, 0.12f, 0.12f));
        Material white = GetOrCreateColorMaterial("Mat_TargetWhite", new Color(0.94f, 0.94f, 0.92f));
        Material stand = GetOrCreateColorMaterial("Mat_TargetStand", new Color(0.24f, 0.25f, 0.27f));

        Vector3 position = SceneView.lastActiveSceneView != null
            ? SceneView.lastActiveSceneView.pivot
            : Vector3.zero;
        position.y = 0f;

        GameObject target = new GameObject("DamageableTarget");
        target.transform.position = position;

        // Основание и стойка
        CreatePart(PrimitiveType.Cylinder, "Base", target.transform,
            new Vector3(0f, BaseHeight * 0.5f, 0f),
            new Vector3(1.2f, BaseHeight, 1.2f), Vector3.zero, stand);

        CreatePart(PrimitiveType.Cylinder, "Post", target.transform,
            new Vector3(0f, BaseHeight + PostHeight * 0.5f, 0f),
            new Vector3(0.14f, PostHeight, 0.14f), Vector3.zero, stand);

        // Вертикальный круглый щит из вложенных дисков: красный / белый от края к центру
        float shieldCenterY = BaseHeight + PostHeight + ShieldRadius;
        float[] diameters = { 2.0f, 1.6f, 1.2f, 0.8f, 0.4f };

        for (int i = 0; i < diameters.Length; i++)
        {
            Material mat = (i % 2 == 0) ? red : white;
            float z = -0.04f + i * DiscStep;

            CreatePart(PrimitiveType.Cylinder, $"Ring_{i + 1}", target.transform,
                new Vector3(0f, shieldCenterY, z),
                new Vector3(diameters[i], DiscThickness, diameters[i]),
                new Vector3(90f, 0f, 0f), mat);
        }

        // Единый коллайдер и DamageableTarget на родителе: попадание в любой диск засчитывается
        BoxCollider collider = target.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, shieldCenterY, 0f);
        collider.size = new Vector3(ShieldRadius * 2f, ShieldRadius * 2f, 0.3f);
        target.AddComponent<DamageableTarget>();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = target;
        Debug.Log("Добавлена тировая мишень с щитом и компонентом DamageableTarget.");
    }

    private static GameObject CreatePart(PrimitiveType type, string name, Transform parent,
        Vector3 localPos, Vector3 scale, Vector3 localEuler, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(localEuler);
        go.transform.localScale = scale;

        Collider col = go.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = mat;

        return go;
    }

    private static Material GetOrCreateColorMaterial(string name, Color color)
    {
        string path = $"{MaterialsFolder}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);

        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
