using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Business;
using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.Code;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.WebApi.Controllers;
using Mc.Coupon.Weixin.WebApi.Service.V1;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebApi.Area.V1.Controllers
{
    /// <summary>
    /// 券规则
    /// </summary>
    [RoutePrefix("Coupon/Query/V1")]
    public class StockController : BaseController
    {
        #region 获取支付签名
        [HttpGet]
        [Route("GetWxCouponPaySign")]
        public async Task<APIResponse<string>> GetWxCouponPaySign(long mallId)
        {
            return await CommpnBusiness.GetPaySign(mallId);
        }
        #endregion
    }
}
