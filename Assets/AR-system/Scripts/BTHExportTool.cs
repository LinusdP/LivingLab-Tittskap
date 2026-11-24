using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
/*
    Copyright (c) 2021 Jonas Svegland
    Permission is hereby granted, free of charge, to any person obtaining a copy
    of this software and associated documentation files (the "Software"), to deal
    in the Software without restriction, including without limitation the rights
    to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
    copies of the Software, and to permit persons to whom the Software is
    furnished to do so, subject to the following conditions:
    The above copyright notice and this permission notice shall be included in all
    copies or substantial portions of the Software.
    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    SOFTWARE.
*/
/*! BTHExportTool v1.3 */
/*!
    A tool for automating the process of parenting scene objcts, turning the parent
into a prefab 
*/
public class BTHExportTool : EditorWindow
{
    public static BTHExportTool window;
    [MenuItem("BTH/Parent and export as package", false, -1)]
    private static void Init()
    {
        window = (BTHExportTool)EditorWindow.GetWindow(typeof(BTHExportTool));
        window.minSize = window.maxSize = new Vector2(250,100);
        window.Show();
    }
    string acronym = "";
    void OnGUI()
    {
        GUILayout.BeginVertical();
        GUILayout.Space(20);
        // GUILayout.Label("Base Settings", EditorStyles.boldLabel);
        acronym = EditorGUILayout.TextField("Enter your BTH acronym", acronym);
        //groupEnabled = EditorGUILayout.BeginToggleGroup("Optional Settings", groupEnabled);
        //myBool = EditorGUILayout.Toggle("Toggle", myBool);
        //myFloat = EditorGUILayout.Slider("Slider", myFloat, -3, 3);
        
        //EditorGUILayout.EndToggleGroup();
        GUILayout.Space(20);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Export package"))
            {  
                if(acronym == "" || acronym.Length < 3)
                    EditorUtility.DisplayDialog("Error", "Please enter a valid acronym", "OK");
                else
                {
                    BTHExportTool.window.Close();
                    DoIt();
                }
            }
            if (GUILayout.Button("Cancel"))
            {  
                BTHExportTool.window.Close();
            }
            GUILayout.EndHorizontal();
        GUILayout.EndVertical();
    }
    private void DoIt()
    {
        Debug.Log("Saving current scene");
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        string packageName =  acronym + "_"
                            + EditorSceneManager.GetActiveScene().name + "_";
        packageName = packageName.ToLower();
        packageName += DateTime.Now.ToString("yyyyMMddTHHmm");
        
        string selectedPath = EditorUtility.SaveFilePanel("Export Scene", "", packageName, "unitypackage");
        if (selectedPath.Length == 0)
        {
            Debug.Log("User canceled, exiting");
            return;
        }
        Debug.Log("Selected path: " + selectedPath);
        
        Debug.Log("Parenting all scene objects but cameras and directional lights");
        GameObject go = new GameObject (packageName);
        GameObject[] rootGameObjects = EditorSceneManager.GetActiveScene().GetRootGameObjects();
        List<string> namesToFilterOut = new List<string>();
        //namesToFilterOut.Add("CardboardBox");
        foreach(GameObject current in rootGameObjects)
        {
            if(current.GetComponent<Camera>() != null)
                continue;
            if(current.GetComponent<Light>() && current.GetComponent<Light>().type == LightType.Directional)
                continue;
            bool nameFound = false;
            foreach(string name in namesToFilterOut)
            {
                if(current.name.CompareTo(name) == 0)
                    nameFound = true;
            }
            if(nameFound)
                continue;
            current.transform.parent = go.transform;
        }
        //AssetDatabase.CreateFolder("Jonas");
        
        
        Debug.Log("Creating a prefab of the parent");
        string localPath = "Assets/" + go.name + ".prefab";
        // Make sure the file name is unique, in case an existing Prefab has the same name.
        localPath = AssetDatabase.GenerateUniqueAssetPath(localPath); 
        PrefabUtility.SaveAsPrefabAssetAndConnect(go, localPath, InteractionMode.UserAction);
        Debug.Log("Save scene as a new scene");
        string scenePath = Application.dataPath + "/" + packageName + ".unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath, true);
        //EditorSceneManager.LoadScene(packageName+".unity");
        
        Debug.Log("Refreshing asset database");
        AssetDatabase.Refresh();
        Debug.Log("Collecting assets to export");
    
        List<string> exportAssetList = new List<string>();
        exportAssetList.Add("Assets/" + packageName + ".unity");
        Debug.Log("Adding 'Assets/" + packageName + ".unity' with dependencies for export");
        AssetDatabase.ExportPackage(exportAssetList.ToArray(), selectedPath,
                                    ExportPackageOptions.Recurse | 
                                    ExportPackageOptions.IncludeDependencies);
        Debug.Log("Cleaning up");
        EditorSceneManager.OpenScene(EditorSceneManager.GetActiveScene().path, OpenSceneMode.Single);
        AssetDatabase.DeleteAsset(localPath);
        AssetDatabase.DeleteAsset("Assets/" + packageName + ".unity");
        EditorUtility.RevealInFinder(selectedPath);
    }
}
#endif