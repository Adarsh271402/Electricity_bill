using System.Runtime.ConstrainedExecution;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Custumer Name: ");
            string custnam = Console.ReadLine();
            Console.Write("Enter a ID number: ");
            int idnum = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter a Cunsumed Unit: ");
            int unit = Convert.ToInt32(Console.ReadLine());
            double chargedAmount;
            double total;

            if (unit < 199)
            {
                Console.WriteLine("Amount Charges @Rs. 1.20 Per Unit:");
                chargedAmount = 1.20;
            }
            else if (unit > 200 && unit < 400)
            {
                Console.WriteLine("Amount Charges @Rs. 1.50 Per Unit:");    
                chargedAmount = 1.50;
            }
            else if (unit > 400 && unit < 600)
            {
                Console.WriteLine("Amount Charges @Rs. 1.80 Per Unit:");
                chargedAmount = 1.80;
            }
            else
            {
                Console.WriteLine("Amount Charges @Rs. 2.00 Per Unit:");
                chargedAmount = 2.00;
            }
            total = chargedAmount * unit;
            if (total < 100)
            {
                total = 100;
            }
            else if(total > 400)
            {
                total += total * .15;

            }
            Console.WriteLine($"Customer Name : {custnam}");
            Console.WriteLine($"ID Number : {idnum}");
            Console.WriteLine($"ID Number : {unit}");
            Console.WriteLine("Charge per Unit: Rs. " + total);
            //Expected Output :
            // Customer IDNO :1001
            //Customer Name :James
            //unit Consumed: 800
            //Amount Charges @Rs. 2.00 per unit : 1600.00
            //Surchage Amount : 240.00
            //Net Amount Paid By the Customer : 1840.00

        }
    }
}
