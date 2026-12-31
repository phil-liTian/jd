using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel.Custom
{
    public class InvoiceSetDZModel
    {
        /// <summary>
        /// 是否支持定制开票
        /// </summary>
        public bool IsSupportInvioce { get; set; }

        /// <summary>
        /// 定制开票跳转地址
        /// </summary>
        public string InvioceUrl { get; set; }
    }

    public class GetInvoiceSetDZRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{OrderTradeNo}";
        }
    }

    public class GetInvoiceSetDZResponse : ResponseModel<InvoiceSetDZModel>
    {

    }
}
