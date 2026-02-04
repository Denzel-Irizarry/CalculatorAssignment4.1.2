using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;



namespace CalculatorAssignment4._1._2
{

    public partial class StandardCalcControl : UserControl
    {
        //allows to use prebuild operations from MathClass 
        MathClass mathCalc = new MathClass();

        //stack to keep user input
        Stack<double> standardMath = new Stack<double>();
        Stack<string> standardMathStrings = new Stack<string>();

        //Default values for UI Display
        private string currentInput = "0";
        private string currentExpression = "";

        public StandardCalcControl()
        {
            InitializeComponent();

            //loads the joint button control
            DigitButton();

        }

        //this will take user input as events
        public event EventHandler<string>? InputChanged;
        public event EventHandler<string>? ExpressionChanged;
        public event EventHandler<string>? ResultComputed;

        //will fire to form 1 to change current input
        private void RaiseInputChanged(string text)
        {
            InputChanged?.Invoke(this, text);
        }

        //will send to form 1 to change Expression
        private void RaiseExpressionChanged(string text)
        {
            ExpressionChanged?.Invoke(this, text);
        }

        //will send to form 1 to change result
        private void RaiseResultComputed(string text)
        {
            ResultComputed?.Invoke(this, text);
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
            btn9.Click += DigitBtn_Click;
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
            //checks if empty 
            if (currentInput == "0")
                currentInput = digits;
            else
                currentInput += digits;

            //send to form1
            RaiseInputChanged(currentInput);
        }

        private void CtnClear_Click(object sender, EventArgs e)
        {
            //changes any previous values to zero 
            currentInput = "0";

            //change top of UI to empty
            currentExpression = string.Empty;

            //sends new variables to form1 UI
            RaiseInputChanged(currentInput);
            RaiseExpressionChanged(currentExpression);
        }
        private void btnClearEvent_Click(object sender, EventArgs e)
        {
            //changes any previous values to zero 
            currentInput = "0";

            //sends new variables to form1 UI
            RaiseInputChanged(currentInput);
        }

        private void btnBackSpace_Click(object sender, EventArgs e)
        {
            //get length of input
            int currentLength = currentInput.Length;

            //validate if you can remove length
            if (currentLength > 1)
                currentInput = currentInput.Substring(0, currentLength - 1);
            else
                currentInput = "0";

            //send to form 1
            RaiseInputChanged(currentInput);
        }
        

       
    }

}
