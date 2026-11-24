using UnityEditor;
using UnityEngine;

/// <summary>
/// Ser till att projektet står på Android när det öppnas, på både Windows och Mac.
///
/// Vilken plattform som är aktiv sparas i Library-mappen, som inte finns med i repot.
/// Därför öppnas en nyss nedladdad mall alltid som Windows/Mac. Det här skriptet frågar
/// en gång per Unity-session om det ska byta till Android, och säger till om
/// modulen Android Build Support saknas.
/// </summary>
[InitializeOnLoad]
static class AndroidPlatformSetup
{
    const string AskedThisSessionKey = "LivingLab.AndroidPlatformSetup.Asked";

    static AndroidPlatformSetup()
    {
        // Vänta tills editorn är färdigladdad innan vi visar någon dialog.
        EditorApplication.delayCall += CheckOnOpen;
    }

    static void CheckOnOpen()
    {
        if (Application.isBatchMode)
            return;
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            return;
        if (SessionState.GetBool(AskedThisSessionKey, false))
            return;
        SessionState.SetBool(AskedThisSessionKey, true);

        if (!IsAndroidModuleInstalled())
        {
            ShowMissingModuleDialog();
            return;
        }

        bool switchNow = EditorUtility.DisplayDialog(
            "Byt till Android?",
            "Tittskåpet byggs för Android-telefoner, men projektet står just nu på " +
            EditorUserBuildSettings.activeBuildTarget + ".\n\n" +
            "Vill du byta till Android nu? Det tar några minuter första gången.\n\n" +
            "(Du kan också göra det senare via menyn BTH → Byt plattform till Android.)",
            "Byt nu",
            "Inte nu");

        if (switchNow)
            SwitchToAndroid();
    }

    [MenuItem("BTH/Byt plattform till Android", false, 0)]
    static void SwitchFromMenu()
    {
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
        {
            EditorUtility.DisplayDialog("Redan klart", "Projektet står redan på Android.", "OK");
            return;
        }
        if (!IsAndroidModuleInstalled())
        {
            ShowMissingModuleDialog();
            return;
        }
        SwitchToAndroid();
    }

    static bool IsAndroidModuleInstalled()
    {
        return BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);
    }

    static void SwitchToAndroid()
    {
        Debug.Log("[LivingLab] Byter plattform till Android ...");
        EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildTargetGroup.Android, BuildTarget.Android);
    }

    static void ShowMissingModuleDialog()
    {
        EditorUtility.DisplayDialog(
            "Android Build Support saknas",
            "För att bygga tittskåpet till telefonen behöver Unity modulen Android Build Support.\n\n" +
            "1. Stäng Unity.\n" +
            "2. Öppna Unity Hub → Installs.\n" +
            "3. Klicka på kugghjulet vid " + Application.unityVersion + " → Add modules.\n" +
            "4. Kryssa i Android Build Support (med OpenJDK och Android SDK & NDK Tools) och installera.\n" +
            "5. Öppna projektet igen.\n\n" +
            "Du kan bygga ditt tittskåp i editorn redan nu, men du kan inte testa det på telefonen förrän modulen är installerad.",
            "OK");
    }
}
