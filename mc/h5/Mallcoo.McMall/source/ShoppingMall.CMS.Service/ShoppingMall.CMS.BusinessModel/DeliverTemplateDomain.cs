using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DeliverTemplateDomain
    {
        public List<DeliverTemplate> DeliverTemplates { get; set; }

        public int Count { get; set; }

        public string Page { get; set; }

        public long MallId { get; set; }

        public long ShopId { get; set; }

        public DeliverTemplateDomain()
        {
            this.DeliverTemplates = new List<DeliverTemplate>();
        }
    }

    public class DeliverTemplateByTierTypeModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 运费名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 运送方式
        /// </summary>
        public List<TransportFormType> TransportFormTypeList { get; set; }
    }

    public class DeliverTemplateBySourceType
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 运费名称
        /// </summary>
        public string Name { get; set; }
    }
}
