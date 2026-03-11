using State.Pattern.Singleton;
using State.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.Pattern.States
{
    public class YellowState : Singleton<YellowState>, IStateLight
    {
        public Image GetImage()
        {
            return Properties.Resources._2;
        }

        public IStateLight GetNextState()
        {
            return GreenState.Instance;
        }
    }
}
