using State.Pattern.Singleton;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace State.Pattern.States
{
    public class FlYellowState : Singleton<FlYellowState>, IStateLight
    {
        private bool lightOn = true;
        private int t = 0;
        private const int MaxTicks = 3;

        public Image GetImage()
        {
            lightOn = !lightOn;
            t++;
            return lightOn ? Properties.Resources._2 : Properties.Resources._0;
        }

        public IStateLight GetNextState()
        {
            if (t < MaxTicks) return this;
            {
                t = 0;
                return RedState.Instance;
            }
        }
    }
}
