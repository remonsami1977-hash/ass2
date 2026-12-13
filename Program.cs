namespace ass2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);




            int[,] shelfCopies = {

               {3,5 },
               {1,4 }
            };
            Console.WriteLine(shelfCopies[0, 1]);




            static void PrintWelcomeMessage() {
                Console.WriteLine("Welcome to the Library!");

            }
            // static void Main()
            {
                PrintWelcomeMessage();

            }




            static void PrintBookTitel(string title)
            {
                Console.WriteLine("Book Title:" + title);
            }
            // static void Main()
            {
                PrintBookTitel("Clean Code");
            }




            static void AddBonusPages(int pages)
            {
                pages = pages + 50;
            }
            //   static void Main()
            {
                int pages = 400;
                AddBonusPages(pages);
                Console.WriteLine(pages);

            }






            static void ApplyDiscount(double[] prices)
            {
                prices[0] = prices[0] - 5;
            }

            // static void Main()
            {
                double[] prices = { 25.5, 40.0 };

                ApplyDiscount(prices);
                Console.WriteLine(prices[0]);
            }




            static void AddBonusPagesByRef(ref int pages)
            {
                pages = pages + 50;
            }

            static void Main()
            {
                int pages = 400;

                AddBonusPagesByRef(ref pages);

                Console.WriteLine(pages);
            }




            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }

            // static void Main()
            {
                double[] prices = { 25.5, 40.0 };

                ReplaceArray(ref prices);

                Console.WriteLine(prices.Length);
            }




            static void PrintBookInfo(string titel, int pages = 300)
            {
                Console.WriteLine("Book: " + titel);
                Console.WriteLine("Pages: " + pages);
            }
            // static void Main()
            {
                PrintBookInfo("clean Code");
                PrintBookInfo("Refactoring", 450);
            }




            static void PrintBookInfo(string titel, int pages = 300)
            {
                Console.WriteLine("Book: " + titel);
                Console.WriteLine("Pages: " + pages);
            }
              static void Main()
            {
                PrintBookInfo(pages:450, titel: "Clean Code");
                
            }

    }
    
}
