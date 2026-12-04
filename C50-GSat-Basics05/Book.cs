using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_Basics05
{
    public class Book
    {
        private string password ="secret";
        internal int copiesInStock = 5;

        public string Title;

        public Genre BookGenre { get; set; }



    }
}
