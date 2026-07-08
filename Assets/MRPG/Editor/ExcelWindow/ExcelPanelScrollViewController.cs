using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace MRPG
{
    public class ExcelPanelScrollViewController
    {
        private readonly Action<List<string>> _onParseSelected;
        private readonly Action<List<string>> _onScriptObjSelected;
        private VisualElement _root;

        public ExcelPanelScrollViewController(
            VisualElement root,
            VisualTreeAsset btn,
            ExcelParsingSO excelParsingSO,
            Action<List<string>> onParseSelected, // 콜백 추가
            Action<List<string>> onScriptObjSelected = null // 스크립트 오브젝트 생성 콜백 추가 (선택 사항
        )
        {
            _root = root;
            _onParseSelected = onParseSelected;
            _onScriptObjSelected = onScriptObjSelected;

            VisualElement scrollView = root.Q<VisualElement>("ScrollView");
            scrollView.Clear(); // 기존 요소 제거
            // Excel 파일 목록 가져오기

            string[] excelFiles = System.IO.Directory.GetFiles(excelParsingSO.GetFullPathExcel(), "*.xlsx", System.IO.SearchOption.AllDirectories);
            foreach (string filePath in excelFiles)
            {
                if (filePath.IndexOf("~") >= 0) continue; // 임시 파일 제외
                // 버튼 생성
                var button = btn.Instantiate();
                button.Q<Button>("LabelExcelFile").text = System.IO.Path.GetFileName(filePath);
                button.Q<Button>("LabelExcelFile").clicked += () => OnClicked(button);
                // 스크롤 뷰에 추가
                scrollView.Add(button);
            }

            ButtonLinked(root);
        }

        private void ButtonLinked(VisualElement root)
        {
            // BtnAllSelect 버튼 클릭 시 모든 토글의 상태를 반전
            root.Q<Button>("BtnAllSelect").clicked += () =>
            {
                VisualElement scrollView = root.Q<VisualElement>("ScrollView");
                var toggles = scrollView.Query<Toggle>().ToList();
                bool allChecked = toggles.All(t => t.value);
                foreach (var toggle in toggles)
                {
                    toggle.value = !allChecked;
                }
            };

            root.Q<Button>("BtnParsing").clicked += () =>
            {
                var selected = Get();
                _onParseSelected?.Invoke(selected);
            };

            root.Q<Button>("BtnScriptObj").clicked += () =>
            {
                var selected = Get();
                _onScriptObjSelected?.Invoke(selected);
            };

            List<string> Get()
            {
                VisualElement scrollView = root.Q<VisualElement>("ScrollView");
                var selected = new List<string>();
                foreach (var button in scrollView.Children())
                {
                    var toggle = button.Q<Toggle>("Toggle");
                    if (toggle != null && toggle.value)
                    {
                        var label = button.Q<Button>("LabelExcelFile");
                        if (label != null)
                            selected.Add(label.text);
                    }
                }

                return selected;
            }
        }

        private void OnClicked(VisualElement btn)
        {
            btn.Q<Toggle>("Toggle").value = !btn.Q<Toggle>("Toggle").value;
        }

        public void Log(string message)
        {
            _root.Q<Label>("LabelLog").text += message + "\n";
        }
    }
}