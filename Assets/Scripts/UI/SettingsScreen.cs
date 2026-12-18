using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlimeColorMaker
{
    /// <summary>
    /// 설정 화면(UIScene). 메인 메뉴와 일시정지 메뉴의 '설정' 버튼이 연다(<see cref="Current"/>).
    /// 줄은 BGM·효과음(0~100, 1 단위, 저장은 0~1), 마우스 감도(0.005~0.1, 0.005 단위), 해상도(모니터가 지원하는 것, 작은 것부터), 전체 화면(체크 상자, 꺼짐/켜짐)이다.
    /// 음량·감도는 바꾸면 바로 반영하고(음량은 믹서, 감도는 카메라가 매 프레임 읽음), 해상도·전체 화면은 닫을 때 화면에 준다(끌 때마다 화면이 바뀌지 않게).
    /// 닫을 때 settings.json에 저장한다. 되돌리기는 없다. 열 때 뒤로 가기 스택에 '닫기'를 넣어 ESC로 닫힌다(일시정지에서 열었으면 일시정지로 돌아감).
    /// 일시정지 메뉴보다 위, 확인 창보다 아래에 그린다. 시간을 쓰지 않으므로 일시정지 중에도 동작한다.
    /// </summary>
    public class SettingsScreen : MonoBehaviour
    {
        const float SensitivityStep = 0.005f; // 감도 슬라이더 1칸

        [SerializeField] GameObject panel;
        [SerializeField] Slider bgmSlider;
        [SerializeField] TMP_Text bgmValue;
        [SerializeField] Slider sfxSlider;
        [SerializeField] TMP_Text sfxValue;
        [SerializeField] Slider sensitivitySlider;
        [SerializeField] TMP_Text sensitivityValue;
        [SerializeField] Slider resolutionSlider;
        [SerializeField] TMP_Text resolutionValue;
        [SerializeField] Toggle fullScreenToggle;
        [SerializeField] TMP_Text fullScreenValue;
        [SerializeField] Button closeButton;

        [Tooltip("마우스 감도 기본값을 읽을 3인칭 카메라 설정(Assets/Data/Camera/ThirdPersonCameraSettings). 설정 화면에서 정한 적이 없으면 이 값을 보인다.")]
        [SerializeField] ThirdPersonCameraSettings cameraSettings;

        /// <summary>지금 UI 씬의 설정 화면(없으면 null).</summary>
        public static SettingsScreen Current { get; private set; }

        List<Vector2Int> resolutions = new();

        void Awake()
        {
            panel.SetActive(false);
            bgmSlider.onValueChanged.AddListener(OnBgmChanged);
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
            resolutionSlider.onValueChanged.AddListener(OnResolutionChanged);
            fullScreenToggle.onValueChanged.AddListener(OnFullScreenChanged);
            closeButton.onClick.AddListener(Close);
        }

        void OnEnable() => Current = this;

        void OnDisable()
        {
            BackStack.Remove(Close);
            if (Current == this) Current = null;
        }

        public void Open()
        {
            if (panel.activeSelf) return;
            var settings = GameSettings.Current;
            bgmSlider.SetValueWithoutNotify(Mathf.Round(settings.bgmVolume * 100f));
            sfxSlider.SetValueWithoutNotify(Mathf.Round(settings.sfxVolume * 100f));
            sensitivitySlider.SetValueWithoutNotify(Mathf.Round(GameSettings.MouseSensitivity(cameraSettings.mouseSensitivity) / SensitivityStep));
            // 해상도 목록은 열 때마다 다시 읽는다(모니터가 바뀌었을 수 있음). 지금 화면 크기에 가장 가까운 것을 고른다.
            resolutions = GameSettings.Resolutions();
            if (resolutions.Count == 0) resolutions.Add(new Vector2Int(Screen.width, Screen.height));
            var screen = settings.screenWidth > 0 ? new Vector2Int(settings.screenWidth, settings.screenHeight) : new Vector2Int(Screen.width, Screen.height);
            int nearest = 0;
            for (int i = 1; i < resolutions.Count; i++)
                if ((resolutions[i] - screen).sqrMagnitude < (resolutions[nearest] - screen).sqrMagnitude) nearest = i;
            resolutionSlider.maxValue = resolutions.Count - 1;
            resolutionSlider.SetValueWithoutNotify(nearest);
            fullScreenToggle.SetIsOnWithoutNotify(settings.fullScreen);
            ShowValues();
            panel.SetActive(true);
            BackStack.Push(Close);
        }

        void Close()
        {
            BackStack.Remove(Close);
            panel.SetActive(false);
            GameSettings.Save();
            GameSettings.ApplyScreen();
        }

        void OnBgmChanged(float value)
        {
            GameSettings.Current.bgmVolume = value / 100f;
            ApplyVolumes();
        }

        void OnSfxChanged(float value)
        {
            GameSettings.Current.sfxVolume = value / 100f;
            ApplyVolumes();
        }

        void OnSensitivityChanged(float value)
        {
            GameSettings.Current.mouseSensitivity = value * SensitivityStep;
            ShowValues();
        }

        void OnResolutionChanged(float value)
        {
            var size = resolutions[Mathf.Clamp((int)value, 0, resolutions.Count - 1)];
            GameSettings.Current.screenWidth = size.x;
            GameSettings.Current.screenHeight = size.y;
            ShowValues();
        }

        void OnFullScreenChanged(bool on)
        {
            GameSettings.Current.fullScreen = on;
            ShowValues();
        }

        void ApplyVolumes()
        {
            GameAudio.Instance.ApplyVolumes();
            ShowValues();
        }

        void ShowValues()
        {
            bgmValue.text = bgmSlider.value.ToString("0");
            sfxValue.text = sfxSlider.value.ToString("0");
            sensitivityValue.text = (sensitivitySlider.value * SensitivityStep).ToString("0.000");
            var size = resolutions.Count > 0 ? resolutions[Mathf.Clamp((int)resolutionSlider.value, 0, resolutions.Count - 1)] : Vector2Int.zero;
            resolutionValue.text = $"{size.x}x{size.y}";
            fullScreenValue.text = fullScreenToggle.isOn ? "켜짐" : "꺼짐";
        }
    }
}
