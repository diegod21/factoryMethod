using System;
using System.Collections.Generic;
using System.Text;
using factoryMethod.Product;

namespace factoryMethod.Constructor
{
    internal class GetReceiptCreator : ReceiptCreator
    {
        public override Receipt GetReceipt()
        {
            GetReceipt receipt = new GetReceipt();
            return receipt;
        }

    }
}
