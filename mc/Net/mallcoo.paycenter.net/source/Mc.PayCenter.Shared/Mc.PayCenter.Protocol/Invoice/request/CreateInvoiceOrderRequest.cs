using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 创建开票订单请求参数
    /// </summary>
    public class CreateInvoiceOrderRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 开票金额，分为单位
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 支付订单号列表
        /// </summary>
        public List<string> PayOrderIdList { get; set; }


        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopId <= 0 || MallId <= 0 || Amount<=0 || PayOrderIdList==null || PayOrderIdList.Count<=0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString();
        }
    }
}
