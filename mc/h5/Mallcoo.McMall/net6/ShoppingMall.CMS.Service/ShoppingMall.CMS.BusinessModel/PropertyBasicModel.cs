using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class PropertyBasicModel
    {
        /// <summary>
        /// 基础属性信息
        /// </summary>
        public List<ProductTypePropertyBasic> PropertyList { get; set; }

        /// <summary>
        /// 基础属性值信息
        /// </summary>
        public List<ProductTypePropertyValueBasic> PropertyValueList { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public List<Brand> BrandList { get; set; }

        /// <summary>
        /// 客户端商品分类集合
        /// </summary>
        public List<CustomerCategory> CustomerCategoryList { get; set; }

        /// <summary>
        /// 模版List
        /// </summary>
        public List<DeliverTemplate> DeliverTemplateList { get; set; }

        /// <summary>
        /// 商品与分类关系
        /// </summary>
        public ProductCategoryMap ProductCategoryMapEntity { get; set; }

        public PropertyBasicModel()
        {
            PropertyList = new List<ProductTypePropertyBasic>();
            PropertyValueList = new List<ProductTypePropertyValueBasic>();
            BrandList = new List<Brand>();
            CustomerCategoryList = new List<CustomerCategory>();
            DeliverTemplateList = new List<DeliverTemplate>();
            ProductCategoryMapEntity = new ProductCategoryMap();
        }
    }
}
