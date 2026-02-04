namespace CalculatorAssignment4._1._2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolStripNav = new ToolStrip();
            toolHamburgerMenu = new ToolStripButton();
            toolHistory = new ToolStripButton();
            toolDynamicLabelHeader = new ToolStripLabel();
            toolHamburgerNav = new ToolStrip();
            lblCalculatorNav = new ToolStripLabel();
            btnCalculator = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblConverter = new ToolStripLabel();
            btnLength = new ToolStripButton();
            toolStripButton1 = new ToolStripButton();
            UserControlPanel = new Panel();
            UIDisplayPanel = new Panel();
            toolStripNav.SuspendLayout();
            toolHamburgerNav.SuspendLayout();
            SuspendLayout();
            // 
            // toolStripNav
            // 
            toolStripNav.Items.AddRange(new ToolStripItem[] { toolHamburgerMenu, toolHistory, toolDynamicLabelHeader });
            toolStripNav.Location = new Point(0, 0);
            toolStripNav.Name = "toolStripNav";
            toolStripNav.Size = new Size(800, 25);
            toolStripNav.TabIndex = 0;
            toolStripNav.Text = "toolStrip1";
            // 
            // toolHamburgerMenu
            // 
            toolHamburgerMenu.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolHamburgerMenu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolHamburgerMenu.Image = (Image)resources.GetObject("toolHamburgerMenu.Image");
            toolHamburgerMenu.ImageTransparentColor = Color.Magenta;
            toolHamburgerMenu.Name = "toolHamburgerMenu";
            toolHamburgerMenu.Size = new Size(23, 22);
            toolHamburgerMenu.Text = "Menu";
            toolHamburgerMenu.Click += toolHamburgerMenu_Click;
            // 
            // toolHistory
            // 
            toolHistory.Alignment = ToolStripItemAlignment.Right;
            toolHistory.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolHistory.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolHistory.Image = (Image)resources.GetObject("toolHistory.Image");
            toolHistory.ImageTransparentColor = Color.Magenta;
            toolHistory.Name = "toolHistory";
            toolHistory.Size = new Size(23, 22);
            toolHistory.Text = "History";
            // 
            // toolDynamicLabelHeader
            // 
            toolDynamicLabelHeader.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolDynamicLabelHeader.Name = "toolDynamicLabelHeader";
            toolDynamicLabelHeader.Size = new Size(0, 22);
            // 
            // toolHamburgerNav
            // 
            toolHamburgerNav.Dock = DockStyle.Left;
            toolHamburgerNav.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolHamburgerNav.Items.AddRange(new ToolStripItem[] { lblCalculatorNav, btnCalculator, toolStripSeparator1, lblConverter, btnLength, toolStripButton1 });
            toolHamburgerNav.Location = new Point(0, 25);
            toolHamburgerNav.MinimumSize = new Size(200, 0);
            toolHamburgerNav.Name = "toolHamburgerNav";
            toolHamburgerNav.Size = new Size(200, 436);
            toolHamburgerNav.TabIndex = 2;
            toolHamburgerNav.Text = "Navigation Menu";
            toolHamburgerNav.Visible = false;
            // 
            // lblCalculatorNav
            // 
            lblCalculatorNav.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCalculatorNav.Name = "lblCalculatorNav";
            lblCalculatorNav.Size = new Size(136, 21);
            lblCalculatorNav.Text = "Calculator";
            lblCalculatorNav.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculator
            // 
            btnCalculator.Image = (Image)resources.GetObject("btnCalculator.Image");
            btnCalculator.ImageTransparentColor = Color.Magenta;
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(136, 29);
            btnCalculator.Text = "Standard";
            btnCalculator.Click += btnCalculator_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(136, 6);
            // 
            // lblConverter
            // 
            lblConverter.Name = "lblConverter";
            lblConverter.Size = new Size(136, 25);
            lblConverter.Text = "Converter";
            // 
            // btnLength
            // 
            btnLength.Image = (Image)resources.GetObject("btnLength.Image");
            btnLength.ImageAlign = ContentAlignment.MiddleLeft;
            btnLength.ImageTransparentColor = Color.Magenta;
            btnLength.Name = "btnLength";
            btnLength.Size = new Size(136, 29);
            btnLength.Text = "Length";
            // 
            // toolStripButton1
            // 
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(136, 29);
            toolStripButton1.Text = "Temperature";
            toolStripButton1.ToolTipText = "toolTemp";
            // 
            // UserControlPanel
            // 
            UserControlPanel.BorderStyle = BorderStyle.Fixed3D;
            UserControlPanel.Location = new Point(216, 118);
            UserControlPanel.Name = "UserControlPanel";
            UserControlPanel.Size = new Size(555, 325);
            UserControlPanel.TabIndex = 3;
            // 
            // UIDisplayPanel
            // 
            UIDisplayPanel.Location = new Point(216, 38);
            UIDisplayPanel.Name = "UIDisplayPanel";
            UIDisplayPanel.Size = new Size(555, 74);
            UIDisplayPanel.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 461);
            Controls.Add(UIDisplayPanel);
            Controls.Add(UserControlPanel);
            Controls.Add(toolHamburgerNav);
            Controls.Add(toolStripNav);
            MinimumSize = new Size(500, 500);
            Name = "Form1";
            Text = "Calculator";
            toolStripNav.ResumeLayout(false);
            toolStripNav.PerformLayout();
            toolHamburgerNav.ResumeLayout(false);
            toolHamburgerNav.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStripNav;
        private ToolStripButton toolHamburgerMenu;
        private ToolStripButton toolHistory;
        private ToolStripLabel toolDynamicLabelHeader;
        private ToolStrip toolHamburgerNav;
        private ToolStripLabel lblCalculatorNav;
        private ToolStripButton btnCalculator;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblConverter;
        private ToolStripButton btnLength;
        private ToolStripButton toolStripButton1;
        private Panel UserControlPanel;
        private Panel UIDisplayPanel;
    }
}
