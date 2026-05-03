using UnityEngine;
using UnityEngine.UI;

namespace PS2DC
{
    /// <summary>
    /// PS2解像度（標準で512×448 ≒ NTSC相当）の RenderTexture に一旦描画してから、
    /// FilterMode.Pointで画面いっぱいにアップスケールする。
    /// これだけでも輪郭のジャギ感とピクセル感が一気にPS2世代に寄る。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PS2RetroEffect : MonoBehaviour
    {
        public int retroWidth  = 640;
        public int retroHeight = 448;

        private Camera _cam;
        private RenderTexture _rt;
        private Canvas _canvas;
        private RawImage _raw;

        private void Start()
        {
            _cam = GetComponent<Camera>();
            CreateRT();
            CreateCanvas();
        }

        private void CreateRT()
        {
            _rt = new RenderTexture(retroWidth, retroHeight, 24, RenderTextureFormat.Default)
            {
                name = "PS2_RT",
                filterMode = FilterMode.Point,
                antiAliasing = 1,
                useMipMap = false,
                autoGenerateMips = false,
                wrapMode = TextureWrapMode.Clamp
            };
            _rt.Create();
            _cam.targetTexture = _rt;
        }

        private void CreateCanvas()
        {
            var go = new GameObject("__PS2DC_Display");
            DontDestroyOnLoad(go);

            _canvas = go.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 32760;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

            var img = new GameObject("RetroImage");
            img.transform.SetParent(go.transform, false);
            _raw = img.AddComponent<RawImage>();
            _raw.texture = _rt;
            _raw.raycastTarget = false;

            var rt = _raw.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (_cam != null) _cam.targetTexture = null;
            if (_rt != null) { _rt.Release(); Object.Destroy(_rt); }
            if (_canvas != null) Object.Destroy(_canvas.gameObject);
        }
    }
}
