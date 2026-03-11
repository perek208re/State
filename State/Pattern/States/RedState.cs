using State.Pattern.Singleton;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State.Pattern.States
{
    public class RedState : Singleton<RedState>, IStateLight
    {
        public Image GetImage()
        {
            return Properties.Resources._3;
        }
        public IStateLight GetNextState()
        {
            return YellowState.Instance;
        }
    }
}
