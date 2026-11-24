using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Dela tittskåp mellan studenter.
///
/// "BTH → Dela mitt tittskåp..." sparar objektet Diorama (allt man byggt, med modeller,
/// material, ljud och skript) som en .unitypackage-fil. AR-system följer inte med, eftersom
/// mottagaren redan har det i sin egen mall.
///
/// Mottagaren importerar paketet (dubbelklick på filen eller Assets → Import Package) och
/// får tittskåpet som en prefab i Assets/DeladeTittskap/. "BTH → Visa valt tittskåp i scenen"
/// lägger in det i scenen och gömmer det egna tittskåpet (det tas inte bort).
///
/// Bygger på idén i BTHExportTool av Jonas Svegland (MIT).
/// </summary>
public static class TittskapSharing
{
    public const string DioramaTag = "Diorama";
    public const string SharedFolder = "Assets/DeladeTittskap";
    const string NameKey = "LivingLab.TittskapSharing.Name";
    const string Undoname = "Visa tittskåp";

    // ---------- Menyval ----------

    [MenuItem("BTH/Dela mitt tittskåp...", false, 20)]
    static void ShareFromMenu()
    {
        if (FindActiveDiorama(out string error) == null)
        {
            EditorUtility.DisplayDialog("Hittar inget tittskåp", error, "OK");
            return;
        }
        ShareWindow.Open();
    }

    [MenuItem("BTH/Visa valt tittskåp i scenen", false, 21)]
    static void ShowSelectedFromMenu()
    {
        var prefab = Selection.activeObject as GameObject;
        if (prefab == null || !PrefabUtility.IsPartOfPrefabAsset(prefab))
        {
            EditorUtility.DisplayDialog("Markera ett tittskåp",
                "Markera först ett tittskåp i Project-fönstret.\n\n" +
                "Tittskåp som du fått av andra hamnar i mappen " + SharedFolder + " när du importerat paketet.",
                "OK");
            return;
        }
        if (!prefab.CompareTag(DioramaTag))
        {
            EditorUtility.DisplayDialog("Inte ett tittskåp",
                "\"" + prefab.name + "\" är inte ett tittskåp (den saknar taggen " + DioramaTag + ").\n\n" +
                "Markera prefaben som ligger i " + SharedFolder + "/<namn>/.",
                "OK");
            return;
        }
        if (GameObject.FindGameObjectWithTag("DioramaOrigin") == null)
        {
            EditorUtility.DisplayDialog("Öppna tittskåpsscenen",
                "Öppna scenen Assets/Diorama/DioramaTemplate.unity först.", "OK");
            return;
        }
        ShowInScene(prefab);
    }

    // ---------- Dela ----------

