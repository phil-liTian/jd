using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取商品标签活动出参
    /// </summary>
    public class GetProductLabelModel
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        public string LabelName { get; set; }

        /// <summary>
        /// 选择的标签图标
        /// </summary>
        public string LabelPhoto { get; set; }


        /// <summary>
        /// 展示开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 展示结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 状态名称
        /// </summary>
        public string StatusName { get; set; }
    }
}
