using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Channels;
using System.Windows.Forms;

namespace CalculatorAssignment4._1._2
{
    
    public partial class UIDisplay : UserControl
    {
        public UIDisplay()
        {
            InitializeComponent();
        }

        public event EventHandler<string>? InputChanged;
        //controls for display
        public void SetInput(string text)
        {
            InputUI.Text = text;
        }
        public void SetExpression(string text)
        {
            DisplayUI.Text = text;
        }
        public void SetResult(string text)
        {
            DisplayUI.Text = text;
            InputUI.Text = text;
        }

        private void InputUI_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            //validating with bools if input is valid
            bool isDigit = char.IsDigit(c);
            bool isDecimal = c == '.';
            bool isOperator = c == '+' || c == '=' || c == '*' || c == '/' || c == 'x' || c == '÷';

            //this will handle the back space and arrows for moving ??maybe
            bool isControl = char.IsControl(c);

            if (!isDigit && !isDecimal && !isOperator && !isControl)
                e.Handled = true;
        }

        private void InputUI_TextChanged(object sender, EventArgs e)
        {
            InputChanged?.Invoke(this, InputUI.Text);
        }

    }
}
