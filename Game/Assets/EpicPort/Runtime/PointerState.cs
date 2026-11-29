using System;

namespace EpicPort.Input
{
    // No Unity dependency: deterministic input transitions can be tested off target.
    public sealed class PointerState
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public bool Held { get; private set; }
        public bool Down { get; private set; }
        public bool Up { get; private set; }
        public bool Cancelled { get; private set; }
        private bool initialized;
        private bool waitForNeutral;

        public void Step(float width, float height, float mouseX, float mouseY,
            bool controller, float axisX, float axisY, float deadZone, float pixelsPerSecond,
            float deltaTime, bool confirm, bool available, bool cancel)
        {
            Down = Up = Cancelled = false;
            width = Math.Max(1, width);
            height = Math.Max(1, height);
            if (!initialized)
            {
                X = controller ? width * .5f : mouseX;
                Y = controller ? height * .5f : mouseY;
                initialized = true;
            }
            if (!available || cancel)
            {
                Up = Held;
                Cancelled = Held;
                Held = false;
                waitForNeutral = true;
            }
            else
            {
                if (waitForNeutral && !confirm) waitForNeutral = false;
                bool next = confirm && !waitForNeutral;
                Down = next && !Held;
                Up = !next && Held;
                Held = next;
                if (controller)
                {
                    double length = Math.Sqrt(axisX * axisX + axisY * axisY);
                    deadZone = Math.Max(0, Math.Min(.95f, deadZone));
                    if (length > deadZone)
                    {
                        double strength = (Math.Min(1, length) - deadZone) / (1 - deadZone);
                        float distance = Math.Max(0, pixelsPerSecond) * Math.Max(0, Math.Min(.05f, deltaTime));
                        X += (float)(axisX / length * strength) * distance;
                        Y += (float)(axisY / length * strength) * distance;
                    }
                }
                else
                {
                    X = mouseX;
                    Y = mouseY;
                }
            }
            X = Math.Max(0, Math.Min(width - 1, X));
            Y = Math.Max(0, Math.Min(height - 1, Y));
        }
    }
}
