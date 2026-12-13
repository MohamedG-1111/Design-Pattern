using Delegates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    public delegate void MyDelegate();
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Basic Delegate Usage
            //MyDelegate MyDelegate = new MyDelegate(() => Console.WriteLine("Welcome, User!"));
            //MyDelegate();
            //Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //MyDelegate = ConfirmOrder;
            //MyDelegate();
            //Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //MyDelegate = SayHello;
            //MyDelegate();
            #endregion

            #region Generic Delegate Usage
            //var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //PrintNumber(numbers, n => n % 2 == 0, () => Console.WriteLine("Even Numbers:"));
            //PrintNumber(numbers, n => n % 2 != 0, () => Console.WriteLine("Odd Numbers:"));
            //PrintNumber(numbers, n => n > 5, () => Console.WriteLine("Numbers greater than 5:"));

            #endregion

            #region Before Event Usage
            //Payment.Pay();
            #endregion

            #region After Event Usage
            //PaymentV2.PaymentDone += SendEmailV2.Send;
            //PaymentV2.PaymentDone += StockV2.UpdateStock;
            //PaymentV2.Pay();
            #endregion

            #region After Event Usage with Message
            PaymentV3.PaymentDone += SendEmailV3.Send;
            PaymentV3.PaymentDone += StockV3.UpdateStock;
            PaymentV3.Pay();
            #endregion

        }

        #region Delegate Methods
        //public static void SayHello()
        //{
        //    Console.WriteLine("Hello, World!");   
        //}

        //public static void ConfirmOrder()
        //{
        //    Console.WriteLine("Order confirmed!");
        //}

        //public static void WelcomeUser()
        //{
        //    Console.WriteLine($"Welcome");
        //}
        #endregion

        #region Generic Delegate Methods


        //public static void PrintNumber<T>(IEnumerable<T> numbers,Predicate<T> predicate,Action action)
        //public static void PrintNumber<T>(IEnumerable<T> numbers, Func<T, bool> predicate, Action action)
        //{
        //    action();
        //    foreach (var number in numbers)
        //    {
        //        if (predicate(number))
        //        {
        //            Console.WriteLine(number);
        //        }
        //    }
        //}

        #endregion

    }
}
