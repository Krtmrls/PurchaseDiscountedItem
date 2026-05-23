using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplication
{
    public class DiscountedItem : Item
    {
        private double discount;
        private double payment;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            this.discount = discount * 0.01; // convert % to decimal
        }

        public override double GetTotalAmt()
        {
            double discountedPrice = itemPrice - (itemPrice * discount);
            return discountedPrice * itemQuantity;
        }

        public override void SetPayment(double amount)
        {
            payment = amount;
        }

        public double GetChange()
        {
            return payment - GetTotalAmt();
        }
    }
}
