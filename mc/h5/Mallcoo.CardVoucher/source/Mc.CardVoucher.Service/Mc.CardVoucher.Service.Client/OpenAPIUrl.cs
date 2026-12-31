using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.Client
{
    /// <summary>
    /// 接口路径【开放平台接口专用】
    /// </summary>
    internal class OpenAPIUrl
    {
        /// <summary>
        /// 获取券模板与对应投放库存信息接口【第三方平台专用】
        /// </summary>
        internal const string GetPutInCouponRuleManage = "OpenAPI/GetPutInCouponRuleManage";

        /// <summary>
        /// 多券领取接口【第三方平台专用】
        /// </summary>
        internal const string GetMultiCoupon = "OpenAPI/GetMultiCoupon";

        /// <summary>
        /// 券核销接口【第三方平台专用】
        /// </summary>
        internal const string UseCoupon = "OpenAPI/UseCoupon";

        /// <summary>
        /// 核销撤销接口【第三方平台专用】
        /// </summary>
        internal const string CancelUse = "OpenAPI/CancelUse";

        /// <summary>
        /// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        /// </summary>
        internal const string GetCouponByUserAndShop = "OpenAPI/GetCouponByUserAndShop";

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】
        /// </summary>
        internal const string GetCouponByVCode = "OpenAPI/GetCouponByVCode";
    }
}
