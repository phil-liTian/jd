using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取商户进件信息
    /// </summary>
    public class GetAccountApplyMessageResponse
    {
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }
        /// <summary>
        /// 进件状态描述
        /// </summary>
        public string ApplyMentStatusDesc { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopState ShopState { get; set; }


    }
}