    /// <summary>Det tittskåp som är aktivt i scenen, dvs. det som syns i appen.</summary>
    public static GameObject FindActiveDiorama(out string error)
    {
        error = null;
        GameObject found = null;
        int count = 0;
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.activeSelf && root.CompareTag(DioramaTag))
            {
                found = found ?? root;
                count++;
            }
        }
        if (count == 0)
            error = "Det finns inget aktivt objekt med taggen " + DioramaTag + " i scenen.\n\n" +
                    "Öppna scenen Assets/Diorama/DioramaTemplate.unity och se till att objektet Diorama är ikryssat (aktivt).";
        else if (count > 1)
            error = "Det finns " + count + " aktiva tittskåp i scenen. Kryssa ur alla utom det du vill dela.";
        return count == 1 ? found : null;
    }

    static void ShareInteractive(string displayName)
    {
        var diorama = FindActiveDiorama(out string error);
        if (diorama == null)
        {
            EditorUtility.DisplayDialog("Hittar inget tittskåp", error, "OK");
            return;
        }

        string safe = MakeSafeName(displayName);
        string fileName = safe + "_tittskap_" + DateTime.Now.ToString("yyyyMMdd-HHmm");
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        string packagePath = EditorUtility.SaveFilePanel("Spara ditt tittskåp", desktop, fileName, "unitypackage");
        if (string.IsNullOrEmpty(packagePath))
            return;

        try
        {
            EditorUtility.DisplayProgressBar("Dela mitt tittskåp", "Packar ihop " + diorama.name + " ...", 0.5f);
            Export(diorama, displayName, packagePath);
        }
        catch (Exception e)
        {
            EditorUtility.ClearProgressBar();
            Debug.LogException(e);
            EditorUtility.DisplayDialog("Något gick fel", "Tittskåpet kunde inte sparas:\n\n" + e.Message, "OK");
            return;
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        EditorUtility.RevealInFinder(packagePath);
        EditorUtility.DisplayDialog("Klart!",
            "Ditt tittskåp är sparat som\n" + Path.GetFileName(packagePath) + "\n\n" +
            "Skicka filen till den du vill dela med. Hen dubbelklickar på filen (eller väljer " +
            "Assets → Import Package → Custom Package) med sitt tittskåpsprojekt öppet.",
            "OK");
    }

    /// <summary>
    /// Sparar tittskåpet som en prefab i DeladeTittskap/&lt;namn&gt;/ och exporterar den med alla
    /// beroenden till packagePath. Prefaben tas bort från ditt eget projekt efteråt; scenen ändras inte.
    /// </summary>
    public static void Export(GameObject diorama, string displayName, string packagePath)
    {
        string safe = MakeSafeName(displayName);
        if (safe.Length == 0)
            throw new ArgumentException("Namnet måste innehålla minst en bokstav eller siffra.");

        // Spara ändrade material o.d. så att det som exporteras är det man ser.
        AssetDatabase.SaveAssets();

        bool createdShared = !AssetDatabase.IsValidFolder(SharedFolder);
        string folder = SharedFolder + "/" + safe;
        bool createdFolder = !AssetDatabase.IsValidFolder(folder);
        EnsureFolder(folder);

        string prefabPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + safe + "_tittskap.prefab");
        try
        {
            // SaveAsPrefabAsset (inte ...AndConnect) så att objektet i scenen inte kopplas till prefaben.
            PrefabUtility.SaveAsPrefabAsset(diorama, prefabPath, out bool success);
            if (!success)
                throw new Exception("Kunde inte skapa prefab av " + diorama.name + ".");

            AssetDatabase.ExportPackage(prefabPath, packagePath, ExportPackageOptions.IncludeDependencies);
            Debug.Log("[LivingLab] Tittskåpet " + diorama.name + " sparat som " + packagePath);
        }
        finally
        {
            AssetDatabase.DeleteAsset(prefabPath);
            if (createdFolder) DeleteFolderIfEmpty(folder);
            if (createdShared) DeleteFolderIfEmpty(SharedFolder);
        }
    }

    // ---------- Visa ----------

    /// <summary>
    /// Lägger in ett tittskåp (prefab) i scenen på samma plats som det nuvarande och gömmer
    /// alla andra tittskåp, eftersom appen bara kan visa ett åt gången.
    /// </summary>
    public static GameObject ShowInScene(GameObject prefab)
    {
        var scene = SceneManager.GetActiveScene();
        Transform placeAt = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.CompareTag(DioramaTag) && root.activeSelf)
            {
                placeAt = placeAt ?? root.transform;
                Undo.RecordObject(root, Undoname);
                root.SetActive(false);
            }
        }

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        Undo.RegisterCreatedObjectUndo(instance, Undoname);
        if (placeAt != null)
            instance.transform.SetPositionAndRotation(placeAt.position, placeAt.rotation);
        instance.SetActive(true);

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = instance;
        EditorGUIUtility.PingObject(instance);
        Debug.Log("[LivingLab] Visar " + instance.name + ". Ditt eget tittskåp är gömt – kryssa i det i Hierarchy för att byta tillbaka.");
        return instance;
    }

    // ---------- Hjälpfunktioner ----------

    /// <summary>"Åsa Öberg" → "asa_oberg". Bara a–z, 0–9 och _ så att filnamn fungerar överallt.</summary>
    public static string MakeSafeName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return "";
        var sb = new StringBuilder();
        foreach (char raw in name.Trim().ToLowerInvariant())
        {
            char c = raw;
            switch (c)
            {
                case 'å': case 'ä': case 'á': case 'à': c = 'a'; break;
                case 'ö': case 'ø': case 'ó': c = 'o'; break;
                case 'é': case 'è': case 'ë': c = 'e'; break;
                case 'ü': case 'ú': c = 'u'; break;
            }
            if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                sb.Append(c);
            else if (sb.Length > 0 && sb[sb.Length - 1] != '_')
                sb.Append('_');
        }
        return sb.ToString().Trim('_');
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
            return;
        string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
    }

    static void DeleteFolderIfEmpty(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder) &&
            AssetDatabase.FindAssets("", new[] { folder }).Length == 0 &&
            AssetDatabase.GetSubFolders(folder).Length == 0)
            AssetDatabase.DeleteAsset(folder);
    }

    // ---------- Fönster ----------

    class ShareWindow : EditorWindow
    {
        string displayName;
        string dioramaName;

        public static void Open()
        {
            var w = CreateInstance<ShareWindow>();
            w.titleContent = new GUIContent("Dela mitt tittskåp");
            w.displayName = EditorPrefs.GetString(NameKey, "");
            var d = FindActiveDiorama(out _);
            w.dioramaName = d != null ? d.name : "?";
            w.minSize = w.maxSize = new Vector2(380, 170);
            w.ShowUtility();
        }

        void OnGUI()
        {
            GUILayout.Space(8);
            EditorGUILayout.HelpBox(
                "Sparar \"" + dioramaName + "\" – allt du byggt, med modeller, material och ljud – " +
                "som en fil som du kan skicka till någon annan.",
                MessageType.Info);
            GUILayout.Space(8);
            displayName = EditorGUILayout.TextField("Ditt namn", displayName);
            string safe = MakeSafeName(displayName);
            EditorGUILayout.LabelField(" ", safe.Length > 0 ? "Filen får namnet " + safe + "_tittskap_..." : "", EditorStyles.miniLabel);

            GUILayout.FlexibleSpace();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Avbryt", GUILayout.Width(90)))
                    Close();
                using (new EditorGUI.DisabledScope(safe.Length == 0))
                {
                    if (GUILayout.Button("Spara fil ...", GUILayout.Width(110)))
                    {
                        EditorPrefs.SetString(NameKey, displayName);
                        string chosen = displayName;
                        EditorApplication.delayCall += () => ShareInteractive(chosen);
                        Close();
                        GUIUtility.ExitGUI();
                    }
                }
            }
            GUILayout.Space(8);
        }
    }
}
