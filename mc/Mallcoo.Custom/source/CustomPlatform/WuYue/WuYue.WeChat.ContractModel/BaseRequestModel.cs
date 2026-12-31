using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
    public class BaseRequestModel : RequestModel
    {
        public List<long> MallIDs { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        /// <summary>
        /// day日，week周，month月
        /// </summary>
        public string DateType { get; set; }
        public int PageSize { get; set; } = 0;
        public int PageIndex { get; set; } = 0;
        /// <summary>
        /// 0全部，1订阅号，2服务号
        /// </summary>
        public int WeChatType { get; set; } = 0;
    }

    public class WeChatRequest : BaseRequestModel
    {
        //直接使用StartDate和EndDate即可，方便控件使用，无需额外使用Date
        //public DateTime Date { get; set; }
    }
}
