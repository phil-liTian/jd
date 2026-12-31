using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ShopProductModel
    {

        /// <summary>
        /// 商品实体
        /// </summary>
        public Product ProductEntity { get; set; }

        /// <summary>
        /// 商品属性
        /// </summary>
        public List<ProductProperty> PropertyList { get; set; }

        /// <summary>
        /// 商品属性值
        /// </summary>
        public List<ProductPropertyValue> ValueList { get; set; }

        /// <summary>
        /// 商品规格
        /// </summary>
        public List<ProductSpec> Spec { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public List<ProductSpecExpenses> SpecExpenses { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public List<Photo> Photo { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public ProductDesc Desc { get; set; }

        /// <summary>
        /// 规格与计费方式
        /// </summary>
        public List<SpecAndExpenses> SpecAndExpenses { get; set; }

        /// <summary>
        /// 商品与分类关系
        /// </summary>
        public ProductCategoryMap ProductCategoryMapEntity { get; set; }

        public ShopProductModel()
        {

            ProductEntity = new Product();
            PropertyList = new List<ProductProperty>();
            ValueList = new List<ProductPropertyValue>();
            Spec = new List<ProductSpec>();
            SpecExpenses = new List<ProductSpecExpenses>();
            Photo = new List<Photo>();
            Desc = new ProductDesc();
            SpecAndExpenses = new List<SpecAndExpenses>();

        }

    }
}
