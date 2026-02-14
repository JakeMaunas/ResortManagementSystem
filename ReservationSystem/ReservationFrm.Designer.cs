namespace ReservationSystem
{
    partial class ReservationFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationFrm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            AnimateSwitchPanel = new System.Windows.Forms.Timer(components);
            iphooneNavPanel = new Panel();
            iphoneNav = new Guna.UI2.WinForms.Guna2Panel();
            switchPanel = new Guna.UI2.WinForms.Guna2Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            Button1 = new Guna.UI2.WinForms.Guna2Button();
            Button2 = new Guna.UI2.WinForms.Guna2Button();
            iphooneNavPanel.SuspendLayout();
            switchPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // AnimateSwitchPanel
            // 
            AnimateSwitchPanel.Interval = 10;
            AnimateSwitchPanel.Tick += AnimateSwitchPanel_Tick;
            // 
            // iphooneNavPanel
            // 
            iphooneNavPanel.Anchor = AnchorStyles.Bottom;
            iphooneNavPanel.BackColor = Color.White;
            iphooneNavPanel.Controls.Add(iphoneNav);
            iphooneNavPanel.Location = new Point(331, 641);
            iphooneNavPanel.Name = "iphooneNavPanel";
            iphooneNavPanel.Size = new Size(250, 20);
            iphooneNavPanel.TabIndex = 2;
            // 
            // iphoneNav
            // 
            iphoneNav.BorderRadius = 4;
            iphoneNav.CustomizableEdges = customizableEdges1;
            iphoneNav.FillColor = Color.DimGray;
            iphoneNav.Location = new Point(0, 0);
            iphoneNav.Name = "iphoneNav";
            iphoneNav.ShadowDecoration.CustomizableEdges = customizableEdges2;
            iphoneNav.Size = new Size(250, 6);
            iphoneNav.TabIndex = 0;
            // 
            // switchPanel
            // 
            switchPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            switchPanel.BorderColor = Color.DimGray;
            switchPanel.BorderThickness = 1;
            switchPanel.Controls.Add(tableLayoutPanel1);
            switchPanel.CustomizableEdges = customizableEdges7;
            switchPanel.FillColor = Color.White;
            switchPanel.Location = new Point(30, 661);
            switchPanel.Name = "switchPanel";
            switchPanel.ShadowDecoration.CustomizableEdges = customizableEdges8;
            switchPanel.Size = new Size(1200, 70);
            switchPanel.TabIndex = 6;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(Button1, 0, 0);
            tableLayoutPanel1.Controls.Add(Button2, 1, 0);
            tableLayoutPanel1.Location = new Point(425, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(350, 65);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // Button1
            // 
            Button1.Anchor = AnchorStyles.None;
            Button1.Animated = true;
            Button1.BorderColor = Color.DimGray;
            Button1.BorderRadius = 6;
            Button1.BorderThickness = 1;
            Button1.Cursor = Cursors.Hand;
            Button1.CustomizableEdges = customizableEdges3;
            Button1.DisabledState.BorderColor = Color.DarkGray;
            Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            Button1.FillColor = Color.White;
            Button1.Font = new Font("Segoe UI", 9F);
            Button1.ForeColor = Color.Black;
            Button1.HoverState.FillColor = Color.Silver;
            Button1.Image = (Image)resources.GetObject("Button1.Image");
            Button1.ImageSize = new Size(25, 25);
            Button1.Location = new Point(3, 10);
            Button1.Name = "Button1";
            Button1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            Button1.Size = new Size(169, 45);
            Button1.TabIndex = 1;
            Button1.Text = "Switch to Reservation";
            Button1.TextOffset = new Point(2, 0);
            // 
            // Button2
            // 
            Button2.Anchor = AnchorStyles.None;
            Button2.Animated = true;
            Button2.BorderColor = Color.DimGray;
            Button2.BorderRadius = 6;
            Button2.BorderThickness = 1;
            Button2.Cursor = Cursors.Hand;
            Button2.CustomizableEdges = customizableEdges5;
            Button2.DisabledState.BorderColor = Color.DarkGray;
            Button2.DisabledState.CustomBorderColor = Color.DarkGray;
            Button2.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            Button2.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            Button2.FillColor = Color.White;
            Button2.Font = new Font("Segoe UI", 9F);
            Button2.ForeColor = Color.Black;
            Button2.HoverState.FillColor = Color.Silver;
            Button2.Image = (Image)resources.GetObject("Button2.Image");
            Button2.ImageAlign = HorizontalAlignment.Right;
            Button2.ImageSize = new Size(25, 25);
            Button2.Location = new Point(178, 10);
            Button2.Name = "Button2";
            Button2.ShadowDecoration.CustomizableEdges = customizableEdges6;
            Button2.Size = new Size(169, 45);
            Button2.TabIndex = 0;
            Button2.Text = "Switch to Transaction";
            Button2.TextAlign = HorizontalAlignment.Right;
            // 
            // ReservationFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 661);
            Controls.Add(switchPanel);
            Controls.Add(iphooneNavPanel);
            MaximumSize = new Size(1200, 700);
            Name = "ReservationFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ReservationFrm";
            iphooneNavPanel.ResumeLayout(false);
            switchPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer AnimateSwitchPanel;
        private Panel iphooneNavPanel;
        private Guna.UI2.WinForms.Guna2Panel iphoneNav;
        private Guna.UI2.WinForms.Guna2Panel switchPanel;
        private TableLayoutPanel tableLayoutPanel1;
        public Guna.UI2.WinForms.Guna2Button Button1;
        public Guna.UI2.WinForms.Guna2Button Button2;
    }
}