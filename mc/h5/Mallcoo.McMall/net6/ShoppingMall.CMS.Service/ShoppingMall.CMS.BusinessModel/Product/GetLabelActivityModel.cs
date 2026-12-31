using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetLabelActivityModel
    {
        /// <summary>
        /// 标签活动信息
        /// </summary>
        public LabelActuvityModel Activity { get; set; }

        /// <summary>
        /// 活动选择商品Id
        /// </summary>
        public List<ProductForSelectViewModel> ProductList { get; set; }

        public GetLabelActivityModel() {
            Activity = new LabelActuvityModel();
            ProductList = new List<ProductForSelectViewModel>();
        }
    }

    /// <summary>
    /// 活动model
    /// </summary>
    public class LabelActuvityModel {

        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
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
        public string StartTime { get; set; }

        /// <summary>
        /// 展示结束时间
        /// </summary>
        public string EndTime { get; set; }
    }
}
