using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    /// <summary>
    /// 入参
    /// </summary>
    public class GetConsumeCardList : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 促销类型[1、活动；2、优惠]
        /// </summary>
        public int MarketType { get; set; }
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIdList { get; set; } = null;
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
