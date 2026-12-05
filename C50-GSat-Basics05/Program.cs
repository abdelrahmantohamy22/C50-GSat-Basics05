using System.Drawing;
using static C50_GSat_Basics05.Program;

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


        }
    }
}
