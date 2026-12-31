using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.Model
{
    public class CashPoolingDetailVm<T>
    {
        public List<T> _list { get; set; }
        public long total { get; set; }

    }
}
