using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.RMIS
{
    /// <summary>
    /// 昂捷接口url
    /// </summary>
    public static class RMISApiUrl
    {

        /// <summary>
        /// 获取商品基础信息
        /// </summary>
        public const string GET_PrdBaseInfo = "GetProductInfo";

        /// <summary>
        /// 获取门店商品sku信息
        /// </summary>
        public const string GET_SKUINFO = "StoreProductSKU";

        /// <summary>
        /// 获取门店商品价格库存
        /// </summary>
        internal const string GET_STORE_PRODUCT_PRICE_AND_STOCK = "StoreProductPriceStock";

        /// <summary>
        /// 查询商品库存信息（实时库存）
        /// </summary>
        internal const string GET_STORE_PRODUCT_TRUE = "StoreProductStock";

        /// <summary>
        /// 增加销售订单
        /// </summary>
        public const string ADD_ORDER = "CreateSalesOrder";

        /// <summary>
        /// 修改销售订单
        /// </summary>
        public const string Update_ORDER = "ModifySalesOrder";

        /// <summary>
        /// 取消销售订单
        /// </summary>
        public const string CANCEL_ORDER = "ReturnSalesOrder";

        /// <summary>
        /// 增加销售退单
        /// </summary>
        public const string ADD_RETURN_ORDER = "AddReturnSalesOrder";

        /// <summary>
        /// 销售出库
        /// </summary>
        public const string ADD_PRODUCT_OUT_STORE = "SalesOrderOut";

        /// <summary>
        /// 退货入库确认
        /// </summary>
        public const string RETURN_PRODUCT_IN_STORE_CONFIRM = "SalesOrderEntry";

        /// <summary>
        /// 出库/退货入库确认
        /// </summary>
        public const string PRODUCT_STORE_ENTRY_OR_OUT = "SalesOrderEntryOrOut";

        /// <summary>
        /// 获取订单状态
        /// </summary>
        public const string GET_SALES_ORDER_STATUS = "GetSalesOrderStatus";
    }
}
