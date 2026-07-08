using EditorTable;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MRPG
{
    public class CustomMenu
    {
        // Start is called before the first frame update
        //[MenuItem("Tools/TableExcelEditorMultFile")]
        //static void OpenTableExcelEditor()
        //{
        //    EditorTableExcelMultFile.OpenWindow();
        //}

        [MenuItem("Tools/ExcelParsingEditor")]
        static void OpenExcelParsingEditor()
        {
            ExcelParsingEditor window = EditorWindow.GetWindow<ExcelParsingEditor>("Excel Parsing Editor");
            window.Show();
        }
    }
}