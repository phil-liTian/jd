using Mc.Gift.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 积分换礼之前的预判
    /// </summary>
    public class CheckForExchangeGiftRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 等级优惠ID
        /// </summary>
        public string DiscountID { get; set; }
        /// <summary>
        /// 兑换来源
        /// </summary>
        public ExchangeSource ExchangeSource = ExchangeSource.UserClient;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}-{GID}";
        }
    }
}
