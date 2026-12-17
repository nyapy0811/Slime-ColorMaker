using UnityEngine;

namespace SlimeColorMaker
{
    /// <summary>
    /// 큐브 맵의 프리팹(애셋은 Assets/Data/Map). 블록은 아직 한 종류이고, 블록과 계단의 겉모습은 임시 복셀 모델이다.
    /// 기물 프리팹은 큐브 맵 편집 도구의 팔레트가 쓴다(시작 지점은 MapRoot 안에 있어 팔레트에 없음).
    /// </summary>
    [CreateAssetMenu(menuName = "Slime~ColorMaker~/큐브 맵 설정", fileName = "CubeGridConfig")]
    public class CubeGridConfig : ScriptableObject
    {
        [Tooltip("블록(1×1×1, 피벗은 가운데, 콜라이더 포함, static)")]
        public GameObject blockPrefab;

        [Tooltip("계단(한 칸 안에서 한 칸 높이를 오름, 피벗은 칸 가운데, +z로 오름, 밟는 면은 45° 경사 콜라이더, static)")]
        public GameObject stairPrefab;

        [Tooltip("맵 기본 프리팹(MapRoot, 시작 지점 포함). 메뉴 Slime~ColorMaker~/새 맵 만들기가 새 씬에 넣는다.")]
        public GameObject mapRootPrefab;

        [Header("팔레트 기물 (피벗은 바닥 가운데)")]
        public GameObject checkpointPrefab;
        public GameObject colorSourcePrefab;
        public GameObject goalPrefab;

        [Tooltip("게이트(문 역할, 한 칸 큐브, 열리는 면은 GateFaces로 고름)")]
        public GameObject gatePrefab;

        [Tooltip("방벽(레이저 벽 역할, 칸의 한 면을 덮는 반투명 판, 면은 CellFaceMount로 고름)")]
        public GameObject barrierPrefab;

        [Tooltip("스윙 플랩(문 계열·일방통행, SwingFlap). 칸 남쪽 면 기준 모델, 루트 = 칸 바닥 가운데. 놓을 때 카메라 쪽 옆면으로 돌리고, 칸 바깥 → 안으로만 지나간다.")]
        public GameObject swingFlapPrefab;

        [Tooltip("컨베이어 벨트(이동 계열, 블록 자리에 깔림, 모델 기준 −z로 흐름). 한 프리팹이 직진·우회전·좌회전 무늬를 모두 갖고, 놓을 때 모양을 정한다.")]
        public GameObject conveyorBeltPrefab;

        [Header("장식 기둥 (피벗은 칸 가운데, 콜라이더는 모델 형태, static)")]
        [Tooltip("기둥(PillarView, H빔 한 칸). 한 프리팹이 놓인 모양 넷(세움·눕힘 × 남북·동서)과 옆면 커넥터를 모두 갖고, 빌더가 칸마다 값을 정한다.")]
        public GameObject pillarPrefab;

        [Header("천장 조명 (피벗은 칸 가운데, 충돌 없음, static)")]
        [Tooltip("천장 조명(칸 맨 위 1픽셀의 막대, 모델은 남북으로 긺). 빌더가 방향대로 돌리고 VoxPaint 칠하는 색을 빛 색으로 맞춘다.")]
        public GameObject lightPrefab;

        [Header("공장 장식 (한 칸 한 종류, 놓는 곳은 프리팹의 설치 규칙, static)")]
        [Tooltip("상자(반 칸 8³, 루트 = 상자 바닥 가운데, 충돌은 모델 모양). 한 칸에 반 칸 2 × 2 × 2개까지.")]
        public GameObject cratePrefab;

        [Tooltip("철망 난간(RailingView, 칸 남쪽 면 기준 모델, 루트 = 칸 가운데, 충돌은 판 한 장).")]
        public GameObject railingPrefab;

        [Tooltip("계기판(칸 남쪽 면 기준 모델, 뒤가 남쪽, 루트 = 칸 가운데, 충돌은 모델 모양).")]
        public GameObject panelPrefab;

        [Header("블록 윗면 코팅")]
        [Tooltip("미끄러운 코팅 설정(기름·얼음의 관성 시간과 재질). 빌더가 '만든 부분/코팅'의 겉모습에 넘긴다.")]
        public SlipperyCoatingSettings coatingSettings;
    }
}
