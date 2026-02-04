using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;



namespace CalculatorAssignment4._1._2
{

    public partial class StandardCalcControl : CalculatorControls
    {
        public StandardCalcControl()
        {
            InitializeComponent();

            //loads the joint button control
            DigitButton();
        }

        //stack to keep user input
        private readonly Stack<double> Values = new Stack<double>();
        private readonly Stack<string> Operations = new Stack<string>();

        //String builder for UI Display
        private StringBuilder currentInput = new StringBuilder("0");
        private StringBuilder currentExpression = new StringBuilder("");

        //sets the importance of the operation variables
        private int PrecedenceOfOperator(string Operations)
        {
            return (Operations == "+" || Operations == "-") ? 1 :
            (Operations == "*" || Operations == "/") ? 2 : 0;
        }

        //allows to use prebuild operations from MathClass 
        MathClass mathCalc = new MathClass();

        private double ApplyMaths(string operation, double num1, double num2)
        {
            switch (operation)
            {
                case "+":
                    return mathCalc.Addition(num1, num2);
                case "-":
                    return mathCalc.Subtraction(num1, num2);
                case "*":
                    return mathCalc.Multiplication(num1, num2);
                case "/":
                    return mathCalc.Division(num1, num2);
                default:
                    return 0;
            }
            ;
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
            HandleOperations("/");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            HandleOperations("*");
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            HandleOperations("-");
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            HandleOperations("+");
        }

        private void btnPercentage_Click(object sender, EventArgs e)
        {
            //return if not convertable
            if (!double.TryParse(currentInput.ToString(), out double percentNumber))
                return;

            // if no left operator return integer as a percentage
            if (Values.Count == 0)
            {
                double simplePercent = percentNumber / 100.0;
                currentInput.Clear();
                currentInput.Append(simplePercent.ToString());
                RaiseInputChanged(currentInput.ToString());
                return;
            }

            double leftOperand = Values.Peek();
            double percentValue = mathCalc.Percentage(leftOperand, percentNumber);

            currentInput.Clear();
            currentInput.Append(percentValue.ToString());

            RaiseInputChanged(currentInput.ToString());
        }

        //this handles the operations 
        private void HandleOperations(string oper)
        {
            if (double.TryParse(currentInput.ToString(), out double value))
            {
                Values.Push(value);

                while (Operations.Count > 0 && PrecedenceOfOperator(Operations.Peek()) >= PrecedenceOfOperator(oper))
                {
                    //removes the variables from the stack in order and operation
                    double popOne = Values.Pop();
                    double popTwo = Values.Pop();
                    string ops = Operations.Pop();

                    //adds the result to Values after operations
                    Values.Push(ApplyMaths(ops, popTwo, popOne));
                }
                Operations.Push(oper);

                //for the top of the result
                currentExpression.Append(currentInput.ToString());
                currentExpression.Append(" ");
                currentExpression.Append(oper);
                currentExpression.Append(" ");

                RaiseExpressionChanged(currentExpression.ToString());

                currentInput.Clear();
                currentInput.Append("0");
                RaiseInputChanged(currentInput.ToString());
            }
        }

        //handles equality sign
        private void btnEqual_Click(object sender, EventArgs e)
        {
            //variable for string input only
            string typed = currentInput.ToString();

            //logic for typed string
            if (typed.Contains("+") || typed.Contains("-") || typed.Contains("*") || typed.Contains("/"))
            {
                double result = EvaluateExpression(typed);

                currentInput.Clear();
                currentInput.Append(result.ToString());

                RaiseInputChanged(currentInput.ToString());
                RaiseExpressionChanged(string.Empty);
                return;
            }


            //logic for the buttons
            if (double.TryParse(currentInput.ToString(), out double value))
            {
                Values.Push(value);

                while (Operations.Count > 0)
                {
                    //removes the variables from the stack in order and operation
                    double popOne = Values.Pop();
                    double popTwo = Values.Pop();
                    string ops = Operations.Pop();

                    //adds the result to Values after operations
                    Values.Push(ApplyMaths(ops, popTwo, popOne));
                }

                double result = Values.Pop();
                currentInput.Clear();
                currentInput.Append(result.ToString());

                RaiseInputChanged(currentInput.ToString());
                RaiseExpressionChanged(string.Empty);
            }
        }

        //reciprocal
        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            //return if input not a double
            if (!double.TryParse(currentInput.ToString(), out double value))
                return;

            double result = mathCalc.Reciprocal(value);

            currentInput.Clear();
            currentInput.Append(result.ToString());

            RaiseInputChanged(currentInput.ToString());
        }

        private void btnXSquared_Click(object sender, EventArgs e)
        {
            //return if not a double
            if (!double.TryParse(currentInput.ToString(), out double value))
                return;

            double result = mathCalc.Squared(value);

            currentInput.Clear();
            currentInput.Append(result.ToString());

            RaiseInputChanged(currentInput.ToString());
        }

        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            //return if not double
            if (!double.TryParse(currentInput.ToString(), out double value))
                return;

            double result = mathCalc.SquareRoot(value);

            currentInput.Clear();
            currentInput.Append(result.ToString());

            RaiseInputChanged(currentInput.ToString());
        }
        private double EvaluateExpression(string expression)
        {
            //removes any of the button logic
            Values.Clear();
            Operations.Clear();

            //string builder helps for numbers longer than 1 length or decimals
            StringBuilder number = new StringBuilder();

            //length of expression
            int expressionLength = expression.Length;
            for (int i = 0; i < expressionLength; i++)
            {
                //make the index into a char
                char c = expression[i];

                //doesn't add any whitespace skips the rest
                if (char.IsWhiteSpace(c))
                    continue;

                //adds if it is decimal and skips the rest 
                if (char.IsDigit(c) || c == '.')
                {
                    number.Append(c);
                    continue;
                }

                // push the first number
                if (number.Length > 0)
                {
                    Values.Push(double.Parse(number.ToString()));
                    number.Clear();
                }

                //if the next char is an operator
                string operat = c.ToString();

                while (Operations.Count > 0 &&
                       PrecedenceOfOperator(Operations.Peek()) >= PrecedenceOfOperator(operat))
                {
                    double b = Values.Pop();
                    double a = Values.Pop();
                    string prevOp = Operations.Pop();
                    Values.Push(ApplyMaths(prevOp, a, b));
                }

                Operations.Push(operat);
            }

            // push last number
            if (number.Length > 0)
                Values.Push(double.Parse(number.ToString()));

            // mixing the stack with values and operations to math
            while (Operations.Count > 0)
            {
                double b = Values.Pop();
                double a = Values.Pop();
                string op = Operations.Pop();
                Values.Push(ApplyMaths(op, a, b));
            }

            return Values.Pop();
        }

        //for typed input
        public void SetTypedInput(string text)
        {
            currentInput.Clear();
            currentInput.Append(text);
        }
    }
}
