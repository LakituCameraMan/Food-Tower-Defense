using System;
using UnityEngine;

namespace FoodTowerDefense
{
    internal static class BoardArt
    {
        private const int Size = 32;

        public static Sprite Square { get; } = Create((x, y) => true);
        public static Sprite Enemy { get; } = Create((x, y) =>
            x * x + y * y <= 0.37f && (x < 0.1f || Mathf.Abs(y) > 0.1f));
        public static Sprite Pizza { get; } = Create((x, y) =>
            y > -0.44f && y < 0.46f && Mathf.Abs(x) < (y + 0.48f) * 0.52f);
        public static Sprite Burger { get; } = Create((x, y) =>
            Mathf.Abs(x) < 0.44f && Mathf.Abs(y) < 0.38f &&
            (Mathf.Abs(y) < 0.045f || Mathf.Abs(y) > 0.105f) &&
            x * x + y * y < 0.29f);
        public static Sprite Taco { get; } = Create((x, y) =>
            y > -0.16f && x * x + (y + 0.16f) * (y + 0.16f) < 0.23f);

        public static SpriteRenderer Draw(GameObject item, Sprite sprite, Color color, int order)
        {
            var renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static Sprite Create(Func<float, float, bool> opaque)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    bool filled = opaque((x + 0.5f) / Size - 0.5f, (y + 0.5f) / Size - 0.5f);
                    pixels[y * Size + x] = new Color32(255, 255, 255, filled ? (byte)255 : (byte)0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, Size, Size), Vector2.one * 0.5f, Size);
        }
    }
}
