using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 团购买家留言
    /// </summary>
    public class TuanBuyerMsgDto
    {
        /// <summary>
        /// 商场是否开启买家留言
        /// </summary>
        public bool IsOpenBuyerMsg { get; set; }

        /// <summary>
        /// 买家留言标题
        /// </summary>
        public string BuyerMessageTitle { get; set; }

        /// <summary>
        /// 买家留言
        /// </summary>
        public string BuyerMessage { get; set; }
    }
}
