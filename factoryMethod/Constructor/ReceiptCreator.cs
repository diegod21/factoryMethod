using System;
using System.Collections.Generic;
using System.Text;
using factoryMethod.Product;

namespace factoryMethod.Constructor
{
    abstract class ReceiptCreator          
    {
        public abstract Receipt GetReceipt();

    }
}
