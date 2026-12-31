using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Pgae
{
    public class Page<T>
    {
        public List<T> Data { get; set; }

        public long Count { get; set; }
    }
}
