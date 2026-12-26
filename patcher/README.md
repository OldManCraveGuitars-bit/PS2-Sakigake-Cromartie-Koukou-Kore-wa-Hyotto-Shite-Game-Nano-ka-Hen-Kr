# 한글 패처 v1.1 빌드

일반 사용자는 [릴리스](https://github.com/OldManCraveGuitars-bit/PS2-Sakigake-Cromartie-Koukou-Kore-wa-Hyotto-Shite-Game-Nano-ka-Hen-Kr/releases/tag/v1.1)에서 EXE 한 개를 받으면 됩니다.

이 폴더는 Windows용 적용 도구의 C# 소스입니다. 빌드에는 Windows의 .NET Framework 4.x C# 컴파일러, [Xdelta 3.2.1](https://github.com/jmacd/xdelta/releases/tag/v3.2.1)과 해당 버전의 두 차분 파일 및 CUE가 필요합니다. 빌드 스크립트에서 입력 파일의 SHA-256을 확인합니다.

| EXE 내장 리소스 | 빌드 입력 |
| --- | --- |
| `iso.patch` | `Cromartie-KR-CD.xdelta` |
| `bin.patch` | `Cromartie-KR.xdelta` |
| `cue` | `Cromartie-KR.cue` |
| `xdelta3` | `xdelta3.exe` |

저장소 루트에서 다음과 같이 빌드합니다.

```powershell
.\patcher\build.ps1 -DeltaFolder .\inputs -Xdelta .\inputs\xdelta3.exe
```

결과는 `dist\Cromartie-Kr-Patcher-v1.1.exe`입니다. 컴파일 환경과 시각에 따라 직접 빌드한 EXE 해시는 달라질 수 있습니다. 출력된 게임 파일은 [패치 전후 SHA-256](../README.md#패치-전후-해시)과 대조합니다.

Xdelta는 Joshua MacDonald의 도구로 [Apache-2.0](../licenses/xdelta3-LICENSE.txt)을 따릅니다. 게임에 사용한 글꼴은 Noto Sans CJK KR, 나눔명조, Galmuri입니다. [고지문](../licenses/)은 EXE에도 포함됩니다.
