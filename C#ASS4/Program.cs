namespace C_ASS4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            /*
             Add a private string password = "secret"; field to a Book class.
            Try to print it from Main(outside the class). What happens, and why?   
            */
            //Book book = new Book();
            //Console.WriteLine(book.password);
            // it will give me error as it is a private field
            //means it can not be accessed outside the class
            #endregion

            #region Question2
            /*
             Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
              Why?
             
            */
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            // yes it will compile as it is internal field that means 
            // it can be accessed  as long as you are within the same project.
            #endregion

            #region Question3
            //Add a public string Title; field to Book. Set it and print it from Main.
            //Book book = new Book();
            //book.Title = "clean code";
            //Console.WriteLine(book.Title);

            #endregion

            #region Question4
            /*
             Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
             assign it Genre.Science, and print it.

            */
            //Book book = new Book();
            //Console.WriteLine(book.genre);

            #endregion


            #region Question5
            /*
             Using the Genre enum above, print the underlying int value of
             Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.  
            */

            //Book book = new Book();
            //int x = (int)Genre.Fiction;
            //int y = (int)Genre.NonFiction;
            //int z = (int)Genre.Science;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            //Console.WriteLine(z);

            #endregion

            #region Question6

            /*
             Given int genreNumber = 1;, cast it into a Genre value and print the result.
             
            */

            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);


            #endregion

            #region Question7
            /*
             Given Genre genre = Genre.Fiction;,
            convert it into a string using ToString() and print it.
             
            */
            //Genre genre = Genre.Fiction;
            //string str= genre.ToString();
            //Console.WriteLine(str);


            #endregion

            #region Question8
            /*
             Given string genreText = "Science";,
             convert it into a Genre value using Enum.Parse() and
             print the result.
            */

            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>( genreText);
            //Console.WriteLine(genre);


            #endregion


            #region Question9
            /*
             Given string genreText = "Mystery"; (not a valid Genre value), 
             use Enum.TryParse() to
             attempt the conversion. Print "Unknown genre" if it fails.
            */

            //string genreText = "Mystery";
            //Genre res;
            //bool flag = Enum.TryParse(genreText,true,out  res );
            //if (flag == false)
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            //else
            //{
            //    Console.WriteLine(res);
            //}


            #endregion

            #region Question10

            /*
             Given string genreText = "Science";, convert it into a Genre value using Enum.
            Parse() and print the result.
            */
           

            #endregion




        }
    }
}
