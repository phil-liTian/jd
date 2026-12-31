using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖音API的url
    /// </summary>
    public static class DouDianApiUrl
    {
        /// <summary>
        /// 生成Token API
        /// </summary>
        public const string TOKEN_CREATE_URL = "token/create";

        /// <summary>
        /// 刷新token api
        /// </summary>
        public const string TOKEN_REFRESH_URL = "token/refresh";


        /// <summary>
        /// 订单详情查询
        /// </summary>
        public const string ORDER_ORDER_DETAIL = "order/orderDetail";

        /// <summary>
        /// 批量解密接口
        /// </summary>
        public const string ORDER_BATCHDECRYPT = "order/batchDecrypt";

        /// <summary>
        /// 订单发货接口
        /// </summary>
        public const string ORDER_LOGISTICSADD = "order/logisticsAdd";

        /// <summary>
        /// 提供给商家获取售后单详情信息
        /// </summary>
        public const string AFTERSALE_DETAIL = "afterSale/Detail";
    }
}
