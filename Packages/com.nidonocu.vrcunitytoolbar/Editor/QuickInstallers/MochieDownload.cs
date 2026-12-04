#if UNITY_EDITOR
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using UnityEditor;
using UnityEngine;
#if VRC_SDK_VRCSDK3
using VRC.SDKBase.Editor;
#endif

namespace UnityToolbarExtender.Nidonocu.QuickInstallers
{
    [InitializeOnLoad]
    public static class MochieDownload
    {
        public const string ShaderName = "Mochie/Standard";
        public const string MochieVCCLink = "vcc://vpm/addRepo?url=https%3A%2F%2Fmochiescode.github.io%2FMochies-Unity-Shaders%2Findex.json";
        public const string MochieVCCClipboard = "https://mochiescode.github.io/Mochies-Unity-Shaders/index.json";
        public const string MochieContributorsUrl = "https://github.com/MochiesCode/Mochies-Unity-Shaders/graphs/contributors?from=2026-10-01T23%3A00%3A00.000Z&to=2026-12-30T23%3A00%3A00.000Z";

        public static VRExtensionButtonsSettings settings;

        public static SerializedObject settingsObject;

        static MochieDownload()
        {
            EditorApplication.update += WaitForEditorReady;
        }

        private static void WaitForEditorReady()
        {
            if (!EditorApplication.isCompiling && !EditorApplication.isUpdating)
            {
                EditorApplication.update -= WaitForEditorReady;
                Initialize();
            }
        }

        private static void Initialize()
        {
            settings = VRExtensionButtons.settings;
            settingsObject = VRExtensionButtons.settingsObject;
            settingsObject.Update();

            if (CheckInstalledPackage.IsShaderPresent(ShaderName))
            {
                var dontUpdateCheck = settingsObject.FindProperty(nameof(VRExtensionButtonsSettings.NoMochieAutoUpdate));
                if (dontUpdateCheck.boolValue)
                {
                    return;
                }

                var lastFeedTime = settingsObject.FindProperty(nameof(VRExtensionButtonsSettings.InstalledMochieVersion));
                // If the value is blank, we never managed this user's Mochie install
                if (lastFeedTime.stringValue == string.Empty)
                {
                    return;
                }
                else
                {
                    MochieDownloadInfoUI.DisplayUI();
                    settingsObject.FindProperty(nameof(VRExtensionButtonsSettings.NoMochieAutoUpdate)).boolValue = true;
                    settingsObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(settings);
                }
            }
        }

        [MenuItem("Tools/Nidonocu/Quick Installers/Mochie Shader", false, 1001)]
        public static void RequestInstall()
        {
            MochieDownloadInfoUI.DisplayUI();
            settingsObject.FindProperty(nameof(VRExtensionButtonsSettings.NoMochieAutoUpdate)).boolValue = true;
            settingsObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(settings);
        }
    }

    public class MochieDownloadInfoUI : EditorWindow
    {
        public static void DisplayUI()
        {
            var window = GetWindow<MochieDownloadInfoUI>(true, "VRC Unity Toolbar - Mochie Update");
            window.minSize = new Vector2(500, 800);
            window.maxSize = new Vector2(500, 800);
            window.ShowModal();
        }

        private Texture WarningIcon;

        private Texture StopIcon;

        public void OnGUI()
        {
            if (WarningIcon == null)
            {
                WarningIcon = EditorGUIUtility.IconContent(@"d_console.warnicon").image;
            }

            if (StopIcon == null)
            {
                StopIcon = EditorGUIUtility.IconContent(@"d_console.erroricon").image;
            }

            var WrappedLabelStyle = new GUIStyle(EditorStyles.wordWrappedLabel);
            var headerStyle = new GUIStyle(EditorStyles.wordWrappedLabel) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            var boldStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 14, alignment = TextAnchor.MiddleCenter };

            GUILayout.BeginVertical();
            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            GUILayout.Label(new GUIContent(WarningIcon), GUILayout.MaxHeight(48f));
            GUILayout.Label("Mochie Shader Automatic Update is no longer supported",
                headerStyle, GUILayout.MaxHeight(48f));
            GUILayout.EndHorizontal();
            GUILayout.Space(10);

