using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 星河集团定制优惠列表
    /// </summary>
    public class XHGetPromotionListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize = 6;
        /// <summary>
        /// 排序(1:默认选择权重排序（权重相同时按照活动开始时间升序排列）; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;6：按照权重倒序展示;7：按照发布时间倒序展示)
        /// </summary>
        public int OrderField { get; set; } = 1;
    }

    /// <summary>
    /// 星河集团定制列表返回
    /// </summary>
    public class XHPromotionListResponse : ResponseModel<List<XHPomtionModel>> { }

    /// <summary>
    /// 星河集团定制返回数据
    /// </summary>
    public class XHPomtionModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }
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
        /// 优惠图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 优惠状态 (1:进行中；2：即将开始；3：已结束)
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> ActLabels { get; set; } = new List<string>();

    }
}
