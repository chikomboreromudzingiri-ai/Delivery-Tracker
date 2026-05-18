using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryTracker
{
    class Program
    {
        static void Main()
        {
            //Get user input
            Console.Write("Enter delivery status code (P, T, D, X): ");
            char code = char.Parse(Console.ReadLine().ToUpper());

            //Get and display delivery status
            string message = GetDeliveryStatus(code);
            Console.WriteLine("Status: " + message);

            //End of program - allow user to view output
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }//Main()

        //Custom method to determine delivery status
        static string GetDeliveryStatus(char code)
        {
            string s;
            switch (code)
            {
                case 'P':
                    s = "Package is being prepared";
                    break;
                case 'T':
                    s = "In transit";
                    break;
                case 'D':
                    s = "Delivered";
                    break;
                case 'X':
                    s = "Delivery cancelled";
                    break;
                default:
                    s = "Unknown status code";
                    break;
            }
            return s;
        }
    }
}
