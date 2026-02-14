using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservationSystem
{
    public partial class ReservationFrm : Form
    {
        public static ReservationFrm instance;
        public ReservationFrm()
        {
            InitializeComponent();
            instance = this;    
        }
        private void setUiNavButton()
        {
            CenterComponent.CenterControl(tableLayoutPanel1, switchPanel);
            foreach (Control c in switchPanel.Controls)
            {
                ChildControlEvent.ApplyHover(c.Parent, AnimationSwitchPanel_MouseEnter, AnimationSwitchPanel_MouseLeave);
                foreach (Control a in c.Controls)
                {
                    ChildControlEvent.ApplyHover(a.Parent, AnimationSwitchPanel_MouseEnter, AnimationSwitchPanel_MouseLeave);

                }
            }
        }
        bool isHovering = false;
        int animationSpeed = 5;
        int moveDistance = 60;
        int currentOffset = 0;
        private void AnimationSwitchPanel_MouseEnter(object sender, EventArgs e)
        {
            isHovering = true;
        }
        private void AnimationSwitchPanel_MouseLeave(object sender, EventArgs e)
        {
            Point cursor = PointToClient(Cursor.Position);
            if (iphooneNavPanel.Bounds.Contains(cursor) || switchPanel.Bounds.Contains(cursor))
                return;
            isHovering = false;
        }
        private void AnimateSwitchPanel_Tick(object sender, EventArgs e)
        {
            if (isHovering && currentOffset < moveDistance)
            {
                switchPanel.Top -= animationSpeed;
                iphooneNavPanel.Top -= animationSpeed;
                currentOffset += animationSpeed;

                if (currentOffset > moveDistance)
                    currentOffset = moveDistance;
            }
            else if (!isHovering && currentOffset > 0)
            {
                switchPanel.Top += animationSpeed;
                iphooneNavPanel.Top += animationSpeed;
                currentOffset -= animationSpeed;

                if (currentOffset < 0)
                    currentOffset = 0;
            }
        }
        private void switchPanel_Resize(object sender, EventArgs e)
        {
            CenterComponent.CenterControl(tableLayoutPanel1, switchPanel);
        }
    }
}
