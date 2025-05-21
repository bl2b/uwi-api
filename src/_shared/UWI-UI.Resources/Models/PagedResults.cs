using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UWI_UI.Resources.Models
{
    public abstract class PagedResults
    {
        //public IEnumerable<T> items { get; set; }

        public Pagination pagination { get; set; }
    }

    public class Pagination
    {
        public int page { get; set; }

        public int per_page { get; set; }

        public int total_items { get; set; }

        public int total_pages { get; set; }
    }
}
