using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 查询团购促销
    /// </summary>
    public class GetMarketRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 促销类型[3、团购]
        /// </summary>
        public int MarketType { get; set; } = 3;
        /// <summary>
        /// 名称-模糊处理
        /// </summary>
        public string Name { get; set; }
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
    /// <summary>
    /// 判断是否存在促销
    /// </summary>
    public class GetIsHasMarketRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 促销类型[1、活动；2、优惠]
        /// </summary>
        public int MarketType { get; set; } = 3;
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIdList { get; set; } = null;
    }

}
