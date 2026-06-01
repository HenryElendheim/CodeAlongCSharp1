using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace CodeAlongC_
{
    internal class App
    {
        Butikk butikk = new Butikk();
        Cart cart = new Cart();

        public void Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Store | 2 - View Cart | 3 - Remove From Cart | 4 - Checkout");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        {
                            Store();
                            break;
                        }
                    case "2":
                        {
                            cart.InCart();
                            break;
                        }
                    case "3":
                        {
                            break;
                        }
                    case "4":
                        {
                            break;
                        }
                    default:
                        {
                            Menu();
                            break;
                        }
                }
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        void Store()
        {
            while (true)
            {
                Console.WriteLine("Here is everything in the store\n");
                butikk.ShowInv();
                Console.WriteLine($"\n\nTotal price of items in your cart is {cart.MathPrice()}\n");
                Console.Write("\n> ");
                var input = Convert.ToInt32(Console.ReadLine());

                if (input < butikk.varer.Count)
                {
                    cart.AddToCart(butikk.varer[input]);
                    cart.InCart();
                }

                Console.WriteLine($"\n\nTotal price is now {cart.MathPrice()}\n");

                Console.WriteLine("Wanna add more? (Y/N)");
                Console.Write("\n> ");
                var exitInput = Console.ReadLine();

                if (exitInput == "n" || exitInput == "N")
                {
                    break;
                }
            }
        }


    }
}
