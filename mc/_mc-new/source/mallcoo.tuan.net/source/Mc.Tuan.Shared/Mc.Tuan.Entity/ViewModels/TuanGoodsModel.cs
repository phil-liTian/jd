using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.ViewModels
{
    public class TuanGoodsModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long TuanID { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 团购类型名称
        /// </summary>
        public string TuanTypeName { get; set; }
        /// <summary>
        /// 团购状态描述
        /// </summary>
        public string TuanStatusDesc { get; set; }

        /// <summary>
        /// 上下架状态描述
        /// </summary>
        public string ShelfStatusDesc { get; set; }

        /// <summary>
        /// 团购价
        /// </summary>
        public decimal TuanPrice { get; set; }

        /// <summary>
        /// 当前库存
        /// </summary>
        public int TuanStock { get; set; }

        /// <summary>
        /// 团购时间
        /// </summary>
        public string TuanTime { get; set; }

        /// <summary>
        /// 是否参与了本次营销活动
        /// </summary>
        public bool IsJoined { get; set; }
    }
}
