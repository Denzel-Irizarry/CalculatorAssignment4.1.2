namespace CalculatorAssignment4._1._2
{
    public partial class Form1 : Form
    {
        //bring the UI and the calcontrol to form1
        private UIDisplay _display;
        private StandardCalcControl _standardCalc;

        public Form1()
        {
            InitializeComponent();

            //instantiate the variables to load with form1
            _display = new UIDisplay();
            _standardCalc = new StandardCalcControl();

            //pass the instantiated variables to the method
            LoadMode(_standardCalc);
            LoadModeUI(_display);

            _standardCalc.InputChanged += (_, text) => _display.SetInput(text);
        }
        private void LoadModeUI(UserControl diplayUI)
        {
            UIDisplayPanel.Controls.Clear();
            diplayUI.Dock = DockStyle.Fill;
            UIDisplayPanel.Controls.Add(diplayUI);
        }

        private void LoadMode(UserControl control)
        {
            UserControlPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            UserControlPanel.Controls.Add(control);
        }

        public int hamburgerCount = 0;
        public bool IsHamburgerClicked = false;
        private void toolHamburgerMenu_Click(object sender, EventArgs e)
        {
            hamburgerCount++;
            if (hamburgerCount == 1)
                IsHamburgerClicked = true;
            if (hamburgerCount == 2)
            {
                IsHamburgerClicked = false;
                hamburgerCount = 0;
            }

            if (IsHamburgerClicked)
                toolHamburgerNav.Show();
            else
                toolHamburgerNav.Hide();

        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            LoadMode(new StandardCalcControl());
        }

    }
}
