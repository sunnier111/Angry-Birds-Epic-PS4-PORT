using System;

namespace EpicPort.Input
{
    public struct ConsoleOutlineRegion
    {
        public float Left, Bottom, Width, Height;
        public int TextureWidth, TextureHeight;
        public static bool TryCreate(float minX, float minY, float maxX, float maxY, int screenWidth, int screenHeight, out ConsoleOutlineRegion region)
        {
            region = new ConsoleOutlineRegion();
            if (maxX <= minX || maxY <= minY || maxX < 0 || maxY < 0 || minX > screenWidth || minY > screenHeight) return false;
            float left = Math.Max(0, minX - 8), bottom = Math.Max(0, minY - 8);
            float right = Math.Min(screenWidth, maxX + 8), top = Math.Min(screenHeight, maxY + 8);
            region.Left = left; region.Bottom = bottom; region.Width = right - left; region.Height = top - bottom;
            if (region.Width <= 0 || region.Height <= 0) return false;
            region.TextureWidth = Math.Min(512, Math.Max(64, (int)Math.Ceiling(region.Width / 128) * 64));
            region.TextureHeight = Math.Min(512, Math.Max(64, (int)Math.Ceiling(region.Height / 128) * 64));
            return true;
        }
    }
}
