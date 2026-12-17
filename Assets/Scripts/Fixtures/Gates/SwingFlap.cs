using UnityEngine;

namespace SlimeColorMaker
{
    /// <summary>
    /// 스윙 플랩(문 계열, 일방통행 성질, 색 조건 없음). 칸의 한 옆면에 붙은 틀과 위 경첩에 달린 판이다.
    /// 모델은 칸 남쪽 면 기준이고 루트(칸 바닥 가운데)를 그 면으로 돌린다(큐브 맵 편집이 정함). 지나갈 수 있는 쪽은 칸 바깥 → 칸 안(모델 −z → +z)이다.
    /// 판 앞뒤의 트리거로 캐릭터를 알아챈다: 지나갈 수 있는 쪽(바깥)에서 들어오면 막는 상자를 끄고 판을 칸 안쪽으로 들어 올리며,
    /// 캐릭터가 트리거를 나가면 다시 막고 닫는다. 막히는 쪽(안)에서 들어오면 판이 경첩을 축으로 미는 쪽(바깥)으로 두 번 덜컹인다.
    /// 저장할 상태는 없다(체크포인트로 돌아가면 닫힌 채로).
    /// </summary>
    public class SwingFlap : FixtureBase, ISnapshotable
    {
        [Tooltip("수치(각도·빠르기·알아채는 거리)")]
        [SerializeField] SwingFlapSettings settings;

        [Tooltip("판의 경첩(모델 부품 Door, 원점이 위 모서리 경첩). 모델 기준 X축으로 돈다.")]
        [SerializeField] Transform door;

        [Tooltip("닫혀 있을 때 길을 막는 판 자리 상자")]
        [SerializeField] BoxCollider blocker;

        BoxCollider trigger;
        bool passing;
        float angle;
        float rattleTimer = -1f; // 덜컹이 시작된 뒤 흐른 시간, 음수면 덜컹이지 않음

        void Awake()
        {
            // 판 자리 상자를 앞뒤(모델 z)로 알아채는 거리만큼 넓힌 트리거.
            trigger = gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = blocker.center;
            trigger.size = blocker.size + new Vector3(0f, 0f, 2f * settings.reach);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PlayerColor _)) return;
            if (FromOutside(other.transform.position))
            {
                passing = true;
                blocker.enabled = false;
            }
            else if (!passing) rattleTimer = 0f;
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.TryGetComponent(out PlayerColor _)) return;
            passing = false;
            blocker.enabled = true;
        }

        void Update()
        {
            float target = passing ? settings.openAngle : 0f;
            float speed = settings.openAngle / (passing ? settings.openTime : settings.closeTime);
            angle = Mathf.MoveTowards(angle, target, speed * Time.deltaTime);
            door.localRotation = Quaternion.Euler(-(angle - Rattle()), 0f, 0f); // 아래 모서리가 +z(칸 안)로 들림, 덜컹은 −z(바깥)로
        }

        // 지금 덜컹이는 각도(도). 바깥으로 두 번 튕기며 줄어든다.
        float Rattle()
        {
            if (rattleTimer < 0f) return 0f;
            float progress = rattleTimer / settings.rattleTime;
            rattleTimer += Time.deltaTime;
            if (progress >= 1f)
            {
                rattleTimer = -1f;
                return 0f;
            }
            return settings.rattleAngle * Mathf.Abs(Mathf.Sin(progress * 2f * Mathf.PI)) * (1f - progress);
        }

        // 점이 판의 바깥(모델 −z, 지나갈 수 있는 쪽)에 있는가.
        bool FromOutside(Vector3 position) => transform.InverseTransformPoint(position).z < blocker.center.z;

        public string CaptureState() => null;

        public void RestoreState(string state)
        {
            passing = false;
            blocker.enabled = true;
            angle = 0f;
            rattleTimer = -1f;
            door.localRotation = Quaternion.identity;
        }
    }
}
