using State.Pattern;
using State.Pattern.States;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace State
{
    public partial class Form1 : Form
    {
        TrafficLight trafficLight;
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            trafficLight = new TrafficLight();
            pictureBox1.Image = trafficLight.GetCurrentImage();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            trafficLight.ChangeState();
            pictureBox1.Image = trafficLight.GetCurrentImage();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                trafficLight.Enable();
                timer1.Start();
                pictureBox1.Image = trafficLight.GetCurrentImage();
                checkBox1.Text = "Enabled";
            }
            else
            {
                trafficLight.Disable();
                timer1.Stop();
                pictureBox1.Image = trafficLight.GetCurrentImage();
                checkBox1.Text = "Disabled";
            }
        }
    }
}
