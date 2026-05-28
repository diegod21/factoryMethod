using System;
using System.Collections.Generic;
using System.Text;

namespace factoryMethod.Product
{
    class PixPayment : MethodPayment


    {

        public override void Process(double value)
        {
            value = value - (value * 0.1);
            Console.WriteLine("valor processado com desconto do pix " + value);
        }




    }
}
