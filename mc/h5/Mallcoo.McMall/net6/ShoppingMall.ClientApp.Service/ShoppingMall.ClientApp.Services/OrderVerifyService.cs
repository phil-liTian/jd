using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Service;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ThirdParty.Service.Impl.MpAuthService;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Services
{
    /// <summary>
    /// 订单核销相关
    /// </summary>
    public class OrderVerifyService
    {
        #region GetInstance

        private static Lazy<OrderVerifyService> _instance = new Lazy<OrderVerifyService>(() => new OrderVerifyService());
        public static OrderVerifyService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        private readonly string Auth_DeliveryCouponDetail = "DeliveryCouponDetail";
        private readonly string Auth_DeliveryCouponVerify = "DeliveryCouponVerify";

        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel<VerifyQueryModel>> VerifyQuery(GetPickUpOrderInfoRequest request, long uid)
        {
            var res = new ResponseModel<VerifyQueryModel>();
            //校验 用户的 权限
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取用户信息失败";
                return res;
            }
            string mobile = user.Mobile;
            var checkRes = await MpAuthHttpClient.GetInstance.CheckHasPermissionAsync(new ThirdParty.Service.Impl.MpAuthService.Request.CheckHasPermissionRequest
            {
                Mobile = mobile,
                PermissionName = Auth_DeliveryCouponDetail
            });

            if (checkRes == null || !checkRes.HasPermission || checkRes.CmsUserDTO == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "当前用户无权限";
                return res;
            }
            var result = await ShoppingMall.Service.Client.APIClient.GetInstance.VerifyQueryAsync(request);
            return ModelConverter.ConvertObject<ContractModel.ResponseModel<VerifyQueryModel>, ResponseModel<VerifyQueryModel>>(result);
        }


        /// <summary>
        /// 自提码验证
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel<List<OrderPickUpResult>>> VerifyAsync(PickUpOrderVerifyRequest request, long uid)
        {
            var res = new ResponseModel<List<OrderPickUpResult>>();
            //校验 用户的 权限
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取用户信息失败";
                return res;
            }
            string mobile = user.Mobile;
            var checkRes = await MpAuthHttpClient.GetInstance.CheckHasPermissionAsync(new ThirdParty.Service.Impl.MpAuthService.Request.CheckHasPermissionRequest
            {
                Mobile = mobile,
                PermissionName = Auth_DeliveryCouponVerify
            });

            if (checkRes == null || !checkRes.HasPermission || checkRes.CmsUserDTO == null)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "当前用户无权限";
                return res;
            }
            request.Operator = checkRes.CmsUserDTO.Name;
            request.OperatorID = checkRes.CmsUserDTO.ID;
            var result = await ShoppingMall.Service.Client.APIClient.GetInstance.VerifyAsync(request);
            return ModelConverter.ConvertObject<ContractModel.ResponseModel<List<OrderPickUpResult>>, ResponseModel<List<OrderPickUpResult>>>(result);
        }

    }
}
