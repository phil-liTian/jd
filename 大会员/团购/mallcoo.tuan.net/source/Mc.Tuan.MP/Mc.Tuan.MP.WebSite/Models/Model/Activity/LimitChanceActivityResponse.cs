using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models
{
    /// <summary>
    /// 营销活动列表结果
    /// </summary>
    public class LimitChanceActivityModel
    {
        /// <summary>
        /// 团购ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public TuanActivityType Type { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 参加活动商品数量
        /// </summary>
        public int GoodsNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public TuanActivityStatus Status { get; set; }
    }

}