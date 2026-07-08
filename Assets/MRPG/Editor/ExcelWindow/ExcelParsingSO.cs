using UnityEngine;

namespace MRPG
{
    [CreateAssetMenu(fileName = "ExcelParsingSO", menuName = "Scriptable Objects/ExcelParsingSO")]
    public class ExcelParsingSO : ScriptableObject
    {
        public string ExcelFilePath;
        public string JsonFilePath;
        public string ClassFilePath;
        public string ScriptableObjecPath;

        public string GetFullPathExcel()
        {
            string projectPath = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/Assets"));
            ExcelFilePath = ExcelFilePath.TrimStart('/', '\\');
            string fullPath = System.IO.Path.Combine(projectPath, ExcelFilePath);
            return fullPath;
        }

        public string GetFullPathJson()
        {
            string projectPath = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/Assets"));
            JsonFilePath = JsonFilePath.TrimStart('/', '\\');
            string fullPath = System.IO.Path.Combine(projectPath, JsonFilePath);
            return fullPath;
        }

        public string GetFullPathClass()
        {
            string projectPath = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/Assets"));
            ClassFilePath = ClassFilePath.TrimStart('/', '\\');
            string fullPath = System.IO.Path.Combine(projectPath, ClassFilePath);
            return fullPath;
        }

        public string GetPathScriptableObject()
        {
            return ScriptableObjecPath;
            //string fullPath;
            //if (!string.IsNullOrEmpty(ScriptableObjecPath))
            //{
            //    // Assets로 시작하면 Application.dataPath로 치환
            //    if (ScriptableObjecPath.Replace('\\', '/').StartsWith("Assets/"))
            //    {
            //        string relativePath = ScriptableObjecPath.Replace('\\', '/').Substring("Assets/".Length);
            //        fullPath = System.IO.Path.Combine(Application.dataPath, relativePath);
            //    }
            //    else
            //    {
            //        // 상대경로로 처리
            //        string projectPath = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/Assets"));
            //        fullPath = System.IO.Path.Combine(projectPath, ScriptableObjecPath.TrimStart('/', '\\'));
            //    }
            //}
            //else
            //{
            //    fullPath = string.Empty;
            //}

            //// 경로 구분자 통일
            //fullPath = fullPath.Replace('\\', '/');

            //return fullPath;
        }
    }
}
