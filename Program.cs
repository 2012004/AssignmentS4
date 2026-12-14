using System;
namespace AssignmentS4
{
    class Program
    {
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Title: " + title + ", Pages: " + pages);
        }

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        static void AddBonusPagesByRef(ref int pages)
        {
            pages = pages + 50;
        }

        static void ApplyDiscount(double[] prices)
        {
            prices[0] = prices[0] - 5;
        }


        static void AddBonusPages(int pages)
        {
            pages = pages + 50;
        }
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book Title: " + title);
        }
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        static void main()
        {
            //Q1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            //Q2
            int[,] shelfCopies = new int[2, 2];

            shelfCopies[0, 0] = 3;
            shelfCopies[0, 1] = 5;
            shelfCopies[1, 0] = 1;
            shelfCopies[1, 1] = 4;
            Console.WriteLine(shelfCopies[1, 0]);

            //Q3
            PrintWelcomeMessage();

            //Q4
            PrintBookTitle("Clean Code");

            //Q5
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);

            //q6
            double[] prices2 = { 25.5, 40.0 };
            ApplyDiscount(prices2);
            Console.WriteLine(prices2[0]);

            //q7
            int pages2 = 400;
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);

            //q8
            ReplaceArray(ref prices2);
            Console.WriteLine(prices2.Length);

            //q9
            PrintBookInfo("C# Basics");
            PrintBookInfo("C# Basics", 500);

            //q10
            PrintBookInfo(pages: 250, title: "Clean Code");
        }
    }
}