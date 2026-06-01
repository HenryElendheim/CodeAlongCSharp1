using System;
using System.Collections.Generic;
using System.Text;

namespace CodeAlongC_
{
    internal class CartItem
    {
        public Vare Item;
        public int Count;

        public CartItem(Vare item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}
