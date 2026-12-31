using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class JDProductImportTaskSearch
    {
        public long? GroupCode { get; set; }

        public int? ImportJDProductStatus { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int PageNo { get; set; }

        public int PageSize { get; set; }

        public JDProductImportTaskSearch()
        {
            this.PageNo = 1;
            this.PageSize = 10;
        }
    }
}
