using System.Collections.Generic;

namespace Mc.PayCenter.Entity
{
    public class PagedListResult<T>
    {
        public List<T> Result { get; set; }

        public int Index { get; set; }

        public int Size { get; set; }

        public int Total { get; set; }
    }
}
