using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using static MRPG.CreateScriptString;

namespace MRPG
{
    public class CreateTablesScriptString
    {
        CreateScriptString[] createScriptStrings;

        public CreateTablesScriptString(string csFileName, string[] excelNames, string savePath)
        {
            List<ExcelTemplate> excelTemplates = new List<ExcelTemplate>();

            createScriptStrings = new CreateScriptString[excelNames.Length];
            for (int i = 0; i < excelNames.Length; i++)
            {
                createScriptStrings[i] = new CreateScriptString(excelNames[i], savePath);
                excelTemplates.AddRange(createScriptStrings[i].GetDatas());
            }

            ExportTablesScript(csFileName, excelTemplates, savePath);
        }

        public string ExportTablesScript(string csFileName, List<ExcelTemplate> excelTemplates, string savePath)
        {
            var scriptString = BuildScriptString2(csFileName, excelTemplates);
            string path = Path.ChangeExtension(Path.Combine(savePath, csFileName), "cs");
            string scriptStringCRLF = scriptString.Replace("\r\n", "\n").Replace("\n", "\r\n"); // 모든 줄바꿈을 CRLF로 변환
            File.WriteAllText(path, scriptStringCRLF, Encoding.UTF8);
            AssetDatabase.Refresh();
            return path;
        }

        private string BuildScriptString2(string fileName, List<ExcelTemplate> excelTemplates)
        {
            string sum = GetUsingString() + "\n\n";

            // Tables 클래스 생성
            var tableFields = new StringBuilder();
            foreach (var excelData in excelTemplates)
            {
                tableFields.AppendLine($"\tpublic {excelData.className}_table {excelData.className}Table;");
            }
            string tablesClass = GetScriptTablesBase()
                // .Replace("#ASSETSCRIPTNAME#", fileName)
                .Replace("#ENTITYFIELDS#", tableFields.ToString());
            sum += tablesClass;

            return sum;
        }


        string GetUsingString()
        {
            return
            @"using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;";
        }


        string GetScriptTablesBase()
        {
            return
            @"
public class Tables:MonoBehaviour
{
    public static Tables Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

#ENTITYFIELDS#
}
"
;
        }
    }
}
