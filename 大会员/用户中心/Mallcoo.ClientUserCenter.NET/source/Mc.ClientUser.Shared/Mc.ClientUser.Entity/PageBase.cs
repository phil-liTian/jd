using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    public class PageBase<T> where T : class
    {
        public PageBase(int pageIndex, int pageSize, long totalCount, List<T> list)
        {
            this.PageIndex = pageIndex;
            this.PageSize = pageSize;
            this.TotalCount = totalCount;
            this.List = list;
        }
        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public long TotalCount { get; set; }

        public List<T> List { get; set; }
    }
}
