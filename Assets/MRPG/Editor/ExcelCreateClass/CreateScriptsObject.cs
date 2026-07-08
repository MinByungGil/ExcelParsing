using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using static MRPG.CreateScriptString;

namespace MRPG
{
    public class CreateScriptsObject
    {
        private string _assetPath;
        private string _excelFilePath;
        private System.Type _typeValue;
        private ExcelTemplate _excelTemplate;

        public CreateScriptsObject(string excelfilePath, string assetPath, System.Type typeValue)
        {
            _excelFilePath = excelfilePath;
            _assetPath = assetPath;
            _typeValue = typeValue;
        }

        public UnityEngine.Object Create()
        {
            return LoadOrCreateAsset(_assetPath, _typeValue);
        }

        internal ISheet LoadExcelData(ExcelTemplate excelTemplate, Type entityType)
        {
            _excelTemplate = excelTemplate;
            IWorkbook book = LoadBook();

            ISheet sheet = book.GetSheet(excelTemplate.className);
            return sheet;
        }

        IWorkbook LoadBook()
        {
            using (FileStream stream = File.Open(_excelFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                if (Path.GetExtension(_assetPath) == ".xls") return new HSSFWorkbook(stream);
                else return new XSSFWorkbook(stream);
            }
        }

        public object GetEntityListFromSheet(ISheet sheet, Type entityType, Type typeValueItem)
        {
            List<string> excelColumnNames = _excelTemplate.Names;

            //Type listType = entityType.MakeArrayType(); //typeof(List<>).MakeGenericType(entityType);
            Type listType = typeof(List<>).MakeGenericType(typeValueItem);
            MethodInfo listAddMethod = listType.GetMethod("Add", new Type[] { typeValueItem });
            object list = Activator.CreateInstance(listType);

            for (int i = 0; i < _excelTemplate.DataRowLines.Count; i++)
            {
                IRow row = sheet.GetRow(_excelTemplate.DataRowLines[i]);
                if (row == null) break;

                ICell entryCell = row.GetCell(1);
                if (entryCell == null || entryCell.CellType == CellType.Blank) break;

                // skip comment row
                if (entryCell.CellType == CellType.String && entryCell.StringCellValue.StartsWith("#")) continue;

                var entity = CreateEntityFromRow(row, typeValueItem, sheet.SheetName);
                listAddMethod.Invoke(list, new object[] { entity });
            }
            return list;
        }

        public void SaveData(string className, object asset, object entities, Type typeValue)
        {
            var assetFields = typeValue.GetFields();

            int sheetCount = 0;

            foreach (var assetField in assetFields)
            {
                assetField.SetValue(asset, entities);
                break;
            }
        }

        List<string> GetFieldNamesFromSheetHeader(ISheet sheet)
        {
            IRow headerRow = sheet.GetRow(0);

            var fieldNames = new List<string>();
            for (int i = 0; i < headerRow.LastCellNum; i++)
            {
                var cell = headerRow.GetCell(i);
                if (cell == null || cell.CellType == CellType.Blank) break;
                fieldNames.Add(cell.StringCellValue);
            }
            return fieldNames;
        }

        // 각 갈럼을 돌며 데이터를 추출한다
        object CreateEntityFromRow(IRow row, Type entityType, string sheetName)
        {
            var entity = Activator.CreateInstance(entityType);

            List<string> columnNames = _excelTemplate.Names;

            for (int i = 0; i < columnNames.Count; i++)
            {
                FieldInfo entityField = entityType.GetField(
                    columnNames[i],
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                );
                if (entityField == null) continue;
                if (!entityField.IsPublic && entityField.GetCustomAttributes(typeof(SerializeField), false).Length == 0) continue;

                ICell cell = row.GetCell(_excelTemplate.DataCellNum[i]);
                if (cell == null) continue;

                try
                {
                    object fieldValue = CellToFieldObject(cell, entityField);
                    entityField.SetValue(entity, fieldValue);
                }
                catch
                {
                    throw new Exception(string.Format("Invalid excel cell type at row {0}, column {1}, {2} sheet.", row.RowNum, cell.ColumnIndex, sheetName));
                }
            }
            return entity;
        }

        static object CellToFieldObject(ICell cell, FieldInfo fieldInfo, bool isFormulaEvalute = false)
        {
            var type = isFormulaEvalute ? cell.CachedFormulaResultType : cell.CellType;

            switch (type)
            {
                case CellType.String:
                    if (fieldInfo.FieldType.IsEnum)
                        return Enum.Parse(fieldInfo.FieldType, cell.StringCellValue);
                    else if (fieldInfo.FieldType == typeof(int[]))
                    {
                        var strArr = cell.StringCellValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        var intArr = Array.ConvertAll(strArr, s => int.Parse(s.Trim()));
                        return intArr;
                    }
                    else if (fieldInfo.FieldType == typeof(string[]))
                    {
                        var strArr = cell.StringCellValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < strArr.Length; i++)
                            strArr[i] = strArr[i].Trim();
                        return strArr;
                    }
                    else
                        return cell.StringCellValue;
                case CellType.Boolean:
                    return cell.BooleanCellValue;
                case CellType.Numeric:
                    return Convert.ChangeType(cell.NumericCellValue, fieldInfo.FieldType);
                case CellType.Formula:
                    if (isFormulaEvalute) return null;
                    return CellToFieldObject(cell, fieldInfo, true);
                default:
                    Debug.LogError($"Unsupported cell type: {type} for field {fieldInfo.Name} in type {fieldInfo.DeclaringType.Name}");
                    if (fieldInfo.FieldType.IsValueType)
                    {
                        return Activator.CreateInstance(fieldInfo.FieldType);
                    }
                    return null;
            }
        }

        /// <summary>
        /// 스크립터블 오브젝트를 로드. 없으면 생성
        /// </summary>
        /// <param name="assetPath"></param>
        /// <param name="assetType"></param>
        /// <returns></returns>
        UnityEngine.Object LoadOrCreateAsset(string assetPath, Type assetType)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));

            var asset = AssetDatabase.LoadAssetAtPath(assetPath, assetType);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance(assetType);
                AssetDatabase.CreateAsset((ScriptableObject)asset, assetPath);
                asset.hideFlags = HideFlags.None;
            }

            return asset;
        }

        Type GetFindType(string typeName)
        {
            Type type = Type.GetType(typeName);
            if (type != null) return type;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType(typeName);
                if (type != null) return type;
            }
            return null;
        }
    }
}
