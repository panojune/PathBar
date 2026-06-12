# PathBar

Visual Studio 2022 (17.14+) / 2026 확장. 활성 에디터 하단에 현재 파일의 전체 경로를 표시합니다.

## 기능

- 에디터 창 아래 footer 영역에 현재 파일의 전체 경로 표시
- **더블클릭**: 해당 파일을 Windows 탐색기에서 선택된 상태로 열기
- **우클릭**: 현재 파일명(확장자 포함)을 클립보드에 복사
- **Ctrl + 우클릭**: 현재 파일의 전체 경로를 클립보드에 복사
- 텍스트 영역에서 마우스 드래그로 경로 일부 선택 가능
- VS 테마(다크/라이트)에 맞춰 자동으로 색상 적용 — 테마 변경 시 즉시 반영

## 빌드 방법

### 사전 요구사항
- Visual Studio 2022 (17.14 이상) 또는 Visual Studio 2026
- "Visual Studio extension development" 워크로드 설치

### 빌드
1. Visual Studio에서 `PathBar.slnx`를 엽니다.
2. NuGet 패키지가 자동 복원됩니다 (`Microsoft.VisualStudio.SDK 17.14`, `Microsoft.VSSDK.BuildTools 18.5`).
3. `Release` 빌드를 실행하면 `bin\Release\net472\PathBar.vsix` 가 생성됩니다.

`dotnet` CLI로도 빌드 가능합니다:
```
dotnet build PathBar.csproj -c Release
```

### 디버그 실행
- F5를 누르면 실험용 인스턴스(`/rootsuffix Exp`)가 실행되어 확장이 로드됩니다.

### 설치
- 생성된 `.vsix` 파일을 더블클릭하면 VSIX Installer가 실행됩니다.

## 구조

| 파일 | 역할 |
|------|------|
| `source.extension.vsixmanifest` | 확장 메타데이터, 설치 대상 VS 버전 정의 |
| `PathBar.csproj` | SDK-스타일(`Microsoft.NET.Sdk`) VSIX 프로젝트 정의 |
| `PathBar.slnx` | 솔루션 파일 |
| `PathBarMarginFactory.cs` | MEF Provider — 에디터 하단(`PredefinedMarginNames.Bottom`)에 마진 등록 |
| `PathBarMargin.cs` | footer UI + 클릭 동작 + 테마 색상 바인딩 |

## 참고
- 영감을 받은 원본 확장: [FilePathOnFooter (ShemeerNS)](https://marketplace.visualstudio.com/items?itemName=ShemeerNS.FilePathOnFooter)
