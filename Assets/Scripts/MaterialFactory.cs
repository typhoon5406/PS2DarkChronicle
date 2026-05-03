using System.Collections.Generic;
using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// PS2風シェーダーを使ったマテリアルをキャッシュして返すユーティリティ。
    /// シェーダーが見つからない場合はビルトインのフォールバックを使う。
    /// </summary>
    public static class MaterialFactory
    {
        private static readonly Dictionary<int, Material> _cache = new();

        private static Shader FindToon()
        {
            var s = Shader.Find("PS2DC/PS2Toon");
            if (s != null) return s;
            s = Shader.Find("Universal Render Pipeline/Lit");
            if (s != null) return s;
            return Shader.Find("Standard");
        }

        public static Material GetPS2Toon(Color color, float jitter = 0.30f)
        {
            int key = HashColor(color, jitter);
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var sh = FindToon();
            var mat = new Material(sh);
            mat.name = $"PS2_{ColorUtility.ToHtmlStringRGB(color)}";

            if (sh.name == "PS2DC/PS2Toon")
            {
                mat.SetColor("_BaseColor", color);
                mat.SetFloat("_VertexJitter", jitter);
            }
            else
            {
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
                if (mat.HasProperty("_Color"))     mat.SetColor("_Color", color);
            }

            _cache[key] = mat;
            return mat;
        }

        private static int HashColor(Color c, float j)
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + ((int)(c.r * 255)) ;
                h = h * 31 + ((int)(c.g * 255)) ;
                h = h * 31 + ((int)(c.b * 255)) ;
                h = h * 31 + ((int)(j * 100));
                return h;
            }
        }
    }
}
