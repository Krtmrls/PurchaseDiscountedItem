using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplication
{
    public abstract class Item
    {
        protected string itemName;
        protected double itemPrice;
        protected int itemQuantity;

        public Item(string name, double price, int quantity)
        {
            itemName = name;
            itemPrice = price;
            itemQuantity = quantity;
        }

        public abstract double GetTotalAmt();
        public virtual void SetPayment(double amount) { }
    }
}



    