            GUILayout.Label(
                "The VRC Unity Toolbar previously supported automatic updating of the Mochie Shader, however this feature has now been withdrawn.",
                WrappedLabelStyle
                );
            GUILayout.Label(
                "Following the release of version 2.0 of the shader, it is now available as a package that you can install using the VRChat Creator Companion.",
                WrappedLabelStyle
                );

            GUILayout.Space(20);

            GUILayout.BeginHorizontal();
            GUILayout.Label(new GUIContent(StopIcon), GUILayout.MaxHeight(48f));
            GUILayout.Label("Important Note: Mochie Shader is now heavily developed using AI (LLM) tools",
                headerStyle, GUILayout.MaxHeight(48f));
            GUILayout.EndHorizontal();
            GUILayout.Space(10);

            GUILayout.Label(
                "Upon inspecting the code repository of the Mochie shader, it is clear from the contribution history that extensive use of the 'Claude' coding agent was used in development of the 2.0 version. Over 57,757 changes were made using it.",
                WrappedLabelStyle
                );

            if (GUILayout.Button(new GUIContent("View Contributors Page on the Mochie Shader GitHub Repository", null, MochieDownload.MochieContributorsUrl)))
            {
                Application.OpenURL(MochieDownload.MochieContributorsUrl);
            }

            GUILayout.Space(5);

            GUILayout.Label("You can use the button above to see the contribution log to confirm this. There is no evidence of AI written code being used significantly for the development of any of the 1.x versions. The last known human authored version was 1.78.",
                WrappedLabelStyle
                );
            GUILayout.Space(10);

            GUILayout.Label("Given the current strong opinions in the VRChat and wider developer community over AI usage in VRChat content and other software development, I felt it prudent to let all current users that use this tool know about this before they choose to upgrade.",
                WrappedLabelStyle
                );
            GUILayout.Space(10);

            GUILayout.Label("The developer of the VRC Unity Toolbar, Nidonocu, does not like the encroachment of LLMs into this creative space of ours and does not like to make use of extensively 'Vibe coded' tools or packages. They will no longer be using new versions of this shader in their projects.",
                WrappedLabelStyle
                );

            GUILayout.Space(20);

            GUILayout.Label("If you wish to continue with using the new version of Mochie shader, click the button below to add the Mochie package repository to the VRChat Creator Companion or whatever package manager you use. The current version will be automatically removed during installation.",
                WrappedLabelStyle
                );

            GUILayout.Space(10);

            if (GUILayout.Button(new GUIContent("Add Mochie Package Listing to the Creator Companion", null, MochieDownload.MochieVCCClipboard), GUILayout.Height(24)))
            {
                Application.OpenURL(MochieDownload.MochieVCCLink);
                EditorUtility.DisplayDialog(
                        "VRC Unity Toolbar - Mochie Update",
                        "Check the Creator Companion or whatever package manager you use to continue.",
                        "OK");
            }
            GUILayout.Space(5);
            if (GUILayout.Button(new GUIContent("Copy package URL to Clipboard", null, MochieDownload.MochieVCCClipboard)))
            {
                GUIUtility.systemCopyBuffer = MochieDownload.MochieVCCClipboard;
                EditorUtility.DisplayDialog(
                        "VRC Unity Toolbar - Mochie Update",
                        "The URL has been placed on your clipboard. You will need to manually add it to the VCC or other package manager.",
                        "OK");
            }

            GUILayout.Space(20);

            GUILayout.Label("This dialog will not appear automatically again.",
                boldStyle);
            GUILayout.Space(5);
            GUILayout.Label("No further notifications will appear regarding the Mochie Shader, even if you continue to use an older version. This window can be accessed again from the Unity menu bar by going to:\nTools > Nidonocu > Quick Installers > Mochie Shader",
                WrappedLabelStyle
                );

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("I understand - Close this Window", GUILayout.Height(32)))
            {

                Close();
            }

            GUILayout.Space(10);

            GUILayout.EndVertical();
        }
    }
}
#endif