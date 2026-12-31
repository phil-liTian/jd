using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
    public class PageResponseModel<TData> : ResponseModel<PageResponseDataModel<TData>>
    {

    }
    public class PageResponseDataModel<TData>
    {
        public long Count { get; set; }
        public List<TData> Items { get; set; }
    }
}
