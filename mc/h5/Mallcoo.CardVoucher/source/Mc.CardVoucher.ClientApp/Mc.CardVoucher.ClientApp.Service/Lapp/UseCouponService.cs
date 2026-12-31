using Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon.Param;
using Mc.CardVoucher.ClientApp.Service.Shared;
using Mc.CardVoucher.ClientCode;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Service.Lapp
{
    /// <summary>
    /// 平台券核销service
    /// </summary>
    public class UseCouponService
    {
        private static MyCouponService myCouponService = new MyCouponService();

        private static MallService mallService = new MallService();

        /// <summary>
        /// 平台券核销-根据券码获取指定券明细信息
        /// </summary>
        /// <param name="userId">当前登录用户ID</param>
        /// <param name="request"></param>
        /// <param name="permissionName">权限名称</param>
        /// <returns></returns>
        public async Task<LappResponse<GetDetailByIDModel>> GetDetailByCodeAndMpUser(long userId, GetDetailByCodeAndMpUserRequest request, string permissionName)
        {
            #region 接口入参校验
            if (request == null || string.IsNullOrWhiteSpace(request.VCode))
            {
                return new LappResponse<GetDetailByIDModel>() { Code = Code.VCodeIsNull, Message = "无效二维码" };
            }
            if (string.IsNullOrWhiteSpace(permissionName))
            {
                return new LappResponse<GetDetailByIDModel>() { Code = Code.DataIsNull, Message = "校验权限为空" };
            }
            #endregion

            //获取对应用户信息
            var getUserResponse = await GetUserById(request.MallID, userId);
            if (getUserResponse.Code != Code.Success)
            {
                return new LappResponse<GetDetailByIDModel>() { Code = getUserResponse.Code, Message = getUserResponse.Message };
            }

            #region 用户对应的后台用户权限校验
            var checkPermissionResponse = await GetCheckPermission(getUserResponse.Data.Mobile, permissionName);
            if (checkPermissionResponse.Code != Code.Success)
            {
                return new LappResponse<GetDetailByIDModel>() { Code = checkPermissionResponse.Code, Message = checkPermissionResponse.Message };
            }
            if (!checkPermissionResponse.Data.HasPermission)
            {
                return new LappResponse<GetDetailByIDModel>() { Code = Code.UseNoPermission, Message = "您无核销权限" };
            }
            #endregion

            //获取对应券详情
            GetDetailByIDParam getDetailRequest = new GetDetailByIDParam()
            {
                MallID = request.MallID,
                VCode = request.VCode
            };
            var getDetailResponse = await myCouponService.GetDetailByID(0, getDetailRequest);
            if (getDetailResponse.Data != null)
            {
                if (getDetailResponse.Data.TypeID == (int)Mc.CardVoucher.Enum.CardVoucherType.EntranceVoucher)
                {
                    return new LappResponse<GetDetailByIDModel>() { Code = Code.ParameterError, Message = "不支持核销入场券" };
                }
            }
            return getDetailResponse;
        }

        /// <summary>
        /// 核销券
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public async Task<LappResponse> UseCoupon(long userId, UseCouponRequest request, string permissionName)
        {
            #region 接口入参校验
            if (request == null || string.IsNullOrWhiteSpace(request.VCode))
            {
                return new LappResponse() { Code = Code.VCodeIsNull, Message = "无效二维码" };
            }
            if (string.IsNullOrWhiteSpace(permissionName))
            {
                return new LappResponse() { Code = Code.DataIsNull, Message = "校验权限为空" };
            }
            #endregion

            //获取对应用户信息
            var getUserResponse = await GetUserById(request.MallID, userId);
            if (getUserResponse.Code != Code.Success)
            {
                return new LappResponse() { Code = getUserResponse.Code, Message = getUserResponse.Message };
            }

            #region 用户对应的后台用户权限校验
            var checkPermissionResponse = await GetCheckPermission(getUserResponse.Data.Mobile, permissionName);
            if (checkPermissionResponse.Code != Code.Success)
            {
                return new LappResponse() { Code = checkPermissionResponse.Code, Message = checkPermissionResponse.Message };
            }
            if (!checkPermissionResponse.Data.HasPermission)
            {
                return new LappResponse() { Code = Code.UseNoPermission, Message = "您无核销权限" };
            }
            var cmsUserDto = checkPermissionResponse.Data.CmsUserDto;
            #endregion

            //调用券核销接口
            return await CallUseCoupon(request, cmsUserDto);
        }


        /// <summary>
        /// 调用核销券接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cmsUserDto"></param>
        /// <returns></returns>
        private async Task<LappResponse> CallUseCoupon(UseCouponRequest request, CMSUserDTO cmsUserDto)
        {
            //调用券核销接口
            var useRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
            {
                MallID = request.MallID,
                IsAllSuccess = false,
                MallName = await mallService.GetMallNameById(request.MallID),
                OperatorID = cmsUserDto.ID,
                OperatorName = cmsUserDto.Name,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Other,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.ClientUser
            };
            //商户用户要传核销商户相关信息
            if (cmsUserDto.IdentityType == 3)
            {
                useRequest.UseShopID = cmsUserDto.ShopIDList.FirstOrDefault();
                useRequest.UseShopName = await mallService.GetShopNameByID(request.MallID, useRequest.UseShopID);
            }
            useRequest.UseInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
            useRequest.UseInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = request.VCode });
            var useResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(useRequest);
            if (useResponse.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new LappResponse() { Code = (Code)useResponse.Code, Message = useResponse.Message };
            }
            if (useResponse.Data == null || useResponse.Data.UseInfoList == null || useResponse.Data.UseInfoList.Count == 0)
            {
                return new LappResponse() { Code = Code.DataError, Message = "核销结果数据为空" };
            }

            //返回这张券的核销结果
            var useOut = useResponse.Data.UseInfoList.First();
            return new LappResponse() { Code = (Code)useOut.Code, Message = useOut.CodeMsg };
        }

        /// <summary>
        /// 根据用户ID获取对应用户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<LappResponse<UserBatchCModel>> GetUserById(long mallId, long userId)
        {
            var getUserBatchRequest = new ClientUser.Service.ContractModel.GetUserBatchRequest()
            {
                GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>()
            };
            getUserBatchRequest.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
            {
                MallID = mallId,
                //1.用户ID
                ParaType = 1,
                ParaValue = userId + "",
                RefID = userId + ""
            });
            var getUserBatchResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(getUserBatchRequest);
            if (getUserBatchResponse.Code != (int)Code.Success)
            {
                return new LappResponse<UserBatchCModel>() { Code = (Code)getUserBatchResponse.Code, Message = getUserBatchResponse.Message };
            }
            if (getUserBatchResponse.Data == null || getUserBatchResponse.Data.UserBatchDic == null || getUserBatchResponse.Data.UserBatchDic.Count == 0)
            {
                return new LappResponse<UserBatchCModel>() { Code = Code.DataEmpty, Message = "未获取到用户信息" };
            }

            return new LappResponse<UserBatchCModel>() { Code = Code.Success, Data = getUserBatchResponse.Data.UserBatchDic.Values.First() };
        }

        /// <summary>
        /// 获取权限检查
        /// </summary>
        /// <param name="mobile"></param>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        private async Task<LappResponse<CheckHasPermissionModel>> GetCheckPermission(string mobile, string permissionName)
        {
            CheckHasPermissionRequest checkPermissionRequest = new CheckHasPermissionRequest()
            {
                mobile = mobile,
                permissionName = permissionName
            };
            var checkPermissionResponse = await MpAuthServiceClient.CheckHasPermission(checkPermissionRequest);
            if (checkPermissionResponse.Code != (int)Code.Success)
            {
                return new LappResponse<CheckHasPermissionModel>() { Code = (Code)checkPermissionResponse.Code, Message = checkPermissionResponse.Message };
            }
            if (checkPermissionResponse.Data == null)
            {
                return new LappResponse<CheckHasPermissionModel>() { Code = Code.DataIsNull, Message = "未获取到对应用户和权限信息" };
            }

            return new LappResponse<CheckHasPermissionModel>() { Code = Code.Success, Data = checkPermissionResponse.Data };
        }
    }
}
