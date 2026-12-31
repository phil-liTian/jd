using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 优惠列表
    /// </summary>
    public class JRCGetPromotionListReqeust : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 查询类型【0、全部；1、即将上线；2、进行中；3、往期优惠】
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; } = 0;
        /// <summary>
        /// 1、查询在列表中展示的
        /// </summary>
        public int ShowType { get; set; } = 0;
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StarDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndDate { get; set; }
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
    /// 优惠列表
    /// </summary>
    public class JRCGetPromotionListResponse:ResponseModel<JRCGetPromotionListModel> { }
    /// <summary>
    /// 优惠列表实体
    /// </summary>
    public class JRCGetPromotionListModel
    {
        public List<JRCGetPromotionListItem> PromotionItemList { get; set; }
    }
    /// <summary>
    /// 列表详细
    /// </summary>
    public class JRCGetPromotionListItem
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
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
        public int PrmotionStatus { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();
    }

}
