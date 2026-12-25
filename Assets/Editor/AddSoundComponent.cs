#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AddSoundComponent  
{

    private static string searchPath = "Assets/Res"; 
    [MenuItem("Tools/增加默认按钮音效", priority = 0)]
    public static void AddSoundCMT() {


        string[] prefabPaths = Directory.GetFiles(searchPath, "*.prefab",
            true ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);

        int totalPrefabs = prefabPaths.Length;
        int processedPrefabs = 0;

        foreach (string prefabPath in prefabPaths)
        {
            processedPrefabs++;



            // 加载预制体
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"无法加载预制体: {prefabPath}");
                continue;
            }

            // 获取所有Button组件
            Button[] buttonComponents = prefab.GetComponentsInChildren<Button>(true);

            bool prefabModified = false;
            foreach (Button btnComponent in buttonComponents)
            {

                SoundButton soundButton = btnComponent.GetComponent<SoundButton>();
                if (soundButton == null)
                {
                    btnComponent.gameObject.AddComponent<SoundButton>();
                    prefabModified = true;
                     
                }
                else { 
                }


                /*if (textComponent.font != targetFont)
                {
                    textComponent.font = targetFont;
                    prefabModified = true;
                    replacedCount++;
                }*/
            }

            // 如果预制体有修改，保存更改
            if (prefabModified)
            {
                EditorUtility.SetDirty(prefab);
                Debug.Log($"已更新预制体: {prefabPath}");
            }
        }

        // 保存所有更改
        AssetDatabase.SaveAssets();
        EditorUtility.ClearProgressBar();

    }



    [MenuItem("Tools/处理所有场景中的按钮")]
    public static void ProcessAllScenes()
    {
        // 获取Build Settings中的所有场景
        List<Scene> scenes = GetAllScenesInBuild();

        if (scenes.Count == 0)
        {
            Debug.LogWarning("没有找到任何场景！请确保场景已添加到Build Settings中。");
            return;
        }

        // 记录当前活动场景
        Scene originalActiveScene = SceneManager.GetActiveScene();

        try
        {
            int totalButtonsProcessed = 0;

            // 遍历每个场景
            foreach (Scene scene in scenes)
            {
                // 打开场景（如果未打开）
                if (!scene.isLoaded)
                {
                    SceneManager.LoadScene(scene.path, LoadSceneMode.Single);
                }

                // 获取场景中的所有根GameObject
                GameObject[] rootObjects = scene.GetRootGameObjects();
                List<Button> buttons = new List<Button>();

                // 查找所有Button组件
                foreach (GameObject root in rootObjects)
                {
                    buttons.AddRange(root.GetComponentsInChildren<Button>(true));
                }

                Debug.Log($"场景 '{scene.name}' 中找到 {buttons.Count} 个Button组件");

                // 处理每个Button
                foreach (Button button in buttons)
                {
                    ProcessButton(button);
                    totalButtonsProcessed++;
                }

                // 如果有修改，保存场景
                if (buttons.Count > 0)
                {
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"已保存场景: {scene.name}");
                }
            }

            Debug.Log($"处理完成！共处理了 {totalButtonsProcessed} 个Button组件。");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"处理过程中发生错误: {e.Message}\n{e.StackTrace}");
        }
        finally
        {
            // 恢复原始场景
            SceneManager.SetActiveScene(originalActiveScene);
        }
    }
    private static List<Scene> GetAllScenesInBuild()
    {
        List<Scene> scenes = new List<Scene>();
        scenes.Add(SceneManager.GetActiveScene());
        /*
        // 获取Build Settings中的所有场景路径
        int sceneCount = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);

            // 尝试获取场景（如果已经打开）
            Scene scene = SceneManager.GetSceneByName(sceneName);

            // 如果场景未打开，创建一个临时场景引用
            if (!scene.IsValid())
            {
                scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                scenes.Add(scene);
            }
            else
            {
                scenes.Add(scene);
            }
        }*/

        return scenes;
    }
    private static void ProcessButton(Button button)
    {
        SoundButton soundButton = button.GetComponent<SoundButton>();
        if (soundButton == null)
        {
            button.gameObject.AddComponent<SoundButton>(); 

        }
        else
        {
        }
    }
}

#endif