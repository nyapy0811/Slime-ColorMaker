using UnityEngine;

namespace SlimeColorMaker
{
    /// <summary>
    /// 스윙 플랩 수치(애셋은 Assets/Data/Fixtures). 애셋이라 Play 모드에서 고친 값도 남는다.
    /// 쓰는 곳: <see cref="SwingFlap"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Slime~ColorMaker~/스윙 플랩 설정", fileName = "SwingFlapSettings")]
    public class SwingFlapSettings : ScriptableObject
    {
        [Tooltip("다 열렸을 때 판이 위 경첩을 축으로 들리는 각도(도). 지나가는 쪽으로 들린다.")]
        [Range(10f, 120f)] public float openAngle = 80f;

        [Tooltip("닫힌 판이 다 열릴 때까지 걸리는 시간(초).")]
        [Min(0.01f)] public float openTime = 0.15f;

        [Tooltip("다 열린 판이 다 닫힐 때까지 걸리는 시간(초). 캐릭터가 판을 다 지나간 뒤 닫힌다.")]
        [Min(0.01f)] public float closeTime = 0.4f;

        [Tooltip("판 앞뒤로 캐릭터를 알아채는 거리(유닛). 캐릭터 반지름(0.25)보다 커야 판에 닿기 전에 열리고, 막히는 쪽에서는 닿을 때 덜컹인다.")]
        [Min(0.05f)] public float reach = 0.3f;

        [Tooltip("막히는 쪽에서 닿았을 때 판이 경첩을 축으로 바깥(미는 쪽)으로 덜컹이는 가장 큰 각도(도).")]
        [Range(0f, 30f)] public float rattleAngle = 6f;

        [Tooltip("덜컹이는 시간(초). 이 동안 두 번 튕기며 줄어든다.")]
        [Min(0.01f)] public float rattleTime = 0.3f;
    }
}
