# ExcelParsing

ExcelParsing은 게임 데이터가 담긴 Excel 시트를 **JSON, C# 데이터 클래스, Unity ScriptableObject 에셋**으로 변환하는 Unity Editor 도구입니다. 스킬 테이블처럼 스프레드시트에서 관리하는 데이터를 Unity 프로젝트에서 사용할 수 있는 형태로 만듭니다.

## 변환 흐름

1. Unity Editor의 UI Toolkit 창에서 입력 폴더와 출력 경로를 지정하고 Excel 파일을 선택합니다.
2. NPOI로 시트의 열 이름, 타입, 값을 읽습니다. JSON 내보내기와 함께 시트 구조에 맞는 C# 클래스 및 여러 테이블을 모으는 `Tables` 클래스를 생성합니다.
3. 생성된 C# 코드가 Unity에서 컴파일되면, 에디터에서 시트의 데이터를 해당 타입에 매핑하고 ScriptableObject 에셋으로 저장합니다.

샘플 스킬 테이블은 [Assets/Excel](Assets/Excel)에서 볼 수 있습니다.

## 핵심 코드

| 구현 | 소스 |
| --- | --- |
| 파일 선택, 출력 경로 설정, 변환 작업 호출 | [ExcelParsingEditor.cs](Assets/MRPG/Editor/ExcelWindow/ExcelParsingEditor.cs) |
| 시트 읽기와 JSON 내보내기 | [ExcelExprot.cs](Assets/MRPG/Editor/ExcelParsing/ExcelExprot.cs) |
| 시트 구조에 맞춘 C# 코드 생성 | [CreateScriptString.cs](Assets/MRPG/Editor/ExcelCreateClass/CreateScriptString.cs) · [CreateTablesScriptString.cs](Assets/MRPG/Editor/ExcelCreateClass/CreateTablesScriptString.cs) |
| 시트 데이터를 생성된 타입에 매핑하고 Unity 에셋으로 저장 | [CreateScriptsObject.cs](Assets/MRPG/Editor/ExcelCreateClass/CreateScriptsObject.cs) |

## Unity에서 열기

프로젝트에 기록된 Unity 버전은 **6000.5.1f1**입니다. Git LFS로 관리되는 NPOI DLL을 받으려면 Git LFS가 설치되어 있어야 합니다.

```bash
git clone https://github.com/MinByungGil/ExcelParsing.git
cd ExcelParsing
git lfs pull
```

Unity Hub에서 프로젝트를 엽니다. 현재 [MRPGEDITOR.asmdef](Assets/MRPG/Editor/MRPGEDITOR.asmdef)가 저장소에 없는 어셈블리 GUID를 참조하므로, 에디터 컴파일 전에 해당 참조를 확인해야 합니다.

컴파일이 완료되면 Unity 메뉴에서 **Tools > ExcelParsingEditor**를 엽니다. 기본 입력 경로 `Excel`을 프로젝트 루트 기준 `Assets/Excel`로 설정하면 저장소에 포함된 샘플을 선택할 수 있습니다.

## 외부 라이브러리

Excel 파일을 읽는 데 NPOI를 사용합니다. 배포본에 포함된 [NPOI 라이선스](Assets/ExcelImporter/Editor/NPOI/LICENSE)를 참고하세요.
