using System.Collections.Generic;
using Marasescu_Lucian_Lab2.Models;

namespace Marasescu_Lucian_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}