using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 开启分账请求参数
    /// </summary>
    public class AsyncShareOrderRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 店铺ID，已废弃，只需上传SharingDataExtend.SharingData下ShopId和MchId
        /// </summary>
        [Obsolete]
        public long ShopId { get; set; }

        /// <summary>
        /// 平台子商户ID，已废弃，只需上传SharingDataExtend.SharingData下ShopId和MchId
        /// </summary>
        [Obsolete]
        public long MchId { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 分账相关描述
        /// </summary>
        public AsyncSharingDataExtend SharingDataExtend { get; set; }

        /// <summary>
        /// 索引Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }

        /// <summary>
        /// 校验
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0) { return false; }
            if (string.IsNullOrEmpty(OrderNo)) { return false; }
            if (SharingDataExtend == null || SharingDataExtend.SharingData == null || SharingDataExtend.SharingData.Count <= 0) { return false; }
            foreach (var sharingData in SharingDataExtend.SharingData)
            {
                if (sharingData.ShopId <= 0 && sharingData.MchId <= 0 || sharingData.Amount <= 0 || string.IsNullOrEmpty(sharingData.ShareOrderNo) || sharingData.Type== Enum.ProfitShareType.None)
                {
                    return false;
                }
            }
            return true;
        }
    }

    /// <summary>
    /// 异步分账扩展信息
    /// </summary>
    public class AsyncSharingDataExtend
    {
        /// <summary>
        /// 分账信息
        /// </summary>
        public List<SharingData> SharingData { get; set; }
    }
}
