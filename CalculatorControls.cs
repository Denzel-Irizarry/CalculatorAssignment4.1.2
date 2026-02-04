using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorAssignment4._1._2
{
    public class CalculatorControls:UserControl
    {
        public event EventHandler<string>? InputChanged;
        public event EventHandler<string>? ExpressionChanged;
        public event EventHandler<string>? ResultComputed;

        protected void RaiseInputChanged(string text) =>
            InputChanged?.Invoke(this, text);

        protected void RaiseExpressionChanged(string text) =>
            ExpressionChanged?.Invoke(this, text);

        protected void RaiseResultComputed(string text) =>
            ResultComputed?.Invoke(this, text);
    }
}
