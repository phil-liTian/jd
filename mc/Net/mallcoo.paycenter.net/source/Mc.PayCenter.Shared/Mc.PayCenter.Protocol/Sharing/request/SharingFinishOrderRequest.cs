using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 
    /// </summary>
    public class SharingFinishOrderRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 店铺ID，已废弃，不再校验
        /// </summary>
        [Obsolete]
        public long ShopId { get; set; }

        /// <summary>
        /// 平台子商户ID，已废弃，不再校验
        /// </summary>
        [Obsolete]
        public long MchId { get; set; }

        /// <summary>
        /// 完结分账单号，业务完结分账单号，注意唯一
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 完结描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }

        /// <summary>
        /// 验证方法
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0) { return false; }
            if (string.IsNullOrEmpty(SharingOrderNo)) { return false; }
            if (string.IsNullOrEmpty(OrderNo)) { return false; }
            return true;
        }
    }
}
