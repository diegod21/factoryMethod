using factoryMethod.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace factoryMethod.Constructor
{
    internal class CreditCardConstructor : Constructor
    {
        public override MethodPayment CriarPagamento()
        {
            CreditCardPayment payment = new CreditCardPayment();
            return payment;
        }

        
    }
}
