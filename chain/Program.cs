using System;

namespace VendingMachineSimple
{
    public abstract class CoinHandler
    {
        protected CoinHandler NextHandler;

        public void SetNext(CoinHandler next)
        {
            NextHandler = next;
        }

        public abstract void Validate(int amount);
    }

    public class FivePoundHandler : CoinHandler
    {
        public override void Validate(int amount)
        {
            if (amount == 5)
            {
                Console.WriteLine("Step 1 (Sensor 5): Accepted 5 Pounds.");
            }
            else if (NextHandler != null)
            {
                Console.WriteLine("Step 1 (Sensor 5): Not my type, passing to the next sensor...");
                NextHandler.Validate(amount); 
            }
        }
    }

    public class TenPoundHandler : CoinHandler
    {
        public override void Validate(int amount)
        {
            if (amount == 10)
            {
                Console.WriteLine("Step 2 (Sensor 10): Accepted 10 Pounds.");
            }
            else if (NextHandler != null)
            {
                Console.WriteLine("Step 2 (Sensor 10): Not my type, passing to the next sensor...");
                NextHandler.Validate(amount); 
            }
        }
    }

    public class TwentyPoundHandler : CoinHandler
    {
        public override void Validate(int amount)
        {
            if (amount == 20)
            {
                Console.WriteLine("Step 3 (Sensor 20): Accepted 20 Pounds.");
            }
            else
            {
              
                Console.WriteLine($"Machine: Error! {amount} Pounds is not supported.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            var sensor5 = new FivePoundHandler();
            var sensor10 = new TenPoundHandler();
            var sensor20 = new TwentyPoundHandler();

            sensor5.SetNext(sensor10);
            sensor10.SetNext(sensor20);

          
            Console.WriteLine("--- Test 1: Insert 20 Pounds ---");
            sensor5.Validate(20);

            Console.WriteLine("\n--- Test 2: Insert 5 Pounds ---");
            sensor5.Validate(5);

            Console.WriteLine("\n--- Test 3: Insert 50 Pounds ---");
            sensor5.Validate(50);

            Console.ReadKey();
        }
    }
}