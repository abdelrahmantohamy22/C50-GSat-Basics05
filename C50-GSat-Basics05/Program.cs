using System.Drawing;
using static C50_GSat_Basics05.Program;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics05
{
    internal class Program
    {
        #region class book 
        public class book
        {
            private string password = "secret";
            internal int copiesInStock = 5;
            public string Title;
            public Genre property;

        }
        #endregion
        #region enum Genre
        public enum Genre:int
        {
            Science,
            NonFiction,
            Fiction,
        }
        #endregion

        static void Main(string[] args)
        {
            #region Question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //    (outside the class). What happens, and why? 
            book Book = new book();
            //Console.WriteLine ( Book.password);
            // The above line will give an error because the password field is private and cannot be accessed outside the class.
            #endregion

            #region Question 2 
            //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile?
            //Why?
            Console.WriteLine(Book.copiesInStock);

            #endregion

            #region Question 3
            //Add a public string Title; field to Book.Set it and print it from Main.
            Console.WriteLine(Book.Title);
            #endregion

            #region Question 4
                    //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
                    //    assign it Genre.Science, and print it.
            Console.WriteLine(Book.property);
            #endregion

            #region Question 5
            //    Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine((int)Genre.Science);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Fiction);
            #endregion

            #region Question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            genreNumber = (int)Genre.NonFiction;
            Console.WriteLine(genreNumber);
            #endregion

            #region Question 7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Console.WriteLine(Genre.Fiction.ToString());
            #endregion

            #region Question 8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.
            string genreText = "Science";
            Genre genreValue = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genreValue);

            #endregion

            #region Question 9 
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion. Print "Unknown genre" if it fails.
            string genreTeXt = "Mystery";
            if (Enum.TryParse(typeof(Genre), genreText, out object result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion

        }
    }
}
