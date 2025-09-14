using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LightAutoMateItLibrary
{
    public enum WaitEvent { NoWait, WaitWhile, WaitFor }

    public enum AutomationStatus { Stoped, Started, Ready }

    public class PixelColor
    {
        public int X;
        public int Y;
        public int R;
        public int G;
        public int B;

        public PixelColor(int r, int g, int b, int x, int y) : this(Color.FromArgb(r, g, b).ToArgb(), x, y) { }

        public PixelColor(int r, int g, int b, Point p) : this(r, g, b, p.X, p.Y) { }

        public PixelColor(int rgb, Point p) : this(rgb, p.X, p.Y) { }

        public PixelColor(int rgb, int x, int y)
        {
            Color c = Color.FromArgb(rgb);

            X = x;
            Y = y;
            R = c.R;
            G = c.G;
            B = c.B;
        }
    }

    public class PixelColorWaitEvent
    {
        public WaitEvent Event;
        public PixelColor PixelColor;
        public int NextStep;

        public PixelColorWaitEvent(PixelColor pixelColor, WaitEvent pEvent, int nextStep)
        {
            PixelColor = pixelColor;
            Event = pEvent;
            NextStep = nextStep;
        }

        public PixelColorWaitEvent(int rgb, int x, int y, WaitEvent pEvent, int nextStep) : this(new PixelColor(rgb, x, y), pEvent, nextStep) { }

        public PixelColorWaitEvent(int r, int g, int b, int x, int y, WaitEvent pEvent, int nextStep) : this(Color.FromArgb(r, g, b).ToArgb(), x, y, pEvent, nextStep) { }

        public PixelColorWaitEvent(int nextStep) : this(0, 0, 0, 0, 0, WaitEvent.NoWait, nextStep) { }

        public PixelColorWaitEvent(int rgb, Point point, WaitEvent pEvent, int nextStep) : this(rgb, point.X, point.Y, pEvent, nextStep) { }

        public PixelColorWaitEvent(int r, int g, int b, Point point, WaitEvent pEvent, int nextStep) : this(Color.FromArgb(r, g, b).ToArgb(), point.X, point.Y, pEvent, nextStep) { }

    }
}
