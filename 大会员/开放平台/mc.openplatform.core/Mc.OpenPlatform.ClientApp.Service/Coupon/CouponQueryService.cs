using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Coupon
{
    /// <summary>
    /// 券查询
    /// </summary>
    public class CouponQueryService
    {
        #region GetInstance
        private static readonly Lazy<CouponQueryService> _lazy = new Lazy<CouponQueryService>(() => { return new CouponQueryService(); });
        public static CouponQueryService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private CouponQueryService() { }
        #endregion

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        #region 获取用户可用券列表的几种方式

        #region 通过crm会员ID查询用户所有券列表(分页)
        /// <summary>
        /// 通过crm会员ID查询用户所有券列表(分页)
        /// </summary>
        /// <param name="param"></param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<GetPageByMemberIDModel>> GetPageByMemberID(GetPageByMemberIDParam param, CheckAPIAuthority basicInfo)
        {
            APIResponse<GetPageByMemberIDModel> response = new APIResponse<GetPageByMemberIDModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 获取其对应的用户信息
            var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() { new ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = basicInfo.MallID, ParaType = 4, ParaValue = param.MemberID, RefID = param.MemberID } } });
            if (checkUser.Code != 1)
            {
                response.Code = checkUser.Code;
                response.Message = checkUser.Message;
                return response;
            }
            if (checkUser.Data == null || checkUser.Data.UserBatchDic == null || !checkUser.Data.UserBatchDic.ContainsKey(param.MemberID)
                || checkUser.Data.UserBatchDic[param.MemberID] == null)
            {
                response.Code = (int)ClientCode.UserIsNull;
                response.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                return response;
            }
            var userID = checkUser.Data.UserBatchDic[param.MemberID].UserID;
            #endregion

            #region 调用卡券接口获取相关信息并拼接结果集
            var couponResult = await GetPageBy_OutList(param.CouponType, basicInfo.MallID, userID, param.MinID, param.UseState, param.PageSize);
            if (couponResult.Code != (int)ClientCode.Success)
            {
                response.Code = couponResult.Code;
                response.Message = couponResult.Message;
                return response;
            }
            response.Data = new GetPageByMemberIDModel
            {
                Count = couponResult.Data.Item2,
                CouponInfoList = couponResult.Data.Item1
            };
            #endregion

            return response;
        }
        #endregion

        #region 通过OpenUserID查询用户所有券列表（分页）
        /// <summary>
        /// 通过OpenUserID查询用户所有券列表(分页)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetPageByOpenUIDModel>> GetPageByOpenUID(GetPageByOpenUIDParam param, CheckAPIAuthority basicInfo)
        {
            APIResponse<GetPageByOpenUIDModel> response = new APIResponse<GetPageByOpenUIDModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region OpenUserID转换成UserID
            long userID = 0;
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou != null)
            {
                userID = ou.UserID;
            }
            #endregion

            #region 调用卡券接口获取相关信息并拼接结果集
            var couponResult = await GetPageBy_OutList(param.CouponType, basicInfo.MallID, userID, param.MinID, param.UseState, param.PageSize);
            if (couponResult.Code != (int)ClientCode.Success)
            {
                response.Code = couponResult.Code;
                response.Message = couponResult.Message;
                return response;
            }
            response.Data = new GetPageByOpenUIDModel
            {
                Count = couponResult.Data.Item2,
                CouponInfoList = couponResult.Data.Item1
            };
            #endregion

            return response;
        }
        #endregion

        #region 调用卡券接口获取相关信息并返回
        /// <summary>
        /// 调用卡券接口获取相关信息并返回
        /// 【GetPageByOpenUID】、【GetPageByMemberID】专用
        /// </summary>
        /// <param name="couponType">卡券类别</param>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="minID">最小券ID</param>
        /// <param name="useState">券使用状态</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns></returns>
        private async Task<APIResponse<Tuple<List<GetPageBy_Out>, long>>> GetPageBy_OutList(int couponType, long mid, long uid, long minID, int useState, int pageSize)
        {
            APIResponse<Tuple<List<GetPageBy_Out>, long>> response = new APIResponse<Tuple<List<GetPageBy_Out>, long>>();
            response.Code = (int)ClientCode.Success;
            response.Message = ClientCode.Success.Description();
            #region 调用卡券接口获取相关信息
            var couponRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CouponPageByUIDParam()
            {
                CardVoucherType = (Mc.CouponCenter.Enum.CardVoucherType)couponType,
                MallID = mid,
                MinID = minID,
                PageSize = pageSize,
                UseCouponState = (Mc.CouponCenter.Enum.UseCouponState)useState,
                UserID = uid
            };
            var couponResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponPageByUID_OP(couponRequest);
            if (couponResponse.Code != Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success || couponResponse.Data == null)
            {
                response.Code = (int)couponResponse.Code;
                response.Message = couponResponse.Message;
                return response;
            }
            #endregion

            #region 拼接结果集
            List<GetPageBy_Out> list = new List<GetPageBy_Out>();
            var count = couponResponse.Data.Count;
            foreach (var item in couponResponse.Data.CouponPageByUIDList)
            {
                list.Add(new GetPageBy_Out()
                {
                    CouponID = item.CouponID,
                    VCode = item.VCode,
                    CouponRuleNo = item.CouponRuleNo,
                    CouponType = (int)item.Type,
                    Deductible = item.Deductible,
                    DiscountAmount = item.DiscountAmount,
                    EnableTime = item.EnableTime,
                    ExchangeInfo = item.ExchangeInfo,
                    InsteadMoney = item.InsteadMoney,
                    InsteadTime = item.InsteadTime,
                    Name = item.Name,
                    OverdueTime = item.OverdueTime,
                    ReduceMoney = item.ReduceMoney,
                    Subtitle = item.Subtitle,
                    UseState = (int)item.UseState,
                    YouHuiInfo = item.YouHuiInfo
                });
            }
            #endregion

            response.Data = new Tuple<List<GetPageBy_Out>, long>(list, count);
            return response;
        }
        #endregion

        #endregion

        #region 通过券码获取该券的详细信息
        /// <summary>
        /// 通过券码获取该券的详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<GetByVCodeModel>> GetByVCode(GetByVCodeParam param, CheckAPIAuthority basicInfo)
        {
            APIResponse<GetByVCodeModel> response = new APIResponse<GetByVCodeModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 调用卡券接口获取相关信息
            var couponRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CouponByIDOrVCodeParam()
            {
                MallID = basicInfo.MallID,
                VCode = param.VCode
            };
            var couponResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCode_OP(couponRequest);
            if (couponResponse.Code != Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success || couponResponse.Data == null)
            {
                response.Code = (int)couponResponse.Code;
                response.Message = couponResponse.Message;
                return response;
            }
            #endregion

            #region 拼接结果集
            var item = couponResponse.Data;
            response.Data = new GetByVCodeModel()
            {
                ConsumerHotline = item.ConsumerHotline,
                CouponID = item.CouponID,
                CouponRuleNo = item.CouponRuleNo,
                CouponType = (int)item.Type,
                Deductible = item.Deductible,
                Desc = item.Desc,
                DiscountAmount = item.DiscountAmount,
                EnableTime = item.EnableTime,
                ExchangeInfo = item.ExchangeInfo,
                InsteadMoney = item.InsteadMoney,
                InsteadTime = item.InsteadTime,
                IsPwdForVerify = item.IsPwdForVerify,
                Name = item.Name,
                OperationTips = item.OperationTips,
                OverdueTime = item.OverdueTime,
                PartTimeList = item.PartTimeList,
                ReduceMoney = item.ReduceMoney,
                ShowType = (int)item.ShowType,
                SubTitle = item.Subtitle,
                UseDesc = item.UseDesc,
                UseState = (int)item.UseState,
                VCode = item.VCode,
                Verification = (int)item.Verification,
                YouHuiInfo = item.YouHuiInfo,
                Subsidy = item.Subsidy,
                SingleCosts = item.SingleCosts
            };

            if (item.UseState == CouponCenter.Enum.UseCouponState.Used)
            {
                response.Data.UseTime = item.OperatorTime;
            }
            if (item.DPTList != null && item.DPTList.Any())
            {
                response.Data.DPTList = item.DPTList.Select(x => ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.DailyPartTime
                    , Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon.DailyPartTime>(x)).ToList();
            }
            if (item.JoinShopList != null && item.JoinShopList.Any())
            {
                response.Data.JoinShopList = item.JoinShopList.Select(x => ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinShop
                    , ContractModel.DTO.API.V4.Coupon.JoinShop>(x)).ToList();
            }
            if (item.JoinMallList != null && item.JoinMallList.Any())
            {
                response.Data.JoinMallList = item.JoinMallList.Select(x => ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinMall
                    , ContractModel.DTO.API.V4.Coupon.JoinMall>(x)).ToList();
            }
            #endregion
            return response;
        }
        #endregion
    }
}
