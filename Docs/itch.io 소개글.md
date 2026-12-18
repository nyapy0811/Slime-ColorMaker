# itch.io 소개글 (1.0.0)

itch.io 프로젝트 페이지에 붙여 넣을 글과 설정값이다. `[ ]` 칸은 직접 채운다.

## 페이지 설정

| 칸 | 값 |
|---|---|
| Title | Slime~ColorMaker~ |
| Short description (tagline) | 색을 모으고 더하고 빼서 므엥킹과 같은 색을 만드는 3인칭 색 퍼즐 |
| Kind of project | Downloadable |
| Classification | Games |
| Release status | Released |
| Pricing | No payments 또는 Donate(원하는 만큼 내기, 최소 0) |
| Uploads | `Builds/Slime-ColorMaker_1.0.0_Windows.zip`, 플랫폼 Windows 체크 |
| Genre | Puzzle |
| Tags | puzzle, 3d, third-person, colors, slime, cute, voxel, singleplayer, korean |
| Languages | Korean |
| Inputs | Keyboard, Mouse |
| Cover image | 630×500 권장. 메뉴 배경(`Assets/Textures/MenuPanorama.png`)이나 맵 썸네일을 잘라 쓴다 |
| Screenshots | 맵 썸네일(`Assets/Textures/Thumbnails/Map01~05.png`)과 플레이 화면 몇 장 |

## 소개글 (한국어)

**Slime~ColorMaker~**

공장에 사는 작은 슬라임 **므엥**. 공장 깊은 곳의 **므엥킹**에게 똑같은 색을 만들어 보여 주는 것이 목표입니다.

므엥은 몸에 색 하나를 담고 다닙니다. 공장 곳곳의 색 원천에 닿으면 그 색이 몸에 **더해지고**, 레이저 벽을 지날 때마다 그만큼 **빠집니다**. 문과 므엥킹은 색이 **정확히 같을 때만** 받아 줍니다. 어느 색을 언제 모으고 어느 길로 갈지 정하며 공장을 지나가 보세요.

**놀이 방법**
- 색은 빨강·초록·파랑 세 값(각 0~15)의 숫자로 이루어져 있습니다. 가까이 가면 기물 위에 숫자가 보입니다.
- **색 원천**: 닿으면 그 값이 지금 색에 더해집니다. 한 번만 쓸 수 있습니다.
- **문**: 지금 색이 요구 색과 정확히 같으면 열리고, 지금 색은 비워집니다.
- **레이저 벽**: 지금 색이 벽의 색 이상이면 지나갈 수 있고, 지날 때마다 그만큼 빠집니다.
- **스윙 플랩**: 한쪽으로만 지나갈 수 있는 문입니다.
- **컨베이어 벨트**: 위에 올라타면 실려 갑니다. 거꾸로는 걸어갈 수 없습니다.
- **체크포인트**: 막히면 일시정지 메뉴에서 체크포인트로 돌아갈 수 있습니다.

**맵 5개**
1. **입고장**: 기물을 하나씩 만나는 첫 통로
2. **포장 라인**: 벨트 위 섬들 가운데 필요한 색 고르기
3. **냉각실**: 얼음과 기름 바닥에서 미끄러지며 빼고 남는 값 계산하기
4. **조색 공정**: 한번 들어가면 돌아올 수 없는 날개, 순서가 중요한 제어실
5. **배합탑**: 3층 탑과 고리를 돌며 색을 맞추는 마지막 맵

**조작**
- WASD: 이동(카메라가 보는 방향 기준)
- 마우스: 시점 돌리기 / 휠: 카메라 거리
- ESC: 일시정지 메뉴, 창 닫기
- 점프는 없습니다. 기물에는 닿기만 하면 됩니다.

설정 화면에서 음량, 마우스 감도, 해상도, 전체 화면을 바꿀 수 있습니다. 진행은 자동으로 저장되며 메인 메뉴의 '이어하기'로 이어서 할 수 있습니다.

**저장**
- 클리어 기록과 설정은 PC마다(Windows 사용자마다) 이 폴더에 저장됩니다: `%USERPROFILE%\AppData\LocalLow\nyapy\Slime~ColorMaker~`
- 게임 폴더 밖이라 새 버전을 받아 다시 풀어도 기록이 남습니다. 클라우드 저장은 없습니다.
- 다른 PC로 옮기려면 이 폴더의 `colormaze_save.json`(진행)과 `settings.json`(설정)을 같은 위치로 복사하세요.
- 처음부터 다시 하려면 `colormaze_save.json`을 지우세요.

**설치**
zip을 풀고 `Slime~ColorMaker~.exe`를 실행하세요. 처음 실행할 때 'Windows의 PC 보호' 창이 뜨면 **추가 정보 → 실행**을 누르세요(서명하지 않은 개인 제작 게임이라 뜨는 안내입니다).

**권장 사양**
Windows 10/11 64비트, DirectX 11 이상을 지원하는 그래픽 카드

**크레딧**
- 제작: [이름]
- 폰트: Galmuri(갈무리) by Lee Minseo, SIL Open Font License 1.1
- 소리: [출처]
- 하늘: [AllSkyFree 출처 표기 여부 확인]
- Unity로 만들었습니다.

## Short description (English)

**Slime~ColorMaker~**

A third-person color puzzle. You play as **Meueng**, a little slime living in a factory, and your goal is to show the **Meueng King** the exact same color.

Touch color sources to **add** their color to your body, pass through laser walls that **subtract** from it, and open doors only with a **perfect match**. Pick which colors to collect and which path to take across 5 factory maps.

- Controls: WASD to move, mouse to look, wheel to zoom, ESC to pause
- No jumping. Just bump into things to interact.
- Progress and settings are saved per PC (per Windows user) in `%USERPROFILE%\AppData\LocalLow\nyapy\Slime~ColorMaker~`. No cloud saves. Delete `colormaze_save.json` there to start over.
- The game is in Korean, but the puzzles are numbers and colors (R G B, 0–15 each).
- Windows 64-bit. If Windows SmartScreen appears, click **More info → Run anyway**.
