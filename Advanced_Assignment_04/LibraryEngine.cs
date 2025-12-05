using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_Assignment_04
{
    public delegate string BookFunctionPointer(Book B);
    class LibraryEngine
    {
        public static void ProcessBooks(List<Book> bList,Func<Book, string> bFunction)

        {
            if (bList?.Count > 0 && bFunction is not null)
            {
                foreach (Book b in bList)
                {
                    Console.WriteLine(bFunction(b));
                }
            }
        }
    }
}
