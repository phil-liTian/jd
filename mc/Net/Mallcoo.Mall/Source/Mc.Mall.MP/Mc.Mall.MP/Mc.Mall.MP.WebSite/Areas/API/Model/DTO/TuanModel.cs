using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;
using Mc.Tuan.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class TuanModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 团购分类
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 团购类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 团购价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        ///团购 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///团购 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///团购 展示开始时间
        /// </summary>
        public DateTime ShowStartTime { get; set; }

        /// <summary>
        ///团购 展示结束时间
        /// </summary>
        public DateTime ShowEndTime { get; set; }

        /// <summary>
        ///最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///状态 1|启用  0| 禁用  -1|删除
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///上下架状态 0|下架  1|上架
        /// </summary>
        public ShelfStatusType ShelfStatus { get; set; }

    }
}