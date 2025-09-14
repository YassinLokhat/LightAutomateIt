using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LightAutoMateItLibrary;

namespace LightAutomateIt_V2
{
    public class Automation : IAutamate
    {
        public void Begin()
        {
            MainForm.GetMainForm.StepsCount = 3;
        }

        public void End()
        {

        }

        public PixelColorWaitEvent Automate(int step)
        {
            switch (step)
            {
                case 0:
                    LAMI.Mouse.Move(32, 106, 0);//First ID
                    LAMI.Mouse.Click("left");
                    LAMI.Misc.Sleep();
                    LAMI.Keybord.Send("^x");
                    LAMI.Misc.Sleep();
                    LAMI.Mouse.Move(-1816, -4, 0);//Search bar
                    LAMI.Misc.Sleep();
                    LAMI.Mouse.Click("left");
                    LAMI.Misc.Sleep();
                    LAMI.Keybord.Send("^a");
                    LAMI.Misc.Sleep();
                    LAMI.Keybord.Send("^v");
                    LAMI.Misc.Sleep();
                    LAMI.Keybord.Send("{ENTER}");
                    LAMI.Misc.Sleep();
                    LAMI.Mouse.Move(-1152, -89, 0);//Edit button

                    return new PixelColorWaitEvent(227, 227, 227, -1152, -89, WaitEvent.WaitFor, 1);//On Hover Edit Button
                case 1:
                    LAMI.Mouse.Click("left");

                    return new PixelColorWaitEvent(238, 247, 241, -1155, -90, WaitEvent.WaitFor, 2);//When Publish Button shown
                case 2:
                    LAMI.Mouse.Move(-1155, -90, 0);
                    LAMI.Mouse.Click("left");

                    return new PixelColorWaitEvent(36, 141, 182, -868, 413, WaitEvent.NoWait, 0);

                default:
                    return null;
            }
        }
    }
}
