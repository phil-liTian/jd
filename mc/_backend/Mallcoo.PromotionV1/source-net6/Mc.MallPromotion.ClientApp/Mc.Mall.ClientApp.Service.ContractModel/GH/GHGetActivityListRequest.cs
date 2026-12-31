using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 成都光环购物公园 -- 定制活动列表入参
    /// </summary>
    public class GHGetActivityListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动用途【1、活动；2、优惠】
        /// </summary>
        public PromotionUsedForType Type { get; set; } = PromotionUsedForType.Activity;
        /// <summary>
        /// 查询类型【0、全部；1、即将上线；2、进行中；3、往期优惠】
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; } = 0;
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; } = 0;
        /// <summary>
        /// 关键字查询【正副标题】
        /// </summary>
        public string KeyWord { get; set; }
        /// <summary>
        /// 是否使用时间段
        /// </summary>
        public bool IsUseTimePeriod { get; set; } = true;
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize = 10;
        /// <summary>
        /// 排序(1:默认选择权重排序（权重相同时按照活动开始时间升序排列）; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;6：按照权重倒序展示;7：按照发布时间倒序展示)
        /// </summary>
        public int OrderField { get; set; } = 1;
    }

    /// <summary>
    /// 查询返回列表数据
    /// </summary>
    public class GHGetActivityListResponse:ResponseModel<GHGetActivityModelResponse> { }

    /// <summary>
    /// 列表数据
    /// </summary>
    public class GHGetActivityModelResponse
    {
        /// <summary>
        /// 详细集合
        /// </summary>
        public List<GHGetActivityItem> GHGetActivityItems { get; set; }

        public GHGetActivityModelResponse()
        {
            GHGetActivityItems = new List<GHGetActivityItem>();
        }
    }

    /// <summary>
    /// 活动列表返回详细数据
    /// </summary>
    public class GHGetActivityItem
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 优惠状态 (1：即将开始；2:进行中；3：已结束)
        /// </summary>
        public int ActStatus { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();
    }
}
