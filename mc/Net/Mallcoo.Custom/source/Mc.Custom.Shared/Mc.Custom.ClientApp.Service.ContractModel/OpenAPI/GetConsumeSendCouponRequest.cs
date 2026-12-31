using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OpenAPI
{
    public class GetConsumeSendCouponRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 消费订单号
        /// </summary>
        public string TradeSerialNo { get; set; }
        public DateTime TradeTime { get; set; }
        public double Amount { get; set; }
        public long McShopID { get; set; }
        public string CrmShopID { get; set; }
        public string DevShopID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},tradeserialno:{TradeSerialNo}";
        }
    }
}
