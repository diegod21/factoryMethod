using System;
using System.Collections.Generic;
using System.Text;

namespace factoryMethod.Product
{
    internal class CreditCardPayment : MethodPayment
    {
        public override void Process(double value)
        {
            value = value + (value * 0.1);
            Console.WriteLine("valor processado com taxa de 15% " + value);
        }
    }
}

