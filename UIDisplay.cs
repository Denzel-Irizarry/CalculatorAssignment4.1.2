using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CalculatorAssignment4._1._2
{
    public partial class UIDisplay : UserControl
    {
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

        public UIDisplay()
        {
            InitializeComponent();
        }


    }
}
