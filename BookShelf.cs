using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPsBasics
{
    public class BookShelf
    {
        private string[] _books = new string[10];
        
        public string this[int index]
        {
            get
            {
                if (index >= 0 && index <= _books.Length)
                    return _books[index];
                else return "Invalid Index";
            }
            set {
                if (index>=0 && index <= _books.Length)
                {
                    _books[index]= value;   
                }
            }

        }

    }
}
