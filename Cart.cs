using System;
using System.Collections.Generic;
using System.Text;

namespace CodeAlongC_
{
    internal class Cart
    {
        public List<CartItem> CartItems;

        public Cart()
        {
            CartItems = new List<CartItem>();
        }

        public void InCart()
        {
            Console.WriteLine("Items in cart:");
            foreach (var item in CartItems)
            {
                Console.WriteLine($"Name: {item.Item.Products} | Price: {item.Item.Price} | Amount: {item.Count}");
            }
            Console.WriteLine($"\n\nTotal price is {MathPrice()}\n");
        }

        public void AddToCart(Vare vare)
        {
            var item = CartItems.Find(n => n.Item == vare);

            if (item != null)
            {
                item.Count++;
            }
            else
            {
                CartItems.Add(new CartItem(vare, 1));
            }
        }

        public int MathPrice()
        {
            int total = 0;
            for (int i = 0; i < CartItems.Count; i++)
            {
                total += CartItems[i].Item.Price * CartItems[i].Count;
            }
            return total;
        }
    }
}
