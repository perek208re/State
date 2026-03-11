using State.Pattern.States;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace State.Pattern
{
    public class TrafficLight
    {
        private IStateLight state;
        private bool active;
        public TrafficLight()
        {
            state = OffState.Instance;
            active = false;
        }
        public void ChangeState()
        {
            if (active)
            {
                state = state.GetNextState();
            }
        }

        public void Enable()
        {
            active = true;
            state = RedState.Instance;
        }

        public void Disable()
        {
            active = false;
            state = OffState.Instance;
        }

        public Image GetCurrentImage()
        {
            return state.GetImage();
        }
        public bool IsActive => active;
    }
}
