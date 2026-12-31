using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    public class BindCarController : BaseApiController
    {
        /// <summary>
        /// 删除指定商场指定用户车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BindCarManageInfoResponse> DelBindCarInfo(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.DelBindCarInfo(request.MallID, UID, request.PlateNo);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarAuthInfo(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarAuthInfo(request.MallID, UID, request.PlateNo, request.OpenId, request.auth, request.isWXApp, request.wxappID);
            return result;
        }

        /// <summary>
        /// 获取绑车管理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarManageInfo(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarManageInfo(request.MallID, request.ParkID, UID, request.OpenId);
            return result;
        }

        /// <summary>
        /// 获取车场配置和绑车信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarCondition(BindCarRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarCondition(request.MallID, request.UID);
            return result;
        }

        /// <summary>
        /// 获取绑车信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarInfo(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarInfo(request.MallID, UID);
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<BindCarManageInfoResponse> GetBindCarInfo_min(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarInfo_min(request.MallID, UID);
            return result;
        }


        /// <summary>
        /// 获取绑车管理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarManageInfoV3(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarManageInfoV3(request.MallID, request.ParkID, UID, request.OpenId, request.isWXApp, request.isConvOpenId
                , request.subOpenId);
            return result;
        }


        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarWeixin(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarWeixin(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, request.needQueryState, request.isWXApp, request.isConvOpenId
                , request.subOpenId);
            return result;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarManageInfoResponse> GetBindCarWeixinPoint(BindCarManageInfoRequest request)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarWeixinPoint(request.MallID, request.ParkID, UID, request.OpenId, request.PlateNo, request.needQueryState, request.isWXApp, request.wxappID);
            return result;
        }

        /// <summary>
        /// 获取绑定车牌集合（商场，用户下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetBindCarResponse> BindCarList(GetBindCarRequest request)
        {
            GetBindCarResponse result = new GetBindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindCarList(request.MallID, UID);
            return result;
        }

        /// <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetUserAuthInfoResponse> GetUserDeductionTypes(GetUserAuthInfoRequest request)
        {
            GetUserAuthInfoResponse result = new GetUserAuthInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetUserDeductionTypes(request.MallID, UID);
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypes(OfflineDeductionTypesRequest request)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetOfflineDeductionTypes(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下） 优惠2.0
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<OfflineDeductionTypesResponse> GetOfflineOrderRecordV3(OfflineDeductionTypesRequest request)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetOfflineOrderRecordV3(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<OfflineDeductionTypesResponse> GetOfflineOrderRecord(OfflineDeductionTypesRequest request)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetOfflineOrderRecord(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypesByMallID(OfflineDeductionTypesRequest request)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetOfflineDeductionTypesByMallID(request.MallID);
            return result;
        }


        /// <summary>
        /// 绑车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarResponse> BindCarV3(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindCarV3(request.MallID, request.PlateNo, UID, request.OpenId, request.AuthApplyId, request.CarInputType);
            return result;
        }

        /// <summary>
        /// 绑车 (客户端调用，传UID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindCarResponse> BindCarByUID(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindCarV3(request.MallID, request.PlateNo, request.UID, request.OpenId);
            return result;
        }

        /// <summary>
        /// 绑车 已废弃 使用BindCarV3
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindCarResponse> BindCar(BindCarRequest request)
        {
            BindCarResponse result = new BindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindCar(request.MallID, request.ParkID, request.PlateNo, UID, request.OpenId);
            return result;
        }

        /// <summary>
        /// 绑用户权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindUserAuthInfoResponse> BindUserDeductionTypes(BindUserAuthInfoRequest request)
        {
            BindUserAuthInfoResponse result = new BindUserAuthInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindUserDeductionTypes(request.MallID, UID, request.AllowDeductionTypes);
            return result;
        }

        /// <summary>
        /// 绑用户权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<BindUserAuthInfoResponse> BindUserDeductionTypesV3(BindUserAuthInfoRequest request)
        {
            BindUserAuthInfoResponse result = new BindUserAuthInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.BindUserDeductionTypesV3(request.MallID, UID, request.AllowDeductionTypes);
            return result;
        }

        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<UnBindCarResponse> UnBindCar(UnBindCarRequest request)
        {
            UnBindCarResponse result = new UnBindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.UnBindCar(request.MallID, UID, request.PlateNo, request.carInputType);
            return result;
        }

        /// <summary>
        /// 招行车主平台解绑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<UnBindCarResponse> UnBindCarCMB(UnBindCarRequest request)
        {
            UnBindCarResponse result = new UnBindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.UnBindCarCMB(request.MallID, UID, request.PlateNo);
            return result;
        }

        /// <summary>
        /// 获取绑定相关配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetBindCarSettingResponse> GetBindCarSetting(GetBindCarSettingRequest request)
        {
            GetBindCarSettingResponse result = new GetBindCarSettingResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetBindCarSetting(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取商场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<ParkAuthConfigResponse> GetAuthConfig_min(ParkAuthConfigRequest request)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetAuthConfig_min(request.MallID);
            return result;
        }

        /// <summary>
        /// 获取商场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<ParkAuthConfigResponse> GetAuthConfig(ParkAuthConfigRequest request)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetAuthConfig(request.MallID);
            return result;
        }
        /// <summary>
        /// 获取车场高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<ParkAuthConfigResponse> GetParkAuthConfig(ParkAuthConfigRequest request)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetParkAuthConfig(request.MallID, request.ParkID);
            return result;
        }

        /// <summary>
        /// 获取车场首页车辆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetCarListResponse> GetCarList(GetCarListRequest request)
        {
            GetCarListResponse result = new GetCarListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetCarList(request.MallID, request.UID, request.ParkID);
            return result;
        }

        /// <summary>
        /// 通过车牌号查询会员信息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserInfoByPlateNoResponse> GetUserInfoByPlateNo(GetUserInfoByPlateNoRequest request)
        {
            GetUserInfoByPlateNoResponse res = new GetUserInfoByPlateNoResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await bindCarService.GetUserInfoByPlateNo(request.MallID, request.PlateNo);

            return res;
        }


        /// <summary>
        /// 获取招商银行 --- 签订支付协议（未安装招行APP）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="noticeUrl"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<GetCMBNetPaymentResponse> GetCMBNetPayment(GetCMBNetPaymentRequest request)
        {
            GetCMBNetPaymentResponse res = new GetCMBNetPaymentResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await bindCarService.GetCMBNetPayment(request.MallID, request.UID, request.ReturnUrl, request.NoticeUrl, request.NoticePara);

            return res;

        }

        /// <summary>
        /// 招行回调函数
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> GetCMBNetPayment_CallBack(GetCMBNetPaymentCallBackRequest request)
        {
            CMBCarService service = new CMBCarService();
            PostCMBBindRequest postRequest = new PostCMBBindRequest();
            if (request != null && request.MallID > 0 && request.UID > 0)
            {
                postRequest.MallID = request.MallID;
                postRequest.UID = request.UID;
                postRequest.PlateNo = request.PlateNo;
                var res = await service.PostCMBBind(postRequest);
            }
            return "OK";
        }

        /// <summary>
        /// 招行取消回调函数
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> GetCMBCancel_CallBack(GetCMBNetPaymentCallBackRequest request)
        {
            CMBCarService service = new CMBCarService();
            CMBBindInfoRequest postRequest = new CMBBindInfoRequest();
            if (request != null && !string.IsNullOrWhiteSpace(request.PlateNo))
            {
                long MallID = 0;
                long UID = 0;
                var MallIDUID = request.PlateNo.Replace("CMB", "");
                long.TryParse(MallIDUID.Substring(0, 5), out MallID);
                long.TryParse(MallIDUID.Substring(5), out UID);
                if (MallID == 0 || UID == 0)
                {
                    return "ok";
                }
                postRequest.MallID = MallID;
                postRequest.UID = UID;
                var res = await service.DelCMBBind(postRequest);
            }
            return "OK";
        }

        /// <summary>
        /// 招行回调内容
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> GetCMBCallBack(GetCMBNetPaymentCallBackRequest request)
        {
            CMBCarService service = new CMBCarService();
            if (request != null)
            {
                await service.AddCMBLogInfo(request.PlateNo);
            }
            return "OK";
        }

        [HttpPost]
        public async Task<GetCMBCancelPaymentResponse> GetCMBCancelPayment(GetCMBCancelPaymentRequest request)
        {
            GetCMBCancelPaymentResponse res = new GetCMBCancelPaymentResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await bindCarService.GetCMBCancelPayment(request.MallID, request.UID);

            return res;

        }

        #region 京东车主

        [CheckUserToken(false)]
        [HttpPost]

        public async Task<GetJDPayNetPaymentResponse> GetJDNetPayment(GetJDPayNetPaymentRequest request)
        {
            GetJDPayNetPaymentResponse res = new GetJDPayNetPaymentResponse();
            if (request == null || (request.UID == 0 && UID == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if(request.UID == 0)
            {
                request.UID = UID;
            }
            if (string.IsNullOrWhiteSpace(request.NoticePara))
            {
                request.NoticePara = $"{request.MallID}|{request.UID}|";
            }
            res = await bindCarService.GetJDNetPayment(request.MallID, request.UID, request.ReturnUrl, request.NoticeUrl, request.NoticePara);

            return res;
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<string> JDNetPaymentCallBack(JDNetPaymentCallBackRequest request)
        {
            JDPayCarService service = new JDPayCarService();
            if (request == null)
            {
                return "";
            }
            await service.JDPaymentCallBack(request);
            return "success";
        }

        [HttpPost]
        [CheckUserToken(false)]
        public async Task<string> GetJDNetPayment_CallBack(GetJDPayNetPaymentCallBackRequest request)
        {
            JDPayCarService service = new JDPayCarService();
            PostJDPayBindRequest postRequest = new PostJDPayBindRequest();
            if (request != null && request.MallID > 0 && request.UID > 0)
            {
                postRequest.MallID = request.MallID;
                postRequest.UID = request.UID;
                postRequest.OrderId = request.OrderId;
                postRequest.SignId = request.SignId;
                var res = await service.PostJDPayBind(postRequest);
            }
            return "success";
        }

        [CheckUserToken(false)]
        [HttpPost]
        public async Task<GetJDPayCancelPaymentResponse> GetJDPayCancelPayment(GetJDPayCancelPaymentRequest request)
        {
            GetJDPayCancelPaymentResponse res = new GetJDPayCancelPaymentResponse();
            if (request == null || (request.UID == 0 && UID == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            res = await bindCarService.GetJDPayCancelPayment(request.MallID, request.UID);

            return res;

        }

        [CheckUserToken(false)]
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> GetJDPayPaymentStatues(GetJDPayCancelPaymentRequest request)
        {
            Service.ContractModel.ResponseModel<string> res = new Service.ContractModel.ResponseModel<string>();
            if (request == null || (request.UID == 0 && UID == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            res = await bindCarService.GetJDPayPaymentStatues(request.MallID, request.UID, request.outTradeNo);

            return res;

        }


        #endregion

        /// <summary>
        /// 获取微信支付分路径
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<string> GetWXPayPointPath(ParkAuthConfigRequest request)
        {
            if (request == null)
            {
                return "";
            }

            var result = await bindCarService.GetWXPayPointPath(request.MallID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<WXPointEnterCBResponse> WXPointEnterCB(WXPointEnterCBRequest request)
        {
            WXPointEnterCBResponse res = new WXPointEnterCBResponse()
            {
                code = "SUCCESS",
                message = "成功"
            };
            if (request == null)
            {
                return res;
            }
            await bindCarService.WXPointEnterCB(request);
            return res;
        }

        #region 交投 绑车接口

        /// <summary>
        /// 获取绑车管理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CustomBindCarManageInfoResponse> GetCustomBindCarManageInfo(BindCarManageInfoRequest request)
        {
            CustomBindCarManageInfoResponse result = new CustomBindCarManageInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.GetCustomBindCarManageInfo(request.MallID, request.ParkID, UID, request.OpenId, request.isWXApp, request.isConvOpenId
                , request.subOpenId);
            return result;
        }


        /// <summary>
        /// 绑车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<CustomBindCarResponse> CustomBindCar(CustomBindCarRequest request)
        {
            CustomBindCarResponse result = new CustomBindCarResponse();
            if (request == null || string.IsNullOrWhiteSpace(request.PlateNo) || string.IsNullOrWhiteSpace(request.PlateNoColor)
                || string.IsNullOrWhiteSpace(request.PowerType) || string.IsNullOrWhiteSpace(request.Ownership))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.CustomBindCar(request.MallID, request.PlateNo, UID, request.PlateNoColor, request.PowerType, request.Ownership, request.ETCStatus);
            return result;
        }

        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<UnBindCarResponse> CustomUnBindCar(UnBindCarRequest request)
        {
            UnBindCarResponse result = new UnBindCarResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bindCarService.CustomUnBindCar(request.MallID, UID, request.PlateNo);
            return result;
        }

        #endregion

    }
}