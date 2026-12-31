using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 提货券 猫管家接口
    /// </summary>
    public class DeliveryCouponApiController : BaseApiController
    {

        /// <summary>
        /// 扫一扫 获取自提订单数据
        /// </summary>
        /// <param name="sVCode"></param>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpGet]
        public Result VerifyQuery(string sVCode,long mallId,long shopId)
        {
            var result = new Result<VerifyQueryResponse>();
            try
            {
                if (CurrentCMSUser == null) {
                    throw new Exception("当前需要登录");
                }
                result.Data = DeliveryCouponBusiness.GetInstance.GetPickUpData(sVCode, mallId, shopId);
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliveryCouponVerify)]
        [HttpPost]
        public Result Verify(VerifyCouponRequest request)
        {
            var result = new Result<List<OrderDetailMv>>();
            long userId = 0;
            string userName = "";
            try
            {
                userId = this.CurrentCMSUser.ID;
                userName = this.CurrentCMSUser.Name;
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = "用户信息没有获取到";
                return result;
            }

            DeliveryCouponVerify model = new DeliveryCouponVerify()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                OrderNo = "",
                SVCode = request.SVCode,
                VerifyProducts=request.VerifyProducts
            };
            CMSUserSModel user = new CMSUserSModel() { ID = userId, Name = userName };
            var res = DeliveryCouponBusiness.GetInstance.Verify(model, user);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                result.Exception = res.Exception;
                return result;
            }
            result.Data = res.Data;

            return result;

        }
    }
}
