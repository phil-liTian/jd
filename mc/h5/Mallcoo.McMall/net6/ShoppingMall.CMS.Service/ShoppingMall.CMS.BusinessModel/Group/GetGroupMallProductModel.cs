using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Group
{
    public class GetGroupMallProductModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID {  get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商铺名称
        /// </summary>
        public string ShopName {  get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

       /// <summary>
       /// 销售价
       /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public long StoreCount {  get; set; }

        /// <summary>
        /// 上下架描述
        /// </summary>
        public string OnSaleStatusDesc {  get; set; }

        /// <summary>
        /// 第一级分类名
        /// </summary>
        public string Category1Name { get; set; }
        /// <summary>
        /// 第二级分类名
        /// </summary>
        public string Category2Name { get; set; }
    }
}
