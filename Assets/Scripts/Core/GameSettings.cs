using System.Collections.Generic;
using System.Linq;
using Framework.Core;
using UnityEngine;

namespace SlimeColorMaker
{
    /// <summary>
    /// 설정값(음량, 마우스 감도, 해상도·전체 화면)을 settings.json 하나로 관리한다. SaveManager의 범용 JSON API 위에서 동작한다.
    /// 값들이 한 파일에 같이 저장되므로 하나만 바뀌어도 늘 전체를 다시 저장한다.
    /// </summary>
    public static class GameSettings
    {
        const string FileName = "settings.json";

        static SettingsData current;

        public static SettingsData Current
        {
            get
            {
                if (current == null) current = SaveManager.Instance.LoadJson<SettingsData>(FileName);
                return current;
            }
        }

        /// <summary>마우스 감도: 설정 화면에서 정한 값, 정하지 않았으면 <paramref name="fallback"/>(카메라 설정 애셋의 기본값).</summary>
        public static float MouseSensitivity(float fallback) => Current.mouseSensitivity > 0f ? Current.mouseSensitivity : fallback;

        public static void Save() => SaveManager.Instance.SaveJson(FileName, Current);

        /// <summary>고를 수 있는 해상도: 모니터가 지원하는 가로 × 세로(주사율은 빼고 겹친 것 하나), 작은 것부터.</summary>
        public static List<Vector2Int> Resolutions() => Screen.resolutions
            .Select(r => new Vector2Int(r.width, r.height)).Distinct()
            .OrderBy(r => r.x).ThenBy(r => r.y).ToList();

        /// <summary>
        /// 설정의 해상도·전체 화면을 화면에 준다(게임을 켤 때와 설정 화면을 닫을 때). 해상도를 정하지 않았으면 모니터 해상도다.
        /// 전체 화면은 테두리 없는 전체 화면 창(FullScreenWindow)이다. 에디터에서는 화면이 바뀌지 않는다.
        /// </summary>
        public static void ApplyScreen()
        {
            var settings = Current;
            var native = Screen.currentResolution;
            int width = settings.screenWidth > 0 ? settings.screenWidth : native.width;
            int height = settings.screenHeight > 0 ? settings.screenHeight : native.height;
            var mode = settings.fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (Screen.width == width && Screen.height == height && Screen.fullScreenMode == mode) return;
            Screen.SetResolution(width, height, mode);
        }
    }
}
