using Mc.PayCenter.Enum.Apply;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.Sharing.request
{
    /// <summary>
    /// 解冻请求参数
    /// </summary>
    public class UnfreezeSharingOrderRequest : RequestModel, ISearchKey, IRequestValidate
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
        /// 解冻类型
        /// </summary>
        public UnfreezeType UnfreezeType { get; set; }        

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
            if (string.IsNullOrEmpty(OrderNo)) { return false; }
            if (UnfreezeType <= 0) { return false; }
            return true;
        }
    }
}
