using EditorTable;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements; // 추가
using UnityEngine;
using UnityEngine.UIElements;

namespace MRPG
{
    public class ExcelParsingEditor : EditorWindow
    {
        [SerializeField] private VisualTreeAsset m_VisualTreeAsset;
        [SerializeField] private VisualTreeAsset m_ScrollBtn;

        private TextField excelField;
        private TextField jsonField;
        private TextField classField;
        private ExcelParsingSO so;
        private ExcelPanelScrollViewController excelFileList;
        private const string Tables = "Tables";

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            VisualElement visualTree = m_VisualTreeAsset.Instantiate();
            root.Add(visualTree);

            // TabView와 패널 찾기
            var panel1 = visualTree.Q<VisualElement>("TabPanel1");
            var panel2 = visualTree.Q<VisualElement>("TabPanel2");
            var panel3 = visualTree.Q<VisualElement>("TabPanel3");

            // 필드 바인딩
            excelField = panel2.Q<TextField>("ExcelFilePath");
            jsonField = panel2.Q<TextField>("JsonFilePath");
            classField = panel2.Q<TextField>("ClassFilePath");

            var tabView = visualTree.Q<TabView>("TabViewMain"); // TabView 쿼리

            TabbedMenuController controller = new TabbedMenuController(visualTree);
            controller.RegisterTabCallbacks();
            controller.OnTabSelected += (int idx) =>
            {
                // 선택된 탭에 따라 패널 표시
                panel1.style.display = idx == 0 ? DisplayStyle.Flex : DisplayStyle.None;
                panel2.style.display = idx == 1 ? DisplayStyle.Flex : DisplayStyle.None;
                panel3.style.display = idx == 2 ? DisplayStyle.Flex : DisplayStyle.None;
            };

            controller.SelectTabByIndex(0, true);

            // ObjectField 쿼리
            var excelSOField = panel2.Q<ObjectField>("ExcelSO");
            excelSOField.objectType = typeof(ExcelParsingSO);

            // ObjectField 값이 변경될 때 so에 할당
            excelSOField.RegisterValueChangedCallback(evt =>
            {
                so = evt.newValue as ExcelParsingSO;
                // 필요하다면 필드 값도 갱신
                if (so != null)
                {
                    excelField.value = so.ExcelFilePath;
                    jsonField.value = so.JsonFilePath;
                    classField.value = so.ClassFilePath;
                }
            });

            string[] guids = AssetDatabase.FindAssets("t:ExcelParsingSO");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                so = AssetDatabase.LoadAssetAtPath<ExcelParsingSO>(path);
            }

            excelSOField.value = so;

            excelFileList = new ExcelPanelScrollViewController(panel1, m_ScrollBtn, so, OnParseSelectedFiles, OnScriptObjFiles);

            // 초기값 설정
            excelField.value = so.ExcelFilePath;
            jsonField.value = so.JsonFilePath;
            classField.value = so.ClassFilePath;

            // 값 변경 시 SO에 저장
            excelField.RegisterValueChangedCallback(evt =>
            {
                so.ExcelFilePath = evt.newValue;
                EditorUtility.SetDirty(so);
            });
            jsonField.RegisterValueChangedCallback(evt =>
            {
                so.JsonFilePath = evt.newValue;
                EditorUtility.SetDirty(so);
            });
            classField.RegisterValueChangedCallback(evt =>
            {
                so.ClassFilePath = evt.newValue;
                EditorUtility.SetDirty(so);
            });
        }

        // SO 변경 감지 및 UI 갱신 (OnInspectorUpdate 활용)
        void OnInspectorUpdate()
        {
            // SO가 변경되었는지 확인 후 UI 갱신
            excelField.value = so.ExcelFilePath;
            jsonField.value = so.JsonFilePath;
            classField.value = so.ClassFilePath;
        }

        /// <summary>
        /// 파싱해서 스크립트 생성
        /// </summary>
        /// <param name="selectedFiles"></param>
        private void OnParseSelectedFiles(List<string> selectedFiles)
        {
            // 선택된 파일 목록을 처리하는 로직
            excelFileList.Log("OnParseSelectedFiles: " + string.Join(", ", selectedFiles));

            for (int i = 0; i < selectedFiles.Count; i++)
            {
                string filePath = so.GetFullPathExcel() + "/" + selectedFiles[i];
                excelFileList.Log($"시작 : {filePath}");
                ExcelExprot excelExprot = new ExcelExprot(so.GetFullPathJson());
                excelExprot.Exprot(filePath);
                excelFileList.Log($"끝 : {filePath}");
                CreateScriptString temp = new CreateScriptString(filePath, so.GetFullPathClass());
                string csFile = temp.Exprot();
                excelFileList.Log($"생성 끝 : {csFile}");
            }

            List<string> filePaths = new();
            for (int i = 0; i < selectedFiles.Count; i++)
            {
                string filePath = so.GetFullPathExcel() + "/" + selectedFiles[i];
                filePaths.Add(filePath);
            }

            var temp1 = new CreateTablesScriptString(Tables, filePaths.ToArray(), so.GetFullPathClass());

            excelFileList.Log($"끝");
        }

        private void OnScriptObjFiles(List<string> selectedFiles)
        {
            // 선택된 파일 목록을 처리하는 로직
            excelFileList.Log("OnScriptObjFiles: " + string.Join(", ", selectedFiles));

            //System.Type assetType = typeof(Tables);
            //LoadOrCreateAsset(assetPath, assetType);

            // 선택된 엑셀 파일들
            for (int i = 0; i < selectedFiles.Count; i++)
            {
                string excelfilePath = so.GetFullPathExcel() + "/" + selectedFiles[i];
                CreateScriptString temp = new CreateScriptString(excelfilePath, so.GetFullPathClass());
                var excelTemplates = temp.GetExcelTemplates(excelfilePath);

                ImportSheetExcel(excelfilePath, excelTemplates);
            }

            excelFileList.Log($"끝");
        }

        private void ImportSheetExcel(string excelfilePath, List<CreateScriptString.ExcelTemplate> excelTemplates)
        {
            // 시트별로 스크립트 오브젝트 생성
            foreach (var item in excelTemplates)
            {
                string className = item.className + "_table";
                var typeValue = GetFindType(className);
                string assetName = className + ".asset";
                string assetPath = so.GetPathScriptableObject() + $"/{assetName}";
                CreateScriptsObject sc = new CreateScriptsObject(excelfilePath, assetPath, typeValue);

                className = item.className + "Item";
                var typeValueItem = GetFindType(className);

                UnityEngine.Object asset = sc.Create();
                var sheet = sc.LoadExcelData(item, typeValueItem);
                object entities = sc.GetEntityListFromSheet(sheet, typeValue, typeValueItem);
                sc.SaveData(className, asset, entities, typeValue);

                EditorUtility.SetDirty(asset);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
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
