using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class SaveProductLabelRequest
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 关联标签表ID
        /// </summary>
        public long LabelId { get; set; }

        /// <summary>
        /// 关联标签 图标Id
        /// </summary>
        public long LabelPhotoId { get; set; }

        /// <summary>
        /// 选择商品的Id集合
        /// </summary>
        public List<long> ItemIds { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 展示结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

    }
}
