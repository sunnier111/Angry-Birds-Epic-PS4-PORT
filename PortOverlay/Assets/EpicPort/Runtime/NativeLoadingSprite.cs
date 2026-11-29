using System.Collections.Generic;
using UnityEngine;

namespace EpicPort.Input
{
    // Reuse NGUI's own generated quads: rounded caps, nine-slice borders and atlas UVs.
    public sealed class NativeLoadingSprite
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Vector2> UVs = new List<Vector2>();
        public readonly Texture Texture;
        public readonly Color Color;
        private readonly float left, bottom, width, height;

        public NativeLoadingSprite(UISprite sprite)
        {
            Texture = sprite.mainTexture; Color = sprite.color;
            var corners = sprite.localCorners;
            left = corners[0].x; bottom = corners[0].y;
            width = corners[2].x - left; height = corners[2].y - bottom;
            float oldFill = sprite.fillAmount;
            sprite.fillAmount = 1;
            sprite.OnFill(Vertices, UVs, new List<Color>());
            sprite.fillAmount = oldFill;
        }

        public Rect QuadRect(int index, Rect destination)
        {
            var a = Vertices[index]; var b = Vertices[index + 2];
            return new Rect(destination.x + (a.x - left) / width * destination.width,
                destination.y + (bottom + height - b.y) / height * destination.height,
                (b.x - a.x) / width * destination.width, (b.y - a.y) / height * destination.height);
        }

        public Rect QuadUV(int index)
        {
            var a = UVs[index]; var b = UVs[index + 2];
            return new Rect(a.x, a.y, b.x - a.x, b.y - a.y);
        }

        public void Draw(Rect destination)
        {
            var previous = GUI.color; GUI.color = Color;
            for (int i = 0; i + 3 < Vertices.Count; i += 4)
            {
                var rect = QuadRect(i, destination);
                if (rect.width > 0 && rect.height > 0) GUI.DrawTextureWithTexCoords(rect, Texture, QuadUV(i));
            }
            GUI.color = previous;
        }
    }
}
