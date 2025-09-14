using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

namespace LightAutoMateItLibrary
{
    public static class LAMI
    {
        public static void FunctionArgs(string function, string args = "")
        {
            string arg = "/AutoIt3ExecuteLine \"";
            arg += String.Format("{0}({1})", function, args) + "\"";
            LightAutoMateItLibrary.MainForm.GetMainForm.AddLog(String.Format("{0}({1})", function, args), false);
            if (!File.Exists("AI3.exe"))
            {
                MessageBox.Show("AI3.exe is missing !\nLight AutoMateIt will be closed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }

            try
            {
                Process.Start("AI3.exe", arg).WaitForExit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\nLight AutoMateIt will be closed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }

        public static class Mouse
        {
            public static void Move(int x, int y, int speed = 0)
            {
                FunctionArgs("MouseMove", String.Format("{0}, {1}, {2}", x, y, speed));
            }
            public static void Move(Point p, int speed = 0)
            {
                Mouse.Move(p.X, p.Y, speed);
            }

            public static void Click(string button = "left", int click = 1)
            {
                FunctionArgs("MouseClick", String.Format("'{0}', MouseGetPos(0), MouseGetPos(1), {1}", button, click));
            }

            public static void ButtonUp(string button)
            {
                FunctionArgs("MouseUp", String.Format("'{0}'", button));
            }

            public static void ButtonDown(string button)
            {
                FunctionArgs("MouseDown", String.Format("'{0}'", button));
            }

            public static void Wheel(string direction, int clicks = 1)
            {
                FunctionArgs("MouseWheel", String.Format("'{0}', {1}", direction, clicks));
            }
        }

        public static class Keybord
        {
            public static void Send(string text)
            {
                if (text.Contains("\"") || text.Contains("'"))
                    SendRaw(text);
                else
                    FunctionArgs("Send", String.Format("'{0}'", text));
            }

            public static void SendRaw(string text)
            {
                if (text.Contains("\"") || text.Contains("'"))
                {
                    IDataObject clip = Clipboard.GetDataObject();
                    Clipboard.SetText(text);
                    FunctionArgs("Send", "'^v'");
                    Clipboard.SetDataObject(clip);
                }
                else
                    FunctionArgs("Send", String.Format("'{0}', 1", text));
            }
        }

        public static class Misc
        {
            public static void Sleep(int delay)
            {
                FunctionArgs("Sleep", String.Format("{0}", delay));
            }
            public static void Sleep()
            {
                FunctionArgs("Sleep", String.Format("{0}", MainForm.GetMainForm.ActionDelay));
            }

            public static bool PixelColorIs(int rgb, Point p)
            {
                return PixelColorIs(rgb, p.X, p.Y);
            }
            public static bool PixelColorIs(int rgb, int x, int y)
            {
                Color color = GetScreenPixelColor(new Point(x, y));
                return color.ToArgb() == rgb;
            }
            public static bool PixelColorIs(int R, int G, int B, Point p)
            {
                return PixelColorIs(Color.FromArgb(R, G, B).ToArgb(), p);
            }
            public static bool PixelColorIs(int R, int G, int B, int x, int y)
            {
                return PixelColorIs(Color.FromArgb(R, G, B).ToArgb(), x, y);
            }
            public static bool PixelColorIs(PixelColor pixelColor)
            {
                return PixelColorIs(pixelColor.R, pixelColor.G, pixelColor.B, pixelColor.X, pixelColor.Y);
            }
        }

        public static Color GetScreenPixelColor(int x, int y)
        {
            return GetScreenPixelColor(new Point(x, y));
        }
        public static Color GetScreenPixelColor(Point point)
        {
            try
            {
                Screen screen = Screen.FromPoint(point);

                Bitmap bmpScreenCapture = new Bitmap(screen.Bounds.Width, screen.Bounds.Height);
                using (Graphics g = Graphics.FromImage(bmpScreenCapture))
                {
                    g.CopyFromScreen(screen.Bounds.X,
                                        screen.Bounds.Y,
                                        0, 0,
                                        bmpScreenCapture.Size,
                                        CopyPixelOperation.SourceCopy);
                }

                point.X -= screen.Bounds.X;
                point.Y -= screen.Bounds.Y;

                Color toReturn = bmpScreenCapture.GetPixel(point.X, point.Y);
                bmpScreenCapture.Dispose();
                return toReturn;

            }
            catch (Exception)
            {
                return Color.Empty;
            }
        }
    }
}
