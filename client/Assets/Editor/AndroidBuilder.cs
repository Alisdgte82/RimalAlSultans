using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SandKings.Build
{
    public static class AndroidBuilder
    {
        public static void BuildAab()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            if (string.IsNullOrWhiteSpace(projectRoot))
                throw new InvalidOperationException("Project root is unavailable.");

            EnsureBootstrapScene(projectRoot);

            var outputDirectory = Path.Combine(projectRoot, "Builds", "Android");
            Directory.CreateDirectory(outputDirectory);

            EditorUserBuildSettings.buildAppBundle = true;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var report = BuildPipeline.BuildPlayer(
                EditorBuildSettings.scenes,
                Path.Combine(outputDirectory, "SandKings.aab"),
                BuildTarget.Android,
                BuildOptions.None);

            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Android build failed: {report.summary.result}");
        }

        private static void EnsureBootstrapScene(string projectRoot)
        {
            var scenesDirectory = Path.Combine(projectRoot, "Assets", "Scenes");
            Directory.CreateDirectory(scenesDirectory);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.AddComponent<Camera>();

            var canvasObject = new GameObject("Bootstrap UI");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            var statusObject = CreateText(canvasObject.transform, "Status", "جاري الاتصال بالخادم...");
            var inputObject = new GameObject("Player Name", typeof(RectTransform), typeof(CanvasRenderer), typeof(InputField));
            inputObject.transform.SetParent(canvasObject.transform, false);
            var input = inputObject.GetComponent<InputField>();

            var resultObject = CreateText(canvasObject.transform, "Result", "");

            var controllerObject = new GameObject("Bootstrap Controller");
            var controller = controllerObject.AddComponent<BootstrapSceneController>();

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("statusText").objectReferenceValue = statusObject.GetComponent<Text>();
            serialized.FindProperty("playerNameInput").objectReferenceValue = input;
            serialized.FindProperty("resultText").objectReferenceValue = resultObject.GetComponent<Text>();
            serialized.ApplyModifiedProperties();

            var scenePath = Path.Combine("Assets", "Scenes", "Bootstrap.unity");
            EditorSceneManager.SaveScene(scene, scenePath);

            var scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            EditorBuildSettings.scenes = scenes;
        }

        private static GameObject CreateText(Transform parent, string name, string text)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            var textComponent = textObject.GetComponent<Text>();
            textComponent.text = text;
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = 32;
            textComponent.color = Color.white;
            textComponent.alignment = TextAnchor.MiddleCenter;
            return textObject;
        }
    }
}
