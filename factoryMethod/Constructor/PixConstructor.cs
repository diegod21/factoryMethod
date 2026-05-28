using System;
using System.Collections.Generic;
using System.Text;
using factoryMethod.Product;

namespace factoryMethod.Constructor
{
    internal class PixConstructor : Constructor
    {
        public override MethodPayment CriarPagamento()
        {
            PixPayment payment = new PixPayment();
            return payment;
        }

    }
}
