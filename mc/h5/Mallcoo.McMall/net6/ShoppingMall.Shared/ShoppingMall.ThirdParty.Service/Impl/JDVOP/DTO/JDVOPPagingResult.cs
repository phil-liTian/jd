using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO
{
    /// <summary>
    /// JDVOP 分页Result
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JDVOPPagingResult<T>
    {
        public int PageSize { get; set; }
        public long PageItemTotal { get; set; }
        public int PageIndex { get; set; }
        public List<T> Items { get; set; }
    }
}