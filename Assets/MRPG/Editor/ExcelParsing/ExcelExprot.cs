using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EditorTable
{
    public class ExcelExprot
    {
        private string dataPaht;
        private const string serverJsonExtension = "server_{0}.json";
        private const string clientJsonExtensio = "client_{0}.json";

        class ColumnData
        {
            public int Index;
            public string Name;
            public bool IsArray;
            public string Type;
        }

        public ExcelExprot(string dataPath)
        {
            dataPaht = dataPath;
            if (dataPaht.EndsWith("/") == false)
            {
                dataPaht += "/";
            }
        }

        public void Exprot(string fullName)
        {
            Debug.Log($"Exprot {fullName}");

            using (FileStream stream = File.Open(fullName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                IWorkbook book = null;
                book = new XSSFWorkbook(stream);

                int max = book.NumberOfSheets;
                for (int sheetIndex = 0; sheetIndex < max; sheetIndex++)
                {
                    string sheetName = book.GetSheetName(sheetIndex);
                    ISheet sheet = book.GetSheet(sheetName);

                    if (sheetName.IndexOf("#") >= 0)
                    {
                        continue;
                    }

                    ExprotClient(sheet);
                }
            }
        }

        /// <summary>
        /// 파일명을 얻어온다
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        private string GetFirstName(ISheet sheet)
        {
            IRow row = sheet.GetRow(0);
            if (row == null)
                return "";
            ICell cell = row.GetCell(0);
            string strName = GetCellString(cell);

            if (string.IsNullOrEmpty(strName)) return "";

            string[] arr = strName.Split(':');
            if (arr.Length != 2 || arr[0].Equals("name") == false)
            {
                return "";
            }

            return arr[1];
        }

        /// <summary>
        /// 클라이언트 Row가 있는지 검사
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="rowNum"></param>
        /// <returns></returns>
        private bool IsKeyRow(ISheet sheet, int rowNum, string data)
        {
            IRow row = sheet.GetRow(rowNum);
            ICell cell = row.GetCell(0);
            string strName = GetCellString(cell);

            if (string.IsNullOrEmpty(strName)) return false;
            strName = strName.ToLower();
            return strName.Equals(data);
        }

        /// <summary>
        /// row의 칼럼데이터 리스트를 작성
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="rowNum"></param>
        /// <returns></returns>
        private List<ColumnData> GetColumeList(ISheet sheet, int rowNum, int dataTypeRowNum)
        {
            List<ColumnData> lstColumnIndex = new List<ColumnData>();
            IRow row = sheet.GetRow(rowNum);
            for (int IndexCell = 1; IndexCell < row.LastCellNum; IndexCell++)
            {
                ICell cell = null;
                cell = row.GetCell(IndexCell);
                if (cell == null || cell.ToString().Length == 0)
                {
                    continue;
                }

                IRow dataTypeRow = sheet.GetRow(dataTypeRowNum);
                var dataCell = dataTypeRow.GetCell(IndexCell);
                if (!dataCell.StringCellValue.Contains("[]"))
                {
                    lstColumnIndex.Add(new ColumnData() { Name = cell.StringCellValue, Index = IndexCell, IsArray = false });
                }
                else
                {
                    // dataCell.StringCellValue 가 int[] 인지 string[] 인지 혹은 다른 타입인지 체크 하고 싶다
                    string type = "";
                    if (dataCell.StringCellValue.Contains("int[]"))
                    {
                        type = "INT";
                    }
                    else if (dataCell.StringCellValue.Contains("string[]"))
                    {
                        type = "STRING";
                    }

                    lstColumnIndex.Add(
                        new ColumnData()
                        {
                            Name = cell.StringCellValue,
                            Index = IndexCell,
                            IsArray = true,
                            Type = type,
                        });
                }
            }

            return lstColumnIndex;
        }

        private void ExprotClient(ISheet sheet)
        {
            int clientRowNum = 0;
            for (clientRowNum = 1; clientRowNum <= 2; clientRowNum++)
            {
                // 클라이언트 Row 인지 검사
                if (IsKeyRow(sheet, clientRowNum, "client"))
                {
                    break;
                }
            }
            int dataTypeRowNum = 0;
            for (dataTypeRowNum = 1; dataTypeRowNum <= 5; dataTypeRowNum++)
            {
                // dataType Row 인지 검사
                if (IsKeyRow(sheet, dataTypeRowNum, "datatype"))
                {
                    break;
                }
            }

            int dataRowNum = 0;
            for (dataRowNum = 1; dataRowNum <= 5; dataRowNum++)
            {
                // dataType Row 인지 검사
                if (IsKeyRow(sheet, dataRowNum, "data"))
                {
                    break;
                }
            }

            // 칼럼 목록을 작성
            List<ColumnData> lstColumnIndex = GetColumeList(sheet, clientRowNum, dataTypeRowNum);

            ParsingAndSaveFile(sheet, lstColumnIndex, dataRowNum, string.Format(clientJsonExtensio, sheet.SheetName));
        }

        private void ParsingAndSaveFile(ISheet sheet, List<ColumnData> lstColumnIndex, int rowDataStart, string firstName)
        {
            Dictionary<string, Dictionary<string, object>> dicGroup = new Dictionary<string, Dictionary<string, object>>();
            for (int rowIdx = rowDataStart; rowIdx <= sheet.LastRowNum; rowIdx++)
            {
                string ID = "";
                IRow row = sheet.GetRow(rowIdx);
                if (row == null)
                {
                    break;
                }

                Dictionary<string, object> dic = new Dictionary<string, object>();
                for (int cellListInex = 0; cellListInex < lstColumnIndex.Count; cellListInex++)
                {
                    int indexCell = lstColumnIndex[cellListInex].Index;
                    ICell cell = null;
                    cell = row.GetCell(indexCell);
                    if (cell == null || string.IsNullOrEmpty(cell.ToString()))
                    {
                        continue;
                    }


                    string value = "";
                    if (cell.CellType == CellType.Formula)
                    {
                        try
                        {
                            value = cell.NumericCellValue.ToString();
                        }
                        catch (System.Exception)
                        {
                            value = cell.StringCellValue.ToString();
                        }
                    }
                    else if (cell.CellType == CellType.String)
                    {
                        value = cell.StringCellValue;
                    }
                    else
                    {
                        value = cell.ToString();
                    }

                    if (dic.ContainsKey(lstColumnIndex[cellListInex].Name) == false)
                    {
                        if (!lstColumnIndex[cellListInex].IsArray)
                        {
                            dic.Add(lstColumnIndex[cellListInex].Name, value);
                        }
                        else
                        {
                            if (lstColumnIndex[cellListInex].Type == "STRING")
                            {
                                string[] strings = value.Split(',');
                                dic.Add(lstColumnIndex[cellListInex].Name, strings);
                            }
                            if (lstColumnIndex[cellListInex].Type == "INT")
                            {
                                int[] integers = Array.ConvertAll(value.Split(','), int.Parse);
                                dic.Add(lstColumnIndex[cellListInex].Name, integers);
                            }
                        }
                    }
                    else
                    {
                        Debug.LogError($"키중복  {lstColumnIndex[cellListInex].Name}");
                    }

                    // ID 만들기
                    if (cellListInex == 0)
                    {
                        if (cell.CellType == CellType.Formula)
                            ID = cell.NumericCellValue.ToString();
                        else if (cell.CellType == CellType.String)
                            ID = cell.StringCellValue;
                        else
                            ID = cell.ToString();
                    }
                }

                if (dic.Count == 0)
                {
                    break;
                }

                if (dicGroup.ContainsKey(ID) == false)
                {
                    dicGroup.Add(ID, dic);
                }
                else
                {
                    Debug.LogError($"error 키중복 {firstName} : {ID}");
                }
            }

            string save = JsonConvert.SerializeObject(dicGroup);
            System.IO.DirectoryInfo di = new DirectoryInfo(dataPaht);
            if (di.Exists == false)
            {
                di.Create();
            }

            // 보기 편한기 위해 줄내림 추가
            save = save.Replace("},\"", "},\n\"");

            Debug.LogWarning($"path {dataPaht} {firstName}");

            System.IO.File.WriteAllText(dataPaht + firstName, save, System.Text.Encoding.UTF8);
            UnityEditor.AssetDatabase.Refresh();
        }

        private string GetCellString(ICell cell)
        {
            if (cell != null && cell.CellType == CellType.String)
            {
                return cell.StringCellValue;
            }
            return null;
        }
    }
}
