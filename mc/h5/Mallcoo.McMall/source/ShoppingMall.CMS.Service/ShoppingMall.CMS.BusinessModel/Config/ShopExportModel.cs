using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户导出DTO
    /// </summary>
    public class ShopExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 商户禁启用状态
        /// </summary>
        public bool IsShowOnShopList { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int ShowOnShopListSortNum { get; set; }

        /// <summary>
        /// 是否消费积分
        /// </summary>
        public bool IsConsume { get; set; }

        /// <summary>
        /// 商场审核退款
        /// </summary>
        public bool CanApproveReturn { get; set; }

        /// <summary>
        /// 是否配置了分账比例
        /// </summary>
        public bool IsRebateConfiged { get; set; }

        #region 需要冗余的字段

        /// <summary>
        /// 商户的商品列表URl
        /// </summary>
        public string ProductListUrl { get; set; }

        /// <summary>
        /// 已上架商品数量
        /// </summary>
        public long OnSaleProductCount { get; set; }

        /// <summary>
        /// 全部商品数量
        /// </summary>
        public long AllProductCount { get; set; }

        #endregion
    }
}
