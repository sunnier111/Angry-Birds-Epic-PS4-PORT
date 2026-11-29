using System;
using System.Collections.Generic;

namespace EpicPort.Input
{
    public enum ConsoleTargetKind { Control, Level, Actor, Target }
    public struct ConsoleTarget
    {
        public int Id;
        public float X, Y;
        public ConsoleTargetKind Kind;
        public ConsoleTarget(int id, float x, float y, ConsoleTargetKind kind)
        { Id = id; X = x; Y = y; Kind = kind; }
    }

    // Selection never commits an action; only a separate confirm can do that.
    public sealed class ConsoleFocusState
    {
        public int Selected { get; private set; }
        public int Actor { get; private set; }
        private IList<ConsoleTarget> targets = new ConsoleTarget[0];
        private int lastX, lastY;
        private float repeatAt;
        private bool selectedByUser;

        public void Refresh(IList<ConsoleTarget> next, float centerX = 0, float centerY = 0)
        {
            targets = next;
            int actor = Find(Actor);
            if (Actor != 0 && (actor < 0 || targets[actor].Kind != ConsoleTargetKind.Actor)) { Actor = 0; selectedByUser = false; }
            int selected = Find(Selected);
            bool readyBird = false;
            foreach (var target in targets) if (target.Kind == ConsoleTargetKind.Actor) { readyBird = true; break; }
            if (selected >= 0 && !(Actor == 0 && !selectedByUser && targets[selected].Kind == ConsoleTargetKind.Target && readyBird)) return;
            Selected = 0;
            selectedByUser = false;
            int priority = int.MaxValue;
            double nearest = double.MaxValue;
            foreach (var target in targets)
            {
                int rank = target.Kind == ConsoleTargetKind.Actor ? 0 : target.Kind == ConsoleTargetKind.Level ? 1 : target.Kind == ConsoleTargetKind.Control ? 2 : 3;
                double distance = (target.X - centerX) * (target.X - centerX) + (target.Y - centerY) * (target.Y - centerY);
                if (rank < priority || rank == priority && (distance < nearest || distance == nearest && target.Id < Selected))
                { Selected = target.Id; priority = rank; nearest = distance; }
            }
        }

        public bool Move(int x, int y, float now)
        {
            if (x == 0 && y == 0) { lastX = lastY = 0; return false; }
            bool first = x != lastX || y != lastY;
            if (!first && now < repeatAt) return false;
            lastX = x; lastY = y;
            repeatAt = now + (first ? .35f : .18f);
            int current = Find(Selected);
            if (current < 0) return false;
            var origin = targets[current];
            double best = double.MaxValue;
            int chosen = Selected;
            foreach (var target in targets)
            {
                if (target.Id == Selected) continue;
                if (Actor != 0 && target.Kind != ConsoleTargetKind.Actor && target.Kind != ConsoleTargetKind.Target) continue;
                float dx = target.X - origin.X, dy = target.Y - origin.Y;
                double forward = dx * x + dy * y;
                if (forward <= 1) continue;
                double sideways = Math.Abs(dx * y - dy * x);
                double score = Math.Sqrt(dx * dx + dy * dy) * (1 + 3 * sideways / forward);
                if (score < best || score == best && target.Id < chosen)
                { best = score; chosen = target.Id; }
            }
            bool moved = chosen != Selected;
            Selected = chosen;
            if (moved) selectedByUser = true;
            return moved;
        }

        public static float HorizontalRevealOffset(float left, float right, float viewportLeft, float viewportRight)
        {
            if (right - left > viewportRight - viewportLeft) return (viewportLeft + viewportRight - left - right) * .5f;
            if (left < viewportLeft) return viewportLeft - left;
            if (right > viewportRight) return viewportRight - right;
            return 0;
        }

        public bool SelectActor()
        {
            int index = Find(Selected);
            if (Actor != 0 || index < 0 || targets[index].Kind != ConsoleTargetKind.Actor) return false;
            Actor = Selected;
            selectedByUser = true;
            return true;
        }

        public bool CancelActor()
        {
            if (Actor == 0) return false;
            Selected = Actor; Actor = 0;
            selectedByUser = true;
            return true;
        }

        public void Clear() { Selected = Actor = 0; lastX = lastY = 0; selectedByUser = false; }
        private int Find(int id)
        {
            if (id == 0) return -1;
            for (int i = 0; i < targets.Count; i++) if (targets[i].Id == id) return i;
            return -1;
        }
    }
}
