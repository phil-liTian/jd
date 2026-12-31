using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Coupon
{
    /// <summary>
    /// 发券service
    /// TODO：之前写在Controller中，挪到Service中，写法太冗余，以后有机会可以优化
    /// </summary>
    public class CouponSendService
    {
        #region GetInstance
        private static Lazy<CouponSendService> _lazy = new Lazy<CouponSendService>(() => { return new CouponSendService(); });
        public static CouponSendService GetInstance => _lazy.Value;
        private CouponSendService() { }
        #endregion

        #region Init
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();
        #endregion

        #region 通过用户ID发券接口

        /// <summary>
        /// 通过用户ID发券接口
        /// </summary>
        /// <param name="param">接口入参</param>
        /// <param name="basicInfo">基础信息</param>
        /// <param name="isV1">是否为V1版本接口（true：是，false：不是）【注：之所以不用版本号来标识，就是不想以后新版本还用此参数】</param>
        /// <returns></returns>
        public async Task<APIResponse<List<SendByOpenUserIDModel>>> SendByOpenUserID(SendByOpenUserIDParam param, CheckAPIAuthority basicInfo, bool isV1)
        {
            var result = new APIResponse<List<SendByOpenUserIDModel>>();
            if (param.UserList == null || param.UserList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }
            //获取基础信息
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }
            var userList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo>();
            Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo userInfo;
            #region OpenUserID转换成UserID
            var paramUserList = new List<GetCoupon_UserInfo>();
            result.Data = new List<SendByOpenUserIDModel>();
            foreach (var item in param.UserList)
            {
                //traceID必须包含AppID（非V1版本）
                if (string.IsNullOrWhiteSpace(item.TraceID) || (!isV1 && !item.TraceID.Contains(basicInfo.AppID)))
                {
                    result.Data.Add(new SendByOpenUserIDModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.TraceIDMustContainAppID,
                        FailReason = ClientCode.TraceIDMustContainAppID.Description(),
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                         OpenUserID = item.OpenUserID
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.OpenUserID))
                {
                    item.OpenUserID = "0";
                }
                else
                {
                    var ou = await oauthService.GetOpenUserByOpenUserID(item.OpenUserID);
                    if (ou == null)
                    {
                        item.OpenUserID = "0";
                    }
                    else
                    {
                        item.OpenUserID = Convert.ToString(ou.UserID);
                    }
                }

                paramUserList.Add(item);
            }
            if (paramUserList.Count == 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = "未找到有效用户";
                return result;
            }

            var param_API_User = new ClientUser.Service.ContractModel.GetUserBatchRequest();
            param_API_User.GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>();

            var userHasIDList = paramUserList.FindAll(x => string.IsNullOrEmpty(x.OpenUserID) != true);
            if (userHasIDList != null && userHasIDList.Count > 0)
            {
                foreach (var item in userHasIDList)
                {
                    param_API_User.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
                    {
                        MallID = basicInfo.MallID,
                        ParaType = 1,
                        ParaValue = item.OpenUserID,
                        RefID = item.TraceID
                    });
                }
            }
            if (param_API_User.GetList.Count > 0)
            {
                var checkUserList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(param_API_User);
                if (checkUserList.Code != 1)
                {
                    result.Code = checkUserList.Code;
                    result.Message = checkUserList.Message;
                    result.Data = null;
                    return result;
                }
                if (checkUserList.Data == null || checkUserList.Data.UserBatchDic == null)
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                    return result;
                }
                foreach (var item in checkUserList.Data.UserBatchDic)
                {
                    userInfo = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo();
                    var data = param.UserList.Where(x => x.TraceID == item.Key).ToList();
                    if (data == null && data.Count < 1)
                    {
                        continue;
                    }
                    userInfo.BussinessID = data[0].BussinessID;
                    userInfo.CardNo = item.Value.CardNo;
                    userInfo.Mobile = item.Value.Mobile;
                    userInfo.NickName = item.Value.NickName;
                    userInfo.PICMID = data[0].PICMID;
                    userInfo.OpenUserID = item.Value != null ? item.Value.UserID.ToString() : "";
                    userInfo.TraceID = data[0].TraceID;
                    userInfo.UserName = data[0].UserName;
                    userList.Add(userInfo);
                }
            }

            #endregion

            var sendParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetMultiCouponParam();
            sendParam.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
            sendParam.MallID = basicInfo.MallID;
            sendParam.UserList = userList;

            #region 调用卡券系统接口领券

            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMultiCoupon_OP(sendParam);
            if (CouponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && CouponResult.Data != null && CouponResult.Data.Count > 0)
            {
                #region UserID转换成OpenUserID

                var resultUserList = new List<SendByOpenUserIDModel>();
                SendByOpenUserIDModel entity;
                foreach (var item in CouponResult.Data)
                {
                    entity = new SendByOpenUserIDModel();
                    if (!string.IsNullOrWhiteSpace(item.OpenUserID) && item.OpenUserID != "0")
                    {
                        var ou = await oauthService.GetOpenUser(Convert.ToInt32(item.OpenUserID), basicInfo.ProjectID, basicInfo.DevID);
                        entity.OpenUserID = ou.OpenUserID;
                    }
                    else
                    {
                        entity.OpenUserID = string.Empty;
                    }
                    entity.TraceID = isV1 ? (item.TraceID + basicInfo.AppID) : item.TraceID;
                    entity.BussinessID = item.BussinessID;
                    entity.FailReason = item.FailReason;
                    entity.IsSuccess = item.IsSuccess;
                    entity.Code = item.Code;
                    entity.OverdueTime = item.OverdueTime;
                    entity.EnableTime = item.EnableTime;
                    entity.PICMID = item.PICMID;
                    entity.VCode = item.VCode;
                    resultUserList.Add(entity);
                }

                result.Data = resultUserList;

                #endregion
            }

            #endregion

            result.Code = CouponTools.ConvervAPICode((int)CouponResult.Code);
            result.Message = CouponResult.Message;
            return result;
        }

        #endregion

        #region 通过手机号码发券接口

        /// <summary>
        /// 通过手机号码发券接口
        /// </summary>
        /// <param name="param">接口入参</param>
        /// <param name="basicInfo">基础信息</param>
        /// <param name="isV1">是否为V1版本接口（true：是，false：不是）【注：之所以不用版本号来标识，就是不想以后新版本还用此参数】</param>
        /// <returns></returns>
        public async Task<APIResponse<List<SendByMobileModel>>> SendByMobile(SendByMobileParam param, CheckAPIAuthority basicInfo, bool isV1)
        {
            #region 初始化

            var result = new APIResponse<List<SendByMobileModel>>();
            if (param.UserList == null || param.UserList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            #endregion

            //返回发券结果
            var resultUserList = new List<SendByMobileModel>();
            result.Data = new List<SendByMobileModel>();

            #region Mobile转换成UserID

            var paramUserList = new List<GetCoupon_UserInfo>();

            var param_API_User = new ClientUser.Service.ContractModel.GetUserBatchRequest();
            param_API_User.GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>();

            foreach (var item in param.UserList)
            {
                #region 参数验证

                //if (!Mc.Util.Verifyer.IsMobile(item.Mobile)) //注：用户中也去掉了手机号格式验证（国际手机号之类的）
                if (string.IsNullOrWhiteSpace(item.Mobile))
                {
                    result.Data.Add(new SendByMobileModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.UserIsNull,
                        FailReason = ClientCode.UserIsNull.Description(),
                        IsSuccess = false,
                        //Mobile = item.Mobile,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.TraceID))
                {
                    result.Data.Add(new SendByMobileModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.TraceIDNotEmpty,
                        FailReason = ClientCode.TraceIDNotEmpty.Description(),
                        IsSuccess = false,
                        //Mobile = item.Mobile,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }
                //traceID必须包含AppID（非V1版本）
                if (!isV1 && !item.TraceID.Contains(basicInfo.AppID))
                {
                    result.Data.Add(new SendByMobileModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.TraceIDMustContainAppID,
                        FailReason = ClientCode.TraceIDMustContainAppID.Description(),
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.PICMID))
                {
                    result.Data.Add(new SendByMobileModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.PICMIDError,
                        FailReason = ClientCode.PICMIDError.Description(),
                        IsSuccess = false,
                        //Mobile = item.Mobile,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                #endregion

                param_API_User.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
                {
                    MallID = basicInfo.MallID,
                    ParaType = 2,
                    ParaValue = CommonService.GetInternationalMobile(item.InternationalMobileCode,item.Mobile),
                    RefID = item.TraceID
                });
            }

            if (param_API_User.GetList.Count == 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = "未找到有效用户";
                return result;
            }

            //验证手机号码是否有注册过用户
            var checkUserList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(param_API_User);
            if (checkUserList.Code != 1)
            {
                result.Code = checkUserList.Code;
                result.Message = checkUserList.Message;
                return result;
            }
            if (checkUserList.Data == null || checkUserList.Data.UserBatchDic == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                return result;
            }

            //var CouponParam = new Mc.CardVoucher.ContractModel.DTO.OpenAPI.GetMultiCouponParam();
            var CouponParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetMultiCouponParam();
            CouponParam.MallID = basicInfo.MallID;
            CouponParam.UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo>();

            foreach (var item in checkUserList.Data.UserBatchDic)
            {
                var data = param.UserList.Where(x => x.TraceID == item.Key).ToList();
                if (data == null && data.Count < 1)
                {
                    continue;
                }

                //判断返回值是否不等于空并且没有被检查成功过
                if (item.Value == null)
                {
                    result.Data.Add(new SendByMobileModel()
                    {
                        BussinessID = data[0].BussinessID,
                        Code = (int)ClientCode.UserIsNull,
                        FailReason = ClientCode.UserIsNull.Description(),
                        IsSuccess = false,
                        //Mobile = data[0].Mobile,
                        PICMID = data[0].PICMID,
                        TraceID = data[0].TraceID,
                    });
                    continue;
                }

                //新增券发放接口参数
                CouponParam.UserList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo()
                {
                    BussinessID = data[0].BussinessID,
                    Mobile = data[0].Mobile,
                    NickName = item.Value != null ? item.Value.NickName : "",
                    OpenUserID = item.Value != null ? item.Value.UserID.ToString() : "",
                    PICMID = data[0].PICMID,
                    TraceID = data[0].TraceID,
                    UserName = data[0].UserName
                });
            }

            if (CouponParam.UserList.Count == 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = "未找到有效用户";
                return result;
            }

            #endregion

            //var CouponResult = await CouponOpenAPIClient.GetInstance.GetMultiCoupon(CouponParam);
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMultiCoupon_OP(CouponParam);
            if (CouponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && CouponResult.Data != null && CouponResult.Data.Count > 0)
            {
                #region UserID转换成OpenUserID

                SendByMobileModel entity;
                foreach (var item in CouponResult.Data)
                {
                    entity = new SendByMobileModel();
                    //entity.Mobile = item.Mobile;
                    entity.TraceID = isV1 ? (item.TraceID + basicInfo.AppID) : item.TraceID;
                    entity.BussinessID = item.BussinessID;
                    entity.Code = item.Code;
                    entity.FailReason = item.FailReason;
                    entity.IsSuccess = item.IsSuccess;
                    entity.EnableTime = item.EnableTime;
                    entity.OverdueTime = item.OverdueTime;
                    entity.PICMID = item.PICMID;
                    entity.VCode = item.VCode;
                    result.Data.Add(entity);
                }
                #endregion
            }

            result.Code = CouponTools.ConvervAPICode((int)CouponResult.Code);
            result.Message = CouponResult.Message;
            return result;
        }

        #endregion

        #region 通过猫酷会员卡号发券

        /// <summary>
        /// 通过猫酷会员卡号发券
        /// </summary>
        /// <param name="param">接口入参</param>
        /// <param name="basicInfo">基础信息</param>
        /// <param name="isV1">是否为V1版本接口（true：是，false：不是）【注：之所以不用版本号来标识，就是不想以后新版本还用此参数】</param>
        /// <returns></returns>
        public async Task<APIResponse<List<SendByMallCardNoModel>>> SendByMallCardNo(SendByMallCardNoParam param, CheckAPIAuthority basicInfo, bool isV1)
        {
            #region 初始化

            var result = new APIResponse<List<SendByMallCardNoModel>>();
            if (param.UserList == null || param.UserList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            if (basicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            #endregion

            //返回发券结果
            result.Data = new List<SendByMallCardNoModel>();

            #region MallCardNo转换成UserID

            var paramUserList = new List<GetCoupon_UserInfo>();

            var param_API_User = new ClientUser.Service.ContractModel.GetUserBatchRequest();
            param_API_User.GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>();

            foreach (var item in param.UserList)
            {
                #region 参数验证

                if (string.IsNullOrWhiteSpace(item.MallCardNo))
                {
                    result.Data.Add(new SendByMallCardNoModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.ParamsError,
                        FailReason = "[MallCardNo]会员卡号不能为空",
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.TraceID))
                {
                    result.Data.Add(new SendByMallCardNoModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.TraceIDNotEmpty,
                        FailReason = ClientCode.TraceIDNotEmpty.Description(),
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }
                //traceID必须包含AppID（非V1版本）
                if (!isV1 && !item.TraceID.Contains(basicInfo.AppID))
                {
                    result.Data.Add(new SendByMallCardNoModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.TraceIDMustContainAppID,
                        FailReason = ClientCode.TraceIDMustContainAppID.Description(),
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.PICMID))
                {
                    result.Data.Add(new SendByMallCardNoModel()
                    {
                        BussinessID = item.BussinessID,
                        Code = (int)ClientCode.PICMIDError,
                        FailReason = ClientCode.PICMIDError.Description(),
                        IsSuccess = false,
                        PICMID = item.PICMID,
                        TraceID = item.TraceID,
                    });
                    continue;
                }

                #endregion

                param_API_User.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
                {
                    MallID = basicInfo.MallID,
                    ParaType = 3,
                    ParaValue = item.MallCardNo,
                    RefID = item.TraceID
                });
            }

            if (param_API_User.GetList.Count == 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = "未找到有效用户";
                return result;
            }

            //验证猫酷会员卡号是否有注册过用户
            var checkUserList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(param_API_User);
            if (checkUserList.Code != 1 || checkUserList.Data == null)
            {
                result.Code = checkUserList.Code;
                result.Message = checkUserList.Message;
                return result;
            }
            if (checkUserList.Data == null || checkUserList.Data.UserBatchDic == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull + "【用户身份验证失败】";
                return result;
            }

            var userList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo userInfo;

            //var CouponParam = new Mc.CardVoucher.ContractModel.DTO.OpenAPI.GetMultiCouponParam();
            var CouponParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetMultiCouponParam();
            CouponParam.MallID = basicInfo.MallID;
            CouponParam.UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo>(); ;

            foreach (var item in checkUserList.Data.UserBatchDic)
            {
                var data = param.UserList.Where(x => x.TraceID == item.Key).ToList();
                if (data == null && data.Count < 1)
                {
                    continue;
                }

                //判断返回值是否不等于空并且没有被检查成功过
                if (item.Value == null)
                {
                    result.Data.Add(new SendByMallCardNoModel()
                    {
                        BussinessID = data[0].BussinessID,
                        FailReason = ClientCode.UserIsNull.Description(),
                        IsSuccess = false,
                        //Mobile = data[0].Mobile,
                        PICMID = data[0].PICMID,
                        TraceID = data[0].TraceID,
                    });
                    continue;
                }

                //新增券发放接口参数
                CouponParam.UserList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCoupon_UserInfo()
                {
                    BussinessID = data[0].BussinessID,
                    Mobile = data[0].Mobile,
                    NickName = item.Value != null ? item.Value.NickName : "",
                    OpenUserID = item.Value != null ? item.Value.UserID.ToString() : "",
                    PICMID = data[0].PICMID,
                    TraceID = data[0].TraceID,
                    UserName = data[0].UserName
                });
            }

            if (CouponParam.UserList.Count == 0)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = "未找到有效用户";
                return result;
            }

            #endregion

            #region 调用卡券系统接口领券

            //var CouponResult = await CouponOpenAPIClient.GetInstance.GetMultiCoupon(CouponParam);
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMultiCoupon_OP(CouponParam);
            if (CouponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && CouponResult.Data != null && CouponResult.Data.Count > 0)
            {
                #region MallCardNo转换成OpenUserID

                SendByMallCardNoModel entity;
                foreach (var item in CouponResult.Data)
                {
                    entity = new SendByMallCardNoModel();
                    entity.TraceID = isV1 ? (item.TraceID + basicInfo.AppID) : item.TraceID;
                    entity.BussinessID = item.BussinessID;
                    entity.FailReason = item.FailReason;
                    entity.IsSuccess = item.IsSuccess;
                    entity.Code = item.Code;
                    entity.EnableTime = item.EnableTime;
                    entity.OverdueTime = item.OverdueTime;
                    entity.PICMID = item.PICMID;
                    entity.VCode = item.VCode;
                    result.Data.Add(entity);
                }

                #endregion
            }

            #endregion

            result.Code = CouponTools.ConvervAPICode((int)CouponResult.Code);
            result.Message = CouponResult.Message;
            return result;
        }

        #endregion
    }
}
