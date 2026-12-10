namespace C__Basics_Session04
{
    internal class Program
    { // question 3
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        // question 4
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        // question 5
        public static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        // question 6
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        // question 7
        public static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        // question 8
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        // question 9
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        // question 10
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }

        // question 12
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        static void Main(string[] args)
        {
            // question 1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            // question 2
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);

            // question 3
            PrintWelcomeMessage();

            // question 4
            PrintBookTitle("Clean Code");

            // question 5
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages); // 400


            // question 6
            prices = new double[] { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);

            // question 7
            AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages);

            // question 8
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);

            // question 9
            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine(price);
            }

            // question 10
            PrintBookInfo("Clean Code");
            PrintBookInfo("Clean Code", 464);

            // question 11
            PrintBookInfo(pages: 464, title: "Clean Code");

            // question 12
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
        }

       
    }
}
