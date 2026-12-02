namespace Assignment3C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
            double[] prices= { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            */
            #endregion

            #region Question 2
            /*
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);
            */
            #endregion

            #region Question 3 call
            /*
            PrintWelcomeMessage();
            */
            #endregion

            #region Question 4
            /*
            PrintBookTitle("Clean Code");
            */
            #endregion

            #region Question 5
            /*
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine("Total pages after bonus: " + pages);
            */

            // int is a value type ,so it passes a copy so 50 is added to the copy of pages and not the original variable
            #endregion

            #region Question 6
            /*
            double[] prices = { 25.5, 40.0 };
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            */

            // array is a reference type, so it passes the reference to the array, and the original array is changed.
            #endregion

            #region Question 7
            /*
            int pages = 400;
            AddBonusPages(ref pages);
            Console.WriteLine("Total pages after bonus: " + pages);
            */

            // difference from q5 is that we are using ref itself not a copy of it so the value changes
            #endregion

            #region Question 8
            /*
            double[] prices = { 25.5, 40.0 };
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
            */
            #endregion


            #region Question 9
            /*
            if(TryGetPrice("Clean Code",out double price))
            {
                Console.WriteLine("Price of Clean Code: " + price);
            }
            else
            {
                Console.WriteLine("Book not found."+price);
            }*/
            #endregion

            #region Question 10
            /*
            PrintBookInfo("Clean Code");
            PrintBookInfo("Book 2", 460);
            */
            #endregion


            #region Question11
            /*
            PrintBookInfo(pages: 500, title: "Clean code");
            */
            #endregion

            #region Question12
            /*
            PrintAllTitles("Clean Code", "Refactoring", "Design Patterns");
            */
            #endregion


        }
        #region  Question 3 function
        /*
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }*/
        #endregion

        #region Question 4 function
        /*
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        */
        #endregion

        #region Question 5 function
        /*
        public static void AddBonusPages(int pages)
        {
            pages += 50;
        }*/
        #endregion

        #region Question 6 function
        /*
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }*/
        #endregion

        #region Question 7 function
        /*
        public static void AddBonusPages( ref int pages)
        {
            pages += 50;
        }*/
        #endregion


        #region Question 8 function
        /*
        public static void ReplaceArray( ref double[] prices)
        {
            prices=new double[] { 10.0, 12.5, 15.0 };
        }
        */
        #endregion


        #region Question 9 function
        /*
        public static bool TryGetPrice(string title, out double price)
        {
            if(title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0.0;
                return false;
            }
        }
        */
        #endregion

        #region Question 10 & 11 function
        /*
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"title: {title}, pages: {pages}");
        }
        */
        #endregion

        #region Question 12 function
        /*
        public static void PrintAllTitles(params string[] titles)
        {
            foreach(string  i in titles)
            {
                Console.WriteLine(i);
            }
        }*/
        #endregion

    }
}
    