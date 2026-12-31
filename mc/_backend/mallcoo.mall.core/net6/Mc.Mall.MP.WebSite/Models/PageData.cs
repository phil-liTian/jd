using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class PageData<T>
    {
        public List<T> Data { get; set; }

        public long Count { get; set; }
    }
}