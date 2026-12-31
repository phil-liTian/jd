using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models
{
    public class PopTuanListResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }

        /// <summary>
        /// 团购开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 团购结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime ShowBeginTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public DateTime ShowEndTime { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public TuanType Type { get; set; }
        /// <summary>
        /// 分类Id
        /// </summary>
        public long CategoryId { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 大图
        /// </summary>
        public string BigImage { get; set; }
        /// <summary>
        /// 小图
        /// </summary>
        public string SmallImage { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType ShelfStatus { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }
    }
}