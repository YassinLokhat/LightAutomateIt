using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LightAutoMateItLibrary
{
    public interface IAutamate
    {
        bool Begin();
        void End();
        PixelColorWaitEvent Automate(int step);
    }
}
