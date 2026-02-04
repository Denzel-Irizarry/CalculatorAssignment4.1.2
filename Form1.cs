namespace CalculatorAssignment4._1._2
{
    public partial class Form1 : Form
    {
        //instantiate vars for different panels/displays
        private UIDisplay display;
        private StandardCalcControl standardCalc;
        private Length lengthControl;
        private Temperature tempControls;


        public Form1()
        {
            InitializeComponent();

            //instantiate the variables to load with form1
            display = new UIDisplay();
            standardCalc = new StandardCalcControl();

            //pass the instantiated variables to the method
            LoadMode(standardCalc);
            LoadModeUI(display);
            
            //these are for listening to changes 
            standardCalc.InputChanged += (_, text) => display.SetInput(text);
            standardCalc.ExpressionChanged += (_, text) => display.SetExpression(text);
            display.InputChanged += (_, text) => standardCalc.SetTypedInput(text);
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
            LoadMode(standardCalc);
        }

    }
}
