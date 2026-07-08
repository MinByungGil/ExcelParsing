using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace MRPG
{
    public class CreateScriptString
    {
        private readonly string _excelFullPath;
        private readonly string _savePath;

        public class ExcelTemplate
        {
            public string className { get; set; }
            public List<string> EntityFields { get; set; }
            public List<string> Names { get; set; }

            public List<int> DataCellNum { get; set; }

            public int TypeRowLine { get; set; }
            public List<int> DataRowLines { get; set; }
        }

        public CreateScriptString(string excelName, string savePath)
        {
            _excelFullPath = excelName;
            _savePath = savePath;
        }

        public List<ExcelTemplate> GetDatas()
        {
            string fileName = Path.GetFileNameWithoutExtension(_excelFullPath);
            var excelTemplates = GetExcelTemplates(_excelFullPath);
            return excelTemplates;
        }


        public string Exprot()
        {
            string fileName = Path.GetFileNameWithoutExtension(_excelFullPath);
            var excelTemplates = GetExcelTemplates(_excelFullPath);

            string path = string.Empty;
            foreach (var item in excelTemplates)
            {
                var scriptString = BuildScriptString(new List<ExcelTemplate>() { item });
                string savePath = Path.ChangeExtension(Path.Combine(_savePath, item.className + "_table"), "cs");
                string scriptStringCRLF = scriptString.Replace("\r\n", "\n").Replace("\n", "\r\n"); // 모든 줄바꿈을 CRLF로 변환
                File.WriteAllText(savePath, scriptStringCRLF, Encoding.UTF8);
                path += savePath + ",";
            }
            return path;
        }

        List<string> GetSheetNames(string excelPath)
        {
            var sheetNames = new List<string>();
            using (FileStream stream = File.Open(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IWorkbook book = null;
                if (Path.GetExtension(excelPath) == ".xls") book = new HSSFWorkbook(stream);
                else book = new XSSFWorkbook(stream);

                for (int i = 0; i < book.NumberOfSheets; i++)
                {
                    var sheet = book.GetSheetAt(i);

                    if (sheet.SheetName.IndexOf("#") == 0)
                    {
                        continue;
                    }

                    sheetNames.Add(sheet.SheetName);
                }
            }
            return sheetNames;
        }

        public List<ExcelTemplate> GetExcelTemplates(string excelPath)
        {
            var templates = new List<ExcelTemplate>();
            using (FileStream stream = File.Open(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IWorkbook book = null;
                if (Path.GetExtension(excelPath) == ".xls") book = new HSSFWorkbook(stream);
                else book = new XSSFWorkbook(stream);
                for (int i = 0; i < book.NumberOfSheets; i++)
                {
                    var sheet = book.GetSheetAt(i);
                    if (sheet.SheetName.IndexOf("#") == 0)
                    {
                        continue;
                    }

                    var template = GetExcelTemplate(sheet);
                    template.className = sheet.SheetName;
                    templates.Add(template);
                }
            }
            return templates;
        }

        ExcelTemplate GetExcelTemplate(ISheet sheet)
        {
            string client = "CLIENT";
            int cleinetRowIndex = 0;

            string dataType = "DATATYPE";
            int dataTypeRowIndex = 0; // 타입라인
            int dataRowIndex = 0; // 데이터라인

            for (int i = 0; i < sheet.LastRowNum; i++)
            {
                IRow headerRowTemp = sheet.GetRow(i);
                var cell = headerRowTemp.GetCell(0);
                if (cell.StringCellValue == client)
                {
                    cleinetRowIndex = i;
                    break;
                }
            }

            for (int i = 0; i < sheet.LastRowNum; i++)
            {
                IRow headerRowTemp = sheet.GetRow(i);
                var cell = headerRowTemp.GetCell(0);
                if (cell.StringCellValue == dataType)
                {
                    dataTypeRowIndex = i;
                    break;
                }
            }
            IRow headerRow = sheet.GetRow(cleinetRowIndex);
            IRow dataTypeRow = sheet.GetRow(dataTypeRowIndex);

            var fieldNames = new List<string>();
            var Names = new List<string>();
            var CellIndexs = new List<int>();
            var DataRowIndexs = new List<int>();
            for (int i = 1; i < headerRow.LastCellNum; i++)
            {
                var cell = headerRow.GetCell(i);
                if (cell == null || cell.CellType == CellType.Blank) continue;
                string fieldName = cell.StringCellValue;

                var cellDataType = dataTypeRow.GetCell(i);
                if (cellDataType == null || cellDataType.CellType == CellType.Blank) continue;
                string fieldName2 = cellDataType.StringCellValue;


                fieldNames.Add($"public \t{fieldName2}\t{fieldName};");
                Names.Add(fieldName);
                CellIndexs.Add(i);
            }


            for (int i = 0; i < sheet.LastRowNum; i++)
            {
                IRow headerRowTemp = sheet.GetRow(i);

                if (headerRowTemp == null)
                    continue;

                var cell = headerRowTemp.GetCell(0);
                if (cell == null || i <= dataTypeRowIndex)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(cell.StringCellValue))
                {
                    DataRowIndexs.Add(i);
                }
            }


            return new ExcelTemplate()
            {
                EntityFields = fieldNames,
                Names = Names,
                DataCellNum = CellIndexs,
                TypeRowLine = dataTypeRowIndex,
                DataRowLines = DataRowIndexs,
            };
        }

        /// <summary>
        /// 기본 테이블
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="excelTemplates"></param>
        /// <returns></returns>
        private string BuildScriptString(List<ExcelTemplate> excelTemplates)
        {
            string sum = GetUsingString() + "\n\n";
            for (int i = 0; i < excelTemplates.Count; i++)
            {
                var excelData = excelTemplates[i];

                string scriptString = GetScriptTempleteString();
                scriptString = scriptString.Replace("#ASSETSCRIPTNAME#", excelData.className);

                foreach (string sheetName in excelData.EntityFields)
                {
                    string fieldString = sheetName + "\n\t#ENTITYFIELDS#";
                    scriptString = scriptString.Replace("#ENTITYFIELDS#", fieldString);
                }

                scriptString = scriptString.Replace("#ENTITYFIELDS#", "");

                scriptString += " \n ";
                sum += scriptString;
            }

            for (int i = 0; i < excelTemplates.Count; i++)
            {
                var excelData = excelTemplates[i];

                string scriptString = GetScriptListString();
                scriptString = scriptString.Replace("#ASSETSCRIPTNAME#", excelData.className);

                scriptString = scriptString.Replace("#ENTITYFIELDS#", "");

                scriptString += " \n ";
                sum += scriptString;
            }

            return sum;
        }

        string GetUsingString()
        {
            return
            @"using System;
using MRPG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;";
        }

        string GetScriptTempleteString()
        {
            return
                @"

[System.Serializable]
public partial class #ASSETSCRIPTNAME#Item
{
    #ENTITYFIELDS#
}";
        }

        string GetScriptListString()
        {
            return
                @"
public partial class #ASSETSCRIPTNAME#_table : ScriptableObject
{
	
    public List<#ASSETSCRIPTNAME#Item> listDatas = new();
    public Dictionary<string, #ASSETSCRIPTNAME#Item> Datas = new();

    private void OnEnable()
    {
        Datas.Clear();
        foreach (var item in listDatas)
        {
            Datas[item.ID] = item;
        }
    }
}";
        }


        string GetCurrentScriptDirectory()
        {
            // 이 메서드가 정의된 어셈블리의 경로를 가져옵니다.
            string codeBase = Assembly.GetExecutingAssembly().Location;
            string directory = Path.GetDirectoryName(codeBase);
            return directory;
        }
    }
}
