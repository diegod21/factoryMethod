using System;
using System.Collections.Generic;
using System.Text;

namespace factoryMethod.Product
{
    internal class GetReceipt : Receipt
    {
        public override void GetReceiptAll()
        {
            Console.WriteLine("recibo aqui");
        }
    }
}
