using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.MP.WebSite.Areas.API.Model
{
    public class BasePageModel<T> 
    {
        public long TotalCount { get; set; }
        public T DataList { get; set; }

    }

}
