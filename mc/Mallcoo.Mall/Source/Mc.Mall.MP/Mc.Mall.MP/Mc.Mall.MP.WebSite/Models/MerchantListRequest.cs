using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 商户活动审核入参
    /// </summary>
    public class MerchantListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; } = 0;
        /// <summary>
        /// 审核状态【0、全部；1、待审核；2、已上线；3、已下线；4、审核驳回；】
        /// </summary>
        public int ExamineStatus { get; set; }
        /// <summary>
        /// 活动阶段【0、全部；1、即将开始；2、进行中；3、已结束】
        /// </summary>
        public int ActType { get; set; }
        /// <summary>
        /// 场次类型[0、全部；1、单场次；2、多场次；3、周期性]
        /// </summary>
        public int SessionType { get; set; }
        /// <summary>
        /// js方法
        /// </summary>
        public string JsFunc { get; set; }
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