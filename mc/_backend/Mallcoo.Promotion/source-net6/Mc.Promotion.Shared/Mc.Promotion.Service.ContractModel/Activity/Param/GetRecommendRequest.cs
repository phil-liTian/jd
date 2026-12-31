using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity.Param
{
    /// <summary>
    /// 消费助手推荐--入参
    /// </summary>
    public class GetRecommendRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 促销类型[1、活动；2、优惠]
        /// </summary>
        public int MarketType { get; set; } = 1;
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
    public class GetRecommendPageListResponse: ResponseModel<GetRecommendListResponse> { }
    public class GetRecommendListResponse
    {
        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 记录
        /// </summary>
        public List<GetRecommendListItem> Items { get; set; }
    }

    public class GetRecommendListItem
    {
        /// <summary>
        /// 促销类型[1、活动；2、优惠]
        /// </summary>
        public int MarketType { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public long ID {  get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string EffectTime { get; set; }

    }

}
