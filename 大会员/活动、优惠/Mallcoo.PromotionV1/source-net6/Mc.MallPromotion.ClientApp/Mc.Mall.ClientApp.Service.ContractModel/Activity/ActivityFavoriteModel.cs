using Mc.Mall.ClientApp.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.Activity
{
    /// <summary>
    /// 活动收藏请求
    /// </summary>
    public class ActivityFavoriteRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }
    }

    /// <summary>
    /// 活动收藏响应
    /// </summary>
    public class ActivityFavoriteResponse : ResponseModel { }

    /// <summary>
    /// 取消活动收藏请求
    /// </summary>
    public class CancelActivityFavoriteRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
    }

    /// <summary>
    /// 取消活动收藏响应
    /// </summary>
    public class CancelActivityFavoriteResponse : ResponseModel { }

    /// <summary>
    /// 活动收藏列表查询请求
    /// </summary>
    public class GetActivityFavoriteListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID（必填）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第几页（默认1）
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据（默认10）
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 活动收藏列表查询响应（与Promotion/GetList返回值一致）
    /// </summary>
    public class GetActivityFavoriteListResponse : ResponseModel<List<PromotionLModel>>
    {
        /// <summary>
        /// 活动总数
        /// </summary>
        public long TotalCount { get; set; }
    }

    /// <summary>香港置地活动收藏列表响应。</summary>
    public class GetXgzdFavoriteListResponse : ResponseModel<List<XgzdFavoriteItem>>
    {
        public long TotalCount { get; set; }
    }

    public class XgzdFavoriteItem : PromotionLModel
    {
        /// <summary>本次收藏时间；列表按此时间倒序。</summary>
        public DateTime FavoriteTime { get; set; }

        /// <summary>活动是否已禁用；独立于 Status 的活动时间状态。</summary>
        public bool IsOffShelf { get; set; }
    }
}