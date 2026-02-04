using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;



namespace CalculatorAssignment4._1._2
{

    public partial class StandardCalcControl : CalculatorControls
    {
        //allows to use prebuild operations from MathClass 
        MathClass mathCalc = new MathClass();

        //stack to keep user input
        Stack<double> standardMath = new Stack<double>();
        Stack<string> Operands = new Stack<string>();

        //String builder for UI Display
        private StringBuilder currentInput = new StringBuilder("0");
        private StringBuilder currentExpression = new StringBuilder("");

        public StandardCalcControl()
        {
            InitializeComponent();

            //loads the joint button control
            DigitButton();
        }


        //connect all buttons together if a btn is click it is sent to digitbtn
        private void DigitButton()
        {
            btnZero.Click += DigitBtn_Click;
            btn1.Click += DigitBtn_Click;
            btn2.Click += DigitBtn_Click;
            btnThree.Click += DigitBtn_Click;
            btnFour.Click += DigitBtn_Click;
            btnFive.Click += DigitBtn_Click;
            btnSix.Click += DigitBtn_Click;
            btnSeven.Click += DigitBtn_Click;
            btnEight.Click += DigitBtn_Click;
            btnNine.Click += DigitBtn_Click;
        }

        //shared click and casting from btn to txt...maybe better way?
        private void DigitBtn_Click(object sender, EventArgs e)
        {
            //verify that it is one of the btns we decided
            if (sender is not Button btn)
                return;

            AppendDigits(btn.Text);
        }

        //method to keep integers together as one string from mouse click
        private void AppendDigits(string digits)
        {
            if (currentInput.Length == 1 && currentInput[0] == '0')
                currentInput.Clear();

            currentInput.Append(digits);
            //send to form1
            RaiseInputChanged(currentInput.ToString());
        }

        private void CtnClear_Click(object sender, EventArgs e)
        {
            //changes any previous values to zero 
            currentInput.Clear();
            currentInput.Append("0");

            //change top of UI to empty
            currentExpression.Clear();

            //sends new variables to form1 UI
            RaiseInputChanged(currentInput.ToString());
            RaiseExpressionChanged(currentExpression.ToString());
        }
        private void btnClearEvent_Click(object sender, EventArgs e)
        {
            //changes any previous values to zero 
            currentInput.Clear();
            currentInput.Append("0");

            //sends new variables to form1 UI
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnBackSpace_Click(object sender, EventArgs e)
        {
            //get length of input
            int currentLength = currentInput.Length;

            //remove the last integer added to the input
            if (currentLength > 1)
                currentInput.Remove(currentLength - 1, 1);
            else
            {
                currentInput.Clear();
                currentInput.Append("0");
            }

            //send to form 1
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            //validation if a decimal is already in the string wont add
            if (currentInput.ToString().Contains("."))
                return;

            //adds decimal
            currentInput.Append(".");
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnPosNeg_Click(object sender, EventArgs e)
        {
            if (currentInput[0] == '0')
                return;
            else if (currentInput[0] == '-')
                currentInput.Remove(0, 1);
            else
                currentInput.Insert(0, '-');

            RaiseInputChanged(currentInput.ToString());
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            currentInput.Append('/');
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            currentInput.Append('*');
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            currentInput.Append("-");
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            currentInput.Append("+");
            RaiseInputChanged(currentInput.ToString());
        }

        private void btnPercentage_Click(object sender, EventArgs e)
        {
           ////////////////////////need to verify expressions first
            
            
        } 

  

    }

}
