using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers.Api
{

    /// <summary>
    /// 开票相关
    /// </summary>
    [AllowCrossSiteJsonApi]
    [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
    public class InvoiceApiController : BasicApiController
    {

        /// <summary>
        /// 商户支付账号
        /// </summary>
        private ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();



        /// <summary>
        /// 查询商户手续费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopChargeInfoQueryResult>> ShopChargeInfoQuery(ShopChargeInfoRequest request)
        {
            PayResponse<ShopChargeInfoQueryResult> result = new PayResponse<ShopChargeInfoQueryResult>();

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }

            //根据商户ID获取商场支付账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                result.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                return result;
            }
            if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
            {
                result.Code = (int)ResponseCode.MallIdError;
                result.Message = ResponseCode.MallIdError.Description();
                return result;
            }

            request.MallId = Identity.MallID;
            request.ShopId = Identity.ShopID;
            request.MchId = shopAccount.ID;

            return await Mc.PayCenter.Client.PayService.Instance.ShopChargeInfoQueryAsync(request);
        }


        /// <summary>
        /// 申请开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CreateInvoiceOrderResult>> ApplyInvoiceOrder(CreateInvoiceOrderRequest request)
        {

            PayResponse<CreateInvoiceOrderResult> result = new PayResponse<CreateInvoiceOrderResult>();

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }

            //根据商户ID获取商场支付账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                result.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                return result;
            }
            if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
            {
                result.Code = (int)ResponseCode.MallIdError;
                result.Message = ResponseCode.MallIdError.Description();
                return result;
            }

            request.MallId = Identity.MallID;
            request.ShopId = Identity.ShopID;
            request.MchId = shopAccount.ID;
            return await Mc.PayCenter.Client.PayService.Instance.CreateInvoiceOrderAsync(request);

        }


        /// <summary>
        /// 验证身份
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool ValidateIdentity(out ResponseCode code)
        {
            code = ResponseCode.Success;
            //验证是否登录
            if (Identity == null || Identity.CMSUser == null)
            {
                code = ResponseCode.MallStewardIsNotLogin;
                return false;
            }
            if (Identity.CMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || Identity.ShopID <= 0)
            {
                code = ResponseCode.OnlyAllowShopUse;
                return false;
            }
            return true;
        }
    }
}