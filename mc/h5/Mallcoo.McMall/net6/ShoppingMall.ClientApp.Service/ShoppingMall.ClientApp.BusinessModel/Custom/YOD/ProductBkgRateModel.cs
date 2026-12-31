using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom.YOD
{
    /// <summary>
    /// 商品佣金比例信息
    /// </summary>
    public class ProductBkgRateModel
    {
        /// <summary>
        /// 平台比例
        /// </summary>
        public PlateformRateModel PlateformRateModel { get; set; }

        /// <summary>
        /// 商品佣金相关
        /// </summary>
        public List<SkuBkgRateModel> SkuRateList { get; set; }

        /// <summary>
        /// 分享人Id
        /// </summary>
        public long SharerID { get; set; }
   
        /// <summary>
        /// 分享人类型
        /// </summary>
        public int SharerType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ProductBkgRateModel() {
            PlateformRateModel = new PlateformRateModel();
            SkuRateList = new List<SkuBkgRateModel>();
        }
    }

    /// <summary>
    /// 商品佣金相关
    /// </summary>
    public class SkuBkgRateModel {
        /// <summary>
        /// 商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 分销商品ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 商品单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 批次ID
        /// </summary>
        public long StockItemID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }


        #region 经销商

        /// <summary>
        /// 经销商ID
        ///</summary>
        public long AgentID { get; set; }

        /// <summary>
        /// 经销商商户ID
        /// </summary>
        public long ShopID { get; set; }
        #endregion

        #region 当前分销员

        /// <summary>
        /// 佣金比例
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        public long PayID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        public long UserID { get; set; }

        #endregion

        #region 上级分销
        /// <summary>
        /// 佣金比例
        /// </summary>
        public decimal SuperiorBkgeRate { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        public long SuperiorPayID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        public long SuperiorUserID { get; set; }

        #endregion


        /// <summary>
        /// 分享人用户ID
        /// </summary>
        public long SharerID { get; set; }

        /// <summary>
        /// 分享人用户类型: 1-注册用户 | 2-分销员 | 3-经销商 | 4-厂商 | 5-平台
        /// </summary>
        public int SharerType { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal Amount { get; set; }

    }
}
