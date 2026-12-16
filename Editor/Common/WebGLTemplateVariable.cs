using System.IO;
using System.Linq;
using System.Reflection;
using MirraGames.SDK.Common;
using UnityEditor;
using UnityEngine;

namespace MirraGames.SDK.Editor
{
    // A custom variable of the project's WebGL template that a build processor sets for one build. Player Settings get
    // their own value back once that build ends.
    internal class WebGLTemplateVariable
    {
        private readonly string name;
        private bool isSet;
        private string previousValue;

        public WebGLTemplateVariable(string name)
        {
            this.name = name;
        }

        // PROJECT:<name> templates live in Assets/WebGLTemplates/<name>; built-in APPLICATION: templates declare nothing.
        public bool IsDeclared()
        {
            const string projectPrefix = "PROJECT:";
            string template = PlayerSettings.WebGL.template;
            if (string.IsNullOrEmpty(template) || !template.StartsWith(projectPrefix)) return false;
            string indexPath = Path.Combine(Application.dataPath, Naming.WebGLTemplates, template.Substring(projectPrefix.Length), "index.html");
            return File.Exists(indexPath) && File.ReadAllText(indexPath).Contains(name);
        }

        // Unity stores and passes a custom template variable only when its name is registered for the project.
        // PlayerSettings.templateCustomKeys is internal: the Player Settings window fills it when a template is selected.
        public bool Register()
        {
            PropertyInfo keys = typeof(PlayerSettings).GetProperty("templateCustomKeys", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            if (keys == null || !keys.CanWrite || keys.PropertyType != typeof(string[])) return false;
            string[] registered = (string[])keys.GetValue(null) ?? new string[0];
            if (!registered.Contains(name)) keys.SetValue(null, registered.Concat(new[] { name }).ToArray());
            return true;
        }

        public string GetValue()
        {
            return PlayerSettings.GetTemplateCustomValue(name) ?? "";
        }

        public void SetForBuild(string value)
        {
            if (!isSet) previousValue = GetValue();
            isSet = true;
            PlayerSettings.SetTemplateCustomValue(name, value);
            // A failed build may skip the post-build callback: the editor then restores the value once the build is over,
            // or on exit, when a batch script quits right after the build.
            EditorApplication.delayCall += Restore;
            EditorApplication.quitting += Restore;
        }

        public void Restore()
        {
            EditorApplication.quitting -= Restore;
            if (!isSet) return;
            isSet = false;
            PlayerSettings.SetTemplateCustomValue(name, previousValue);
        }
    }
}
