namespace C50_GSat_Basics05
{
    internal class Program
    {
        public class book
        {
            private string password = "secret";


        }
        static void Main(string[] args)
        {
            #region Question 1
            book Book = new book();
            //Console.WriteLine ( Book.password);
            // The above line will give an error because the password field is private and cannot be accessed outside the class.
            #endregion
        }
    }
}
