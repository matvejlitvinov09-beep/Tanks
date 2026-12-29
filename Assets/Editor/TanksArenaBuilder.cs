using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class TanksArenaBuilder
{
    private const string MatFolder = "Assets/Art/Materials";
    private const string TexFolder = "Assets/Art/Textures";
    private const string GroundLayerName = "Ground";

    [MenuItem("Tools/Build Tanks Arena")]
    public static void BuildArena()
    {
        EnsureGroundLayer();
        EnsureFolder(MatFolder);
        EnsureFolder(TexFolder);

        GameObject oldRoot = GameObject.Find("TanksArena");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);

        GameObject oldPlayer = GameObject.Find("PlayerTank");
        if (oldPlayer != null) Object.DestroyImmediate(oldPlayer);

        GameObject oldVolume = GameObject.Find("Global PostProcess Volume");
        if (oldVolume != null) Object.DestroyImmediate(oldVolume);

        GameObject root = new GameObject("TanksArena");

        // Процедурные текстуры и материалы
        Material matGrass = GetOrCreateTexturedMaterial("Mat_WoT_Grass", "Tex_Grass", TexType.Grass, new Color(0.28f, 0.36f, 0.21f), 0.06f, new Vector2(14f, 14f));
        Material matRoad = GetOrCreateTexturedMaterial("Mat_WoT_Road", "Tex_Asphalt", TexType.Asphalt, new Color(0.32f, 0.31f, 0.30f), 0.14f, new Vector2(4f, 20f));
        Material matCobble = GetOrCreateTexturedMaterial("Mat_WoT_Cobble", "Tex_Cobble", TexType.Cobble, new Color(0.45f, 0.43f, 0.39f), 0.16f, new Vector2(8f, 8f));
        Material matBrick = GetOrCreateTexturedMaterial("Mat_WoT_Brick", "Tex_Brick", TexType.Brick, new Color(0.56f, 0.33f, 0.24f), 0.08f, new Vector2(3f, 2f));
        Material matPlaster = GetOrCreateTexturedMaterial("Mat_WoT_Plaster", "Tex_Concrete", TexType.Concrete, new Color(0.70f, 0.66f, 0.58f), 0.08f, new Vector2(2f, 2f));
        Material matRoof = GetOrCreateTexturedMaterial("Mat_WoT_Roof", "Tex_Roof", TexType.Brick, new Color(0.44f, 0.20f, 0.16f), 0.20f, new Vector2(4f, 4f));
        Material matConcrete = GetOrCreateTexturedMaterial("Mat_WoT_Concrete", "Tex_Concrete", TexType.Concrete, new Color(0.50f, 0.51f, 0.49f), 0.15f, new Vector2(2f, 2f));
        Material matWood = GetOrCreateTexturedMaterial("Mat_WoT_Wood", "Tex_Wood", TexType.Wood, new Color(0.48f, 0.32f, 0.18f), 0.10f, new Vector2(1f, 1f));
        Material matRock = GetOrCreateTexturedMaterial("Mat_WoT_Rock", "Tex_Concrete", TexType.Concrete, new Color(0.40f, 0.40f, 0.39f), 0.10f, new Vector2(2f, 2f));
        Material matFoliage = GetOrCreateTexturedMaterial("Mat_WoT_Foliage", "Tex_Grass", TexType.Grass, new Color(0.20f, 0.34f, 0.15f), 0.04f, new Vector2(3f, 3f));
        Material matTrunk = GetOrCreateTexturedMaterial("Mat_WoT_Trunk", "Tex_Wood", TexType.Wood, new Color(0.28f, 0.20f, 0.12f), 0.06f, new Vector2(1f, 2f));
        Material matBasePlayer = GetOrCreateColorMaterial("Mat_WoT_BaseGreen", new Color(0.22f, 0.55f, 0.24f), 0.25f, 0f, false);
        Material matBaseEnemy = GetOrCreateColorMaterial("Mat_WoT_BaseRed", new Color(0.68f, 0.20f, 0.20f), 0.25f, 0f, false);

        // Материалы для танков с текстурой потёртого металла
        Material matPlayerHull = GetOrCreateTexturedMaterial("Mat_PlayerHull", "Tex_Armor", TexType.Armor, new Color(0.25f, 0.44f, 0.26f), 0.42f, new Vector2(2f, 2f), 0.35f);
        Material matPlayerAccent = GetOrCreateTexturedMaterial("Mat_PlayerAccent", "Tex_Armor", TexType.Armor, new Color(0.16f, 0.29f, 0.18f), 0.48f, new Vector2(2f, 2f), 0.45f);
        Material matEnemyHull = GetOrCreateTexturedMaterial("Mat_EnemyHull", "Tex_Armor", TexType.Armor, new Color(0.56f, 0.19f, 0.19f), 0.42f, new Vector2(2f, 2f), 0.35f);
        Material matEnemyAccent = GetOrCreateTexturedMaterial("Mat_EnemyAccent", "Tex_Armor", TexType.Armor, new Color(0.32f, 0.11f, 0.11f), 0.48f, new Vector2(2f, 2f), 0.45f);
        Material matTrack = GetOrCreateTexturedMaterial("Mat_Track", "Tex_Asphalt", TexType.Asphalt, new Color(0.13f, 0.13f, 0.14f), 0.30f, new Vector2(2f, 4f), 0.5f);
        Material matMetal = GetOrCreateTexturedMaterial("Mat_Metal", "Tex_Armor", TexType.Armor, new Color(0.28f, 0.30f, 0.32f), 0.72f, new Vector2(1f, 1f), 0.8f);
        Material matLight = GetOrCreateColorMaterial("Mat_Headlight", new Color(1.0f, 0.92f, 0.65f), 0.85f, 0f, true);

        int groundLayer = LayerMask.NameToLayer(GroundLayerName);

        // 1. Большая земля 120x120
        GameObject ground = CreatePrimitive(PrimitiveType.Cube, "Ground", root.transform,
            new Vector3(0f, -0.5f, 0f), new Vector3(120f, 1f, 120f), matGrass);
        if (groundLayer != -1) ground.layer = groundLayer;

        // 2. Границы карты
        BuildBorderWalls(root.transform, 120f, 4f, 2f, matConcrete);

        // 3. Дороги и площадь
        BuildRoadsAndPlaza(root.transform, matRoad, matCobble, groundLayer);

        // 4. Городской квартал (левый фланг)
        BuildTownDistrict(root.transform, matBrick, matPlaster, matRoof, matConcrete, matWood);

        // 5. Холмы и валуны (правый фланг)
        BuildHillFlank(root.transform, matGrass, matRock, matConcrete, groundLayer);

        // 6. Центральная площадь
        BuildCenterSquare(root.transform, matConcrete, matRock, matWood);

        // 7. Базы команд
        BuildBase(root.transform, "Base_Player", new Vector3(0f, 0f, -44f), matBasePlayer, matConcrete);
        BuildBase(root.transform, "Base_Enemy", new Vector3(0f, 0f, 44f), matBaseEnemy, matConcrete);

        // 8. Деревья
        BuildVegetation(root.transform, matTrunk, matFoliage);

        // 9. Танк игрока
        GameObject player = BuildTank("PlayerTank", null, new Vector3(0f, 0f, -44f), 0f,
            matPlayerHull, matPlayerAccent, matTrack, matMetal, matLight, isPlayer: true);

        // 10. Вражеские танки
        Transform enemiesRoot = new GameObject("Enemies").transform;
        enemiesRoot.SetParent(root.transform);

        BuildTank("EnemyTank_1", enemiesRoot, new Vector3(-28f, 0f, 22f), 170f,
            matEnemyHull, matEnemyAccent, matTrack, matMetal, matLight, isPlayer: false);
        BuildTank("EnemyTank_2", enemiesRoot, new Vector3(0f, 0f, 38f), 180f,
            matEnemyHull, matEnemyAccent, matTrack, matMetal, matLight, isPlayer: false);
        BuildTank("EnemyTank_3", enemiesRoot, new Vector3(28f, 0f, 20f), -160f,
            matEnemyHull, matEnemyAccent, matTrack, matMetal, matLight, isPlayer: false);
        BuildTank("EnemyTank_4", enemiesRoot, new Vector3(-10f, 0f, 18f), 185f,
            matEnemyHull, matEnemyAccent, matTrack, matMetal, matLight, isPlayer: false);

        // 11. Освещение, атмосфера и URP Post-Processing
        SetupAtmosphereAndCamera(player.transform);
        SetupPostProcessing();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = player;
        Debug.Log("WoT-style Tanks Arena с текстурами и Post-Processing собрана!");
    }

    private enum TexType { Grass, Asphalt, Cobble, Brick, Concrete, Wood, Armor }

    private static Texture2D GetOrCreateProceduralTexture(string name, TexType type)
    {
        string path = $"{TexFolder}/{name}.png";
        Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (existing != null) return existing;

        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size;
                float v = y / (float)size;
                float n1 = Mathf.PerlinNoise(u * 10f, v * 10f);
                float n2 = Mathf.PerlinNoise(u * 28f + 5.1f, v * 28f + 3.7f);
                float val = 0.85f;

                switch (type)
                {
                    case TexType.Grass:
                        val = Mathf.Lerp(0.68f, 1.15f, n1 * 0.65f + n2 * 0.35f);
                        break;
                    case TexType.Asphalt:
                        val = Mathf.Lerp(0.75f, 1.12f, n2 * 0.7f + n1 * 0.3f);
                        break;
                    case TexType.Cobble:
                        int row = y / 32;
                        int offset = (row % 2) * 16;
                        bool seam = (y % 32 < 3) || ((x + offset) % 32 < 3);
                        val = seam ? 0.52f : Mathf.Lerp(0.82f, 1.10f, n1 * 0.5f + n2 * 0.5f);
                        break;
                    case TexType.Brick:
                        int brow = y / 24;
                        int boff = (brow % 2) * 24;
                        bool mortar = (y % 24 < 3) || ((x + boff) % 48 < 3);
                        val = mortar ? 0.60f : Mathf.Lerp(0.80f, 1.12f, n1 * 0.6f + n2 * 0.4f);
                        break;
                    case TexType.Concrete:
                        val = Mathf.Lerp(0.80f, 1.08f, n1 * 0.6f + n2 * 0.4f);
                        break;
                    case TexType.Wood:
                        float grain = Mathf.Sin((u * 18f + n1 * 2.5f) * Mathf.PI) * 0.5f + 0.5f;
                        val = Mathf.Lerp(0.72f, 1.08f, grain * 0.6f + n2 * 0.4f);
                        break;
                    case TexType.Armor:
                        float scratch = (n2 > 0.80f) ? 1.15f : 1.0f;
                        val = Mathf.Lerp(0.78f, 1.06f, n1) * scratch;
                        break;
                }

                pixels[y * size + x] = new Color(val, val, val, 1f);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.anisoLevel = 4;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Material GetOrCreateTexturedMaterial(string matName, string texName, TexType type, Color tint, float smoothness, Vector2 tiling, float metallic = 0f)
    {
        string path = $"{MatFolder}/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        Texture2D tex = GetOrCreateProceduralTexture(texName, type);
        if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", tiling); }
        if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", tex); mat.SetTextureScale("_MainTex", tiling); }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }

    private static Material GetOrCreateColorMaterial(string name, Color color, float smoothness, float metallic, bool emissive)
    {
        string path = $"{MatFolder}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

        if (emissive && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2.5f);
        }

        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }

    private static void SetupPostProcessing()
    {
        GameObject volObj = new GameObject("Global PostProcess Volume");
        Volume volume = volObj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1;

        string profilePath = $"{MatFolder}/Tanks_PostProcess.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, profilePath);
        }
        profile.components.Clear();

        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.overrideState = true; bloom.threshold.value = 1.0f;
        bloom.intensity.overrideState = true; bloom.intensity.value = 0.45f;

        ColorAdjustments colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.contrast.overrideState = true; colorAdj.contrast.value = 16f;
        colorAdj.saturation.overrideState = true; colorAdj.saturation.value = 14f;
        colorAdj.postExposure.overrideState = true; colorAdj.postExposure.value = 0.15f;

        Vignette vignette = profile.Add<Vignette>(true);
        vignette.intensity.overrideState = true; vignette.intensity.value = 0.22f;

        volume.sharedProfile = profile;
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();

        // Включаем Post Processing на главной камере
        Camera cam = Camera.main;
        if (cam != null)
        {
            UniversalAdditionalCameraData camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        }
    }

    private static void BuildBorderWalls(Transform parent, float size, float height, float thickness, Material mat)
    {
        Transform borders = new GameObject("Borders").transform;
        borders.SetParent(parent);

        float half = size * 0.5f;
        CreatePrimitive(PrimitiveType.Cube, "Border_North", borders, new Vector3(0f, height * 0.5f, half), new Vector3(size + thickness, height, thickness), mat);
        CreatePrimitive(PrimitiveType.Cube, "Border_South", borders, new Vector3(0f, height * 0.5f, -half), new Vector3(size + thickness, height, thickness), mat);
        CreatePrimitive(PrimitiveType.Cube, "Border_East", borders, new Vector3(half, height * 0.5f, 0f), new Vector3(thickness, height, size + thickness), mat);
        CreatePrimitive(PrimitiveType.Cube, "Border_West", borders, new Vector3(-half, height * 0.5f, 0f), new Vector3(thickness, height, size + thickness), mat);
    }

    private static void BuildRoadsAndPlaza(Transform parent, Material matRoad, Material matCobble, int groundLayer)
    {
        Transform roads = new GameObject("Roads").transform;
        roads.SetParent(parent);

        GameObject r1 = CreatePrimitive(PrimitiveType.Cube, "Road_MainNS", roads, new Vector3(0f, 0.01f, 0f), new Vector3(11f, 0.04f, 114f), matRoad);
        GameObject r2 = CreatePrimitive(PrimitiveType.Cube, "Road_MainEW", roads, new Vector3(0f, 0.01f, 0f), new Vector3(114f, 0.04f, 10f), matRoad);
        GameObject r3 = CreatePrimitive(PrimitiveType.Cube, "Road_TownStreet", roads, new Vector3(-30f, 0.01f, 0f), new Vector3(9f, 0.04f, 92f), matCobble);
        GameObject plaza = CreatePrimitive(PrimitiveType.Cube, "Center_Plaza", roads, new Vector3(0f, 0.02f, 0f), new Vector3(30f, 0.05f, 30f), matCobble);

        foreach (var go in new[] { r1, r2, r3, plaza })
        {
            if (groundLayer != -1) go.layer = groundLayer;
            Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }

    private static void BuildTownDistrict(Transform parent, Material matBrick, Material matPlaster, Material matRoof, Material matConcrete, Material matWood)
    {
        Transform town = new GameObject("TownDistrict").transform;
        town.SetParent(parent);

        BuildHouse(town, "House_NW_1", new Vector3(-42f, 0f, 24f), new Vector3(11f, 6.5f, 12f), 0f, matBrick, matRoof);
        BuildHouse(town, "House_NW_2", new Vector3(-20f, 0f, 28f), new Vector3(10f, 5.8f, 9f), 90f, matPlaster, matRoof);
        BuildHouse(town, "House_W_1", new Vector3(-44f, 0f, -2f), new Vector3(12f, 7f, 14f), 0f, matPlaster, matRoof);
        BuildHouse(town, "House_W_2", new Vector3(-21f, 0f, -12f), new Vector3(9f, 6f, 11f), 0f, matBrick, matRoof);
        BuildHouse(town, "House_SW_1", new Vector3(-42f, 0f, -28f), new Vector3(13f, 6.2f, 11f), 90f, matBrick, matRoof);
        BuildHouse(town, "House_SW_2", new Vector3(-20f, 0f, -34f), new Vector3(10f, 5.5f, 10f), 0f, matPlaster, matRoof);

        CreatePrimitive(PrimitiveType.Cube, "Town_Barricade_1", town, new Vector3(-30f, 0.8f, 14f), new Vector3(4.5f, 1.6f, 1.2f), matConcrete);
        CreatePrimitive(PrimitiveType.Cube, "Town_Barricade_2", town, new Vector3(-30f, 0.8f, -16f), new Vector3(4.5f, 1.6f, 1.2f), matConcrete);
        CreatePrimitive(PrimitiveType.Cube, "Town_Crate_1", town, new Vector3(-27f, 0.7f, 2f), new Vector3(1.5f, 1.4f, 1.5f), matWood);
        CreatePrimitive(PrimitiveType.Cube, "Town_Crate_2", town, new Vector3(-25.3f, 0.7f, 3f), new Vector3(1.4f, 1.4f, 1.4f), matWood);
    }

    private static void BuildHouse(Transform parent, string name, Vector3 pos, Vector3 size, float rotY, Material matWall, Material matRoof)
    {
        GameObject house = new GameObject(name);
        house.transform.SetParent(parent, false);
        house.transform.localPosition = pos;
        house.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

        CreatePrimitive(PrimitiveType.Cube, "Walls", house.transform, new Vector3(0f, size.y * 0.5f, 0f), size, matWall);
        CreatePrimitive(PrimitiveType.Cube, "Roof_Base", house.transform, new Vector3(0f, size.y + 0.45f, 0f), new Vector3(size.x + 0.8f, 0.9f, size.z + 0.8f), matRoof);
        CreatePrimitive(PrimitiveType.Cube, "Roof_Top", house.transform, new Vector3(0f, size.y + 1.2f, 0f), new Vector3(size.x * 0.6f, 0.8f, size.z * 0.8f), matRoof);
    }

    private static void BuildHillFlank(Transform parent, Material matGrass, Material matRock, Material matConcrete, int groundLayer)
    {
        Transform hills = new GameObject("HillFlank").transform;
        hills.SetParent(parent);

        BuildRampHill(hills, "Hill_East_Center", new Vector3(34f, 0f, 0f), new Vector3(26f, 2.2f, 22f), matGrass, groundLayer);
        BuildRampHill(hills, "Hill_East_North", new Vector3(38f, 0f, 28f), new Vector3(22f, 2.6f, 18f), matGrass, groundLayer);
        BuildRampHill(hills, "Hill_East_South", new Vector3(38f, 0f, -28f), new Vector3(22f, 2.4f, 18f), matGrass, groundLayer);

        Vector3[] rocks =
        {
            new Vector3(22f, 1.3f, 8f), new Vector3(24f, 1.1f, -9f),
            new Vector3(44f, 1.6f, 12f), new Vector3(45f, 1.4f, -13f),
            new Vector3(19f, 1.2f, 26f), new Vector3(20f, 1.2f, -26f),
        };
        for (int i = 0; i < rocks.Length; i++)
        {
            GameObject rock = CreatePrimitive(PrimitiveType.Cube, $"Rock_{i + 1}", hills,
                rocks[i], new Vector3(3.6f, 2.4f + (i % 2) * 0.6f, 2.8f), matRock);
            rock.transform.rotation = Quaternion.Euler(0f, i * 37f, 0f);
        }

        CreatePrimitive(PrimitiveType.Cube, "Bunker_NE", hills, new Vector3(18f, 1.1f, 16f), new Vector3(5f, 2.2f, 2f), matConcrete);
        CreatePrimitive(PrimitiveType.Cube, "Bunker_SE", hills, new Vector3(18f, 1.1f, -16f), new Vector3(5f, 2.2f, 2f), matConcrete);
    }

    private static void BuildRampHill(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, int groundLayer)
    {
        GameObject hill = CreatePrimitive(PrimitiveType.Cube, name, parent, new Vector3(pos.x, scale.y * 0.25f, pos.z), scale, mat);
        if (groundLayer != -1) hill.layer = groundLayer;
    }

    private static void BuildCenterSquare(Transform parent, Material matConcrete, Material matRock, Material matWood)
    {
        Transform center = new GameObject("CenterSquare").transform;
        center.SetParent(parent);

        CreatePrimitive(PrimitiveType.Cylinder, "Fountain_Base", center, new Vector3(0f, 0.7f, 0f), new Vector3(7f, 0.7f, 7f), matConcrete);
        CreatePrimitive(PrimitiveType.Cube, "Monument_Pillar", center, new Vector3(0f, 2.6f, 0f), new Vector3(2.2f, 3.2f, 2.2f), matRock);

        Vector3[] covers = { new Vector3(-9f, 0.8f, 9f), new Vector3(9f, 0.8f, 9f), new Vector3(-9f, 0.8f, -9f), new Vector3(9f, 0.8f, -9f) };
        for (int i = 0; i < covers.Length; i++)
        {
            GameObject c = CreatePrimitive(PrimitiveType.Cube, $"Plaza_Cover_{i + 1}", center, covers[i], new Vector3(4.2f, 1.6f, 1.4f), matConcrete);
            c.transform.rotation = Quaternion.Euler(0f, (i == 0 || i == 3) ? 45f : -45f, 0f);
        }

        CreatePrimitive(PrimitiveType.Cube, "Plaza_Crate_1", center, new Vector3(-11f, 0.65f, 0f), new Vector3(1.3f, 1.3f, 1.3f), matWood);
        CreatePrimitive(PrimitiveType.Cube, "Plaza_Crate_2", center, new Vector3(11f, 0.65f, 0f), new Vector3(1.3f, 1.3f, 1.3f), matWood);
    }

    private static void BuildBase(Transform parent, string name, Vector3 pos, Material matRing, Material matConcrete)
    {
        GameObject baseObj = new GameObject(name);
        baseObj.transform.SetParent(parent, false);
        baseObj.transform.localPosition = pos;

        GameObject ring = CreatePrimitive(PrimitiveType.Cylinder, "CaptureCircle", baseObj.transform, new Vector3(0f, 0.03f, 0f), new Vector3(14f, 0.03f, 14f), matRing);
        Object.DestroyImmediate(ring.GetComponent<Collider>());

        CreatePrimitive(PrimitiveType.Cylinder, "FlagPole", baseObj.transform, new Vector3(7.5f, 3f, 0f), new Vector3(0.2f, 3f, 0.2f), matConcrete);
        GameObject flag = CreatePrimitive(PrimitiveType.Cube, "Flag", baseObj.transform, new Vector3(8.5f, 5.2f, 0f), new Vector3(2f, 1.1f, 0.1f), matRing);
        Object.DestroyImmediate(flag.GetComponent<Collider>());
    }

    private static void BuildVegetation(Transform parent, Material matTrunk, Material matFoliage)
    {
        Transform veg = new GameObject("Vegetation").transform;
        veg.SetParent(parent);

        Vector3[] trees =
        {
            new Vector3(-12f, 0f, 40f), new Vector3(12f, 0f, 42f),
            new Vector3(-12f, 0f, -40f), new Vector3(12f, 0f, -42f),
            new Vector3(24f, 0f, 38f), new Vector3(24f, 0f, -38f),
            new Vector3(48f, 0f, 2f), new Vector3(48f, 0f, -18f),
            new Vector3(48f, 0f, 22f), new Vector3(-52f, 0f, 10f),
            new Vector3(-52f, 0f, -14f), new Vector3(15f, 0f, 2f),
        };

        for (int i = 0; i < trees.Length; i++)
        {
            GameObject tree = new GameObject($"Tree_{i + 1}");
            tree.transform.SetParent(veg, false);
            tree.transform.localPosition = trees[i];

            CreatePrimitive(PrimitiveType.Cylinder, "Trunk", tree.transform, new Vector3(0f, 1.8f, 0f), new Vector3(0.55f, 1.8f, 0.55f), matTrunk);
            GameObject crown = CreatePrimitive(PrimitiveType.Sphere, "Crown", tree.transform, new Vector3(0f, 4.4f, 0f), new Vector3(4.2f, 3.6f, 4.2f), matFoliage);
            Object.DestroyImmediate(crown.GetComponent<Collider>());
        }
    }

    private static GameObject BuildTank(string name, Transform parent, Vector3 pos, float rotY,
        Material matHull, Material matAccent, Material matTrack, Material matMetal, Material matLight, bool isPlayer)
    {
        GameObject tank = new GameObject(name);
        if (parent != null) tank.transform.SetParent(parent);
        tank.transform.position = pos;
        tank.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

        BoxCollider col = tank.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.75f, 0f);
        col.size = new Vector3(2.6f, 1.5f, 3.6f);

        Rigidbody rb = tank.AddComponent<Rigidbody>();
        rb.mass = 5f;
        rb.linearDamping = 1f;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        GameObject body = new GameObject("Body");
        body.transform.SetParent(tank.transform, false);

        CreatePart(PrimitiveType.Cube, "Hull_Main", body.transform, new Vector3(0f, 0.65f, 0f), new Vector3(2.0f, 0.75f, 3.3f), Vector3.zero, matHull);
        CreatePart(PrimitiveType.Cube, "Hull_FrontSlope", body.transform, new Vector3(0f, 0.60f, 1.7f), new Vector3(1.9f, 0.55f, 0.55f), new Vector3(28f, 0f, 0f), matAccent);
        CreatePart(PrimitiveType.Cube, "Hull_EngineDeck", body.transform, new Vector3(0f, 1.03f, -1.0f), new Vector3(1.5f, 0.14f, 1.0f), Vector3.zero, matMetal);

        float[] sideX = { -1.12f, 1.12f };
        foreach (float x in sideX)
        {
            string side = x < 0 ? "Left" : "Right";
            CreatePart(PrimitiveType.Cube, $"Track_{side}", body.transform, new Vector3(x, 0.42f, 0f), new Vector3(0.45f, 0.75f, 3.5f), Vector3.zero, matTrack);

            for (int w = -1; w <= 1; w++)
            {
                CreatePart(PrimitiveType.Cylinder, $"Wheel_{side}_{w + 2}", body.transform,
                    new Vector3(x + (x < 0 ? -0.18f : 0.18f), 0.38f, w * 1.1f),
                    new Vector3(0.55f, 0.12f, 0.55f), new Vector3(0f, 0f, 90f), matMetal);
            }
        }

        CreatePart(PrimitiveType.Cube, "Headlight_L", body.transform, new Vector3(-0.7f, 0.78f, 1.68f), new Vector3(0.25f, 0.18f, 0.12f), Vector3.zero, matLight);
        CreatePart(PrimitiveType.Cube, "Headlight_R", body.transform, new Vector3(0.7f, 0.78f, 1.68f), new Vector3(0.25f, 0.18f, 0.12f), Vector3.zero, matLight);

        GameObject turretPivot = new GameObject("TurretPivot");
        turretPivot.transform.SetParent(tank.transform, false);
        turretPivot.transform.localPosition = new Vector3(0f, 1.05f, -0.05f);

        CreatePart(PrimitiveType.Cube, "Turret_Base", turretPivot.transform, new Vector3(0f, 0.28f, 0f), new Vector3(1.55f, 0.56f, 1.85f), Vector3.zero, matHull);
        CreatePart(PrimitiveType.Cube, "Turret_Bustle", turretPivot.transform, new Vector3(0f, 0.28f, -1.05f), new Vector3(1.25f, 0.44f, 0.5f), Vector3.zero, matAccent);
        CreatePart(PrimitiveType.Cylinder, "Turret_Hatch", turretPivot.transform, new Vector3(0.28f, 0.59f, -0.25f), new Vector3(0.45f, 0.08f, 0.45f), Vector3.zero, matMetal);

        CreatePart(PrimitiveType.Cylinder, "Barrel", turretPivot.transform, new Vector3(0f, 0.28f, 1.85f), new Vector3(0.22f, 1.2f, 0.22f), new Vector3(90f, 0f, 0f), matMetal);
        CreatePart(PrimitiveType.Cube, "MuzzleBrake", turretPivot.transform, new Vector3(0f, 0.28f, 3.05f), new Vector3(0.32f, 0.26f, 0.35f), Vector3.zero, matTrack);

        CreatePart(PrimitiveType.Cylinder, "Antenna", turretPivot.transform, new Vector3(-0.55f, 0.95f, -0.75f), new Vector3(0.04f, 0.5f, 0.04f), Vector3.zero, matMetal);

        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(turretPivot.transform, false);
        firePoint.transform.localPosition = new Vector3(0f, 0.28f, 3.35f);

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(tank.transform, false);
        groundCheck.transform.localPosition = new Vector3(0f, 0.05f, 0f);

        if (isPlayer) tank.tag = "Player";
        return tank;
    }

    private static void SetupAtmosphereAndCamera(Transform target)
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = target.position + new Vector3(0f, 14f, -12f);
            cam.transform.LookAt(target.position + Vector3.up * 0.8f);
        }

        Light sun = Object.FindFirstObjectByType<Light>();
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            sun.color = new Color(1.0f, 0.95f, 0.86f);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
        }

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.68f, 0.74f, 0.78f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = 150f;
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent,
        Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
        return go;
    }

    private static GameObject CreatePart(PrimitiveType type, string name, Transform parent,
        Vector3 localPos, Vector3 scale, Vector3 localEuler, Material mat)
    {
        GameObject go = CreatePrimitive(type, name, parent, localPos, scale, mat);
        go.transform.localRotation = Quaternion.Euler(localEuler);
        Collider col = go.GetComponent<Collider>();
        if (col != null) Object.DestroyImmediate(col);
        return go;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static void EnsureGroundLayer()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");

        for (int i = 8; i < layersProp.arraySize; i++)
            if (layersProp.GetArrayElementAtIndex(i).stringValue == GroundLayerName) return;

        for (int i = 8; i < layersProp.arraySize; i++)
        {
            SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = GroundLayerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }
    }
}