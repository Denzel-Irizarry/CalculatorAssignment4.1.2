using System;
using System.Collections.Generic;
using System.Text;


namespace CalculatorAssignment4._1._2
{
    public class MathClass
    {   
        public double Addition(double num1, double num2) {return num1 + num2; }
        public double Subtraction(double num1, double num2) { return num1 - num2; }
        public double Multiplication(double num1, double num2) { return num1 * num2; }
        public double Division(double dividend, double divisor)
        {
            if(dividend == 0 && divisor != 0)
                return 0;
            else if(divisor == 0)
            {
                MessageBox.Show("Cannot divide by zero", "Undefined Number");
                return 0;
            }
            else
                return dividend / divisor;
        }

        //reciprocoal conditions
        public double Reciprocal(double num1)
        {
            if (num1 == 0)
            {
                MessageBox.Show("Cannot divide by zero", "Undefined Number");
                return 0;
            }
            else
                return Math.ReciprocalEstimate(num1);
        }

        //for squared button
        public double Squared(double  num1) { return Math.Pow(num1, 2); }
        
        //square root conditions
        public double SquareRoot(double num1)
        {
            if(num1 == 0 || num1== -0) 
                return 0;
            else if(num1 < 0)
            {
                MessageBox.Show("Negative number has not square root", "Undefined Number");
                return 0;
            }
            else
                return Math.Sqrt(num1);
        }

        //for percentage
        public double Percentage(double total, double percentNumber)
        {
            return (percentNumber / 100) * total;
        }

        //clear button
        public int ClearDisplay() { return 0; }

    }
    
}
