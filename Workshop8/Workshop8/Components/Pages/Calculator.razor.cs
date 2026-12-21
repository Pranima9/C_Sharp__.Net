using Microsoft.AspNetCore.Components;

namespace Workshop8.Components.Pages
{
    public partial class Calculator
    {
        private double num1 = 0;
        private double num2 = 0;
        private double result = 0;

        private void Add() => result = num1 + num2;
        private void Subtract() => result = num1 - num2;
        private void Multiply() => result = num1 * num2;

        private void Divide()
        {
            if (num2 != 0)
                result = num1 / num2;
            else
                result = 0;
        }
    }
}