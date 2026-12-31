using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Internal
{
    public class QrSendCouponRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double TradeAmount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
    }
}
