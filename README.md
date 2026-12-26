<p align="center">
  <img src="docs/title.png" alt="돌격!! 크로마티 고교 한글판 타이틀 화면" width="640">
</p>

# 돌격!! 크로마티 고교 ～이거 혹시 게임인가?! 편～ 한국어 패치 v1.1

**PlayStation 2 일본판 · SLPM-62417 · 한글화 기타 깎는 노인**

[**Windows용 한글 패처 v1.1 다운로드**](https://github.com/OldManCraveGuitars-bit/PS2-Sakigake-Cromartie-Koukou-Kore-wa-Hyotto-Shite-Game-Nano-ka-Hen-Kr/releases/download/v1.1/Cromartie-Kr-Patcher-v1.1.exe)　·　[릴리스](https://github.com/OldManCraveGuitars-bit/PS2-Sakigake-Cromartie-Koukou-Kore-wa-Hyotto-Shite-Game-Nano-ka-Hen-Kr/releases/tag/v1.1)　·　[게임 스크린샷](#게임-스크린샷)　·　[SHA-256 목록](SHA256SUMS.txt)

《魁!!クロマティ高校 ～これはひょっとしてゲームなのか!? 編～》에서 카미야마와 친구들이 자신들의 게임을 만드는 과정을 한국어로 즐길 수 있습니다. 대화에 끼어드는 타이밍과 선택에 따라 이야기가 달라집니다.

## 적용 방법

1. 직접 보유한 일본판의 **원본 BIN**을 준비합니다. 아래 표에서 파일 크기와 SHA-256을 확인하세요. CUE, 변환된 ISO, 이미 한글화한 파일은 입력할 수 없습니다.
2. Windows 64비트에서 `Cromartie-Kr-Patcher-v1.1.exe`를 실행합니다. 필요한 차분 데이터와 적용 도구가 들어 있어 EXE 하나만 받으면 됩니다.
3. **파일 선택**으로 원본 BIN을 열거나 창에 끌어 놓습니다. **폴더 선택**으로 400 MB 이상 공간이 있는 저장 폴더를 지정합니다.
4. 출력 형식을 고른 뒤 **한글 패치 적용**을 누릅니다. 패처는 원본과 결과물의 SHA-256을 대조하고 새 파일을 만듭니다. 같은 이름의 파일이 있으면 다른 폴더를 선택하세요.
5. 완료 후 게임을 새로 부팅합니다. 이전 버전에서 만든 에뮬레이터의 저장 상태를 자동으로 불러오지 마세요.

![한글 패처의 원본 파일 선택과 저장 폴더 설정](docs/patcher.png)

| 출력 형식 | 사용 방법 |
| --- | --- |
| **ISO** | PCSX2에서 ISO를 열거나 휴대용 기기에 복사합니다. PS2에서 OPL의 USB 또는 SMB를 쓴다면 게임 저장소의 `CD` 폴더에 ISO 한 개를 넣습니다. |
| **BIN + CUE** | 원본처럼 MODE2/2352 형식으로 보관할 때 선택합니다. 출력한 두 파일은 이름을 바꾸지 않고 같은 폴더에 둡니다. |

## 패치 전후 해시

SHA-256은 아래 파일 각각을 기준으로 합니다. 어느 출력 형식을 고르든 입력은 같은 일본판 BIN입니다.

| 단계 | 파일 | 바이트 | SHA-256 |
| --- | --- | ---: | --- |
| 패치 전 | 일본판 원본 BIN | 175,191,072 | `1cb502aa62faa0572cd77d4626544fdce1a1fffeafe0b144ee3c4a3d1aae812e` |
| 패치 후 | SLPM_624.17.Cromartie_KR.iso | 155,320,320 | `b38b81845da843b667099fd79d2754fc282f8dbda9f67739f3e1d73b8cb912ec` |
| 패치 후 | Cromartie-KR.bin | 178,375,680 | `d87fa99a35b8681bfad7d0aa4c03c9e02b5596977edf28b56d79735efbb85abe` |
| BIN용 트랙 정보 | Cromartie-KR.cue | 78 | `62ca0f25d72bab876b5158371b5663755c3736605077466130d8b655098f605e` |
| 배포 패처 | Cromartie-Kr-Patcher-v1.1.exe | 9,616,896 | `3d7b15e05d62d083273c1df082a80e35bda3c4a70702f0e3a9ec25595f20389c` |

Windows PowerShell에서 다음 명령으로 확인할 수 있습니다. 경로를 실제 파일 위치로 바꿔 주세요.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath "D:\PS2\일본판 원본.bin"
Get-FileHash -Algorithm SHA256 -LiteralPath "D:\PS2\SLPM_624.17.Cromartie_KR.iso"
```

## 한글화 내용과 v1.1 변경점

- 본편 대사 3,179개를 번역하고 인물 소개, 분기표, 메모리 카드 화면, 로딩 문구, 타이틀과 엔딩 크레딧을 한글화했습니다.
- 게임 라이브러리의 미니게임 13개에 맞춰 제목과 조작 설명, 화면 문구를 옮겼습니다. 8비트 장면에는 세로로 긴 한글 픽셀 글꼴을 사용했습니다.
- 오프닝과 엔딩곡에는 게임 내부에서 표시되는 자막을 넣었습니다. 엔딩 가사의 검은 띠를 없애고 글자에만 얇은 외곽선을 남겼습니다. 영상 1개와 음성 파일 408개는 원본과 바이트 단위로 일치합니다.
- **타이틀에서 START를 누르면 시작 메뉴가 열립니다.** 본편 대사 도중 START를 누르면 아래처럼 일시 정지 메뉴가 나타납니다. 좌우로 고르고 ○로 결정하세요. ×나 START를 누르면 대사를 이어 갑니다. 타이틀로 돌아가면 저장하지 않은 진행은 사라집니다.

![본편 일시 정지 메뉴](docs/pause.png)

## 게임 스크린샷

한글 패치 작업 중 PCSX2에서 캡처한 화면입니다. 이미지를 누르면 원본 크기로 볼 수 있습니다.

### 본편과 메뉴

| 교실에서 대화 상대 선택 | 게임 제작 루트와 분기표 |
| :---: | :---: |
| [![교실에서 대화 상대 선택](docs/screenshots/dialogue.png)](docs/screenshots/dialogue.png) | [![게임 제작 루트와 분기표](docs/screenshots/route.png)](docs/screenshots/route.png) |

| 메모리 카드 불러오기 | 게임 라이브러리에서 미니게임 선택 |
| :---: | :---: |
| [![메모리 카드 불러오기](docs/screenshots/memory-card.png)](docs/screenshots/memory-card.png) | [![게임 라이브러리에서 미니게임 선택](docs/screenshots/library.png)](docs/screenshots/library.png) |

### 미니게임

| 8비트 액션 미니게임 | 휴대용 게임기풍 야구 미니게임 |
| :---: | :---: |
| [![8비트 액션 미니게임](docs/screenshots/brawl.png)](docs/screenshots/brawl.png) | [![휴대용 게임기풍 야구 미니게임](docs/screenshots/bunt.png)](docs/screenshots/bunt.png) |

| 학교 복도 탐색 | 시간제한 퍼즐 |
| :---: | :---: |
| [![학교 복도 탐색](docs/screenshots/maze.png)](docs/screenshots/maze.png) | [![시간제한 퍼즐](docs/screenshots/puzzle.png)](docs/screenshots/puzzle.png) |

| 매점에서 주문하기 | 매점 심부름 성공 |
| :---: | :---: |
| [![매점에서 주문하기](docs/screenshots/shop.png)](docs/screenshots/shop.png) | [![매점 심부름 성공](docs/screenshots/mission.png)](docs/screenshots/mission.png) |

<details>
<summary>엔딩 화면 2장 펼쳐 보기</summary>

| 한글화 크레딧 | 엔딩 인사 |
| :---: | :---: |
| [![한글화 크레딧](docs/screenshots/credits.png)](docs/screenshots/credits.png) | [![엔딩 인사](docs/screenshots/thanks.png)](docs/screenshots/thanks.png) |

</details>

## 확인 범위

원본 BIN으로 두 가지 출력 형식을 다시 만들어 검증했습니다. PCSX2에서 타이틀과 본편 일시 정지, 타이틀 복귀를 확인했습니다. 실제 PS2와 OPL 조합은 아직 확인하지 못했습니다. 일부 배경의 작은 글씨, 인명 독음, 무자막 음성 및 분기별 자막 타이밍은 추가 검수가 필요합니다.

이 저장소는 비공식 한국어 패치입니다. 게임 디스크 이미지, BIOS, 세이브는 배포하지 않습니다. 게임과 원작의 권리는 각 권리자에게 있습니다.

[패처 소스와 빌드 방법](patcher/) · [Xdelta 및 글꼴 라이선스](licenses/) · [오류 제보](https://github.com/OldManCraveGuitars-bit/PS2-Sakigake-Cromartie-Koukou-Kore-wa-Hyotto-Shite-Game-Nano-ka-Hen-Kr/issues)
