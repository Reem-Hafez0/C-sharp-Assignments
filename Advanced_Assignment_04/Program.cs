namespace Advanced_Assignment_04
{
    class Program
    {
        static void Main(string[] args)
        {
            #region a) UserDefinedDelegate
            // a) Using the user-defined delegate (custom delegate)
            Book bk1 = new Book("X1", "book1"
                                new string[] { "salma", "ali" },
                                DateTime.Parse("2020-01-15"), 180);

            Book bk2 = new Book("X2", "book2",
                                new string[] { "Reem", "Adam" },
                                DateTime.Parse("2024-10-10"), 220);

            Book bk3 = new Book("X3", "book3",
                                new string[] { "Omar" },
                                DateTime.Parse("2023-07-07"), 95);

            List<Book> library = new List<Book>() { bk1, bk2, bk3 };

            //LibraryEngine.ProcessBooks(library, new BookFunctionPointer(BookFunctions.GetTitle));
            //LibraryEngine.ProcessBooks(library, new BookFunctionPointer(BookFunctions.GetAuthors));
            //LibraryEngine.ProcessBooks(library, new BookFunctionPointer(BookFunctions.GetPrice));

            #endregion


            #region b) Built-in Delegate
            // b) Using built-in delegate Func<Book, string>
            //Func<Book, string> selectTitle = BookFunctions.GetTitle;
            //LibraryEngine.ProcessBooks(library, selectTitle);
            #endregion


            #region c) Anonymous Method
            // c) Anonymous method for ISBN
            //Func<Book, string> fetchISBN = delegate (Book b)
            //{
            //    return $"ISBN => {b.ISBN}";
            //};
            //LibraryEngine.ProcessBooks(library, fetchISBN);
            #endregion


            #region d) Lambda Expression
            // d) Lambda Expression for Publication Date
            Func<Book, string> pubDate = b => $"Published On: {b.PublicationDate:yyyy-MM-dd}";
            LibraryEngine.ProcessBooks(library, pubDate);
            #endregion

        }
    }
}
