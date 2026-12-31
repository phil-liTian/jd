using Mallcoo.LiteApp.ClientApp.WebSite.Area.API.Business;
using Mallcoo.LiteApp.ClientApp.WebSite.Core;
using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    public class UserController : ApiRouteControllerBase
    {
        private UserBusiness userBusiness = new UserBusiness();

        /// <summary>
        /// 根据手机号查该用户是否存在
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckUserByMobileForOBCResponse> CheckUserByMobileForOBC(CheckUserByMobileForOBCRequest request)
        {
            CheckUserByMobileForOBCResponse result = new CheckUserByMobileForOBCResponse();
            result.Data = new CheckUserByMobileForOBCCModel();

            //验证参数
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.UserMobileIsErr.GetValue();
                result.Message = CodeEnum.UserMobileIsErr.GetDesc();
                return result;
            }

            #region 根据手机号查该用户是否存在
            MallCardGetRequest reqMobile = new MallCardGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var resMobile = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMobile);
            if (resMobile.Code != CodeEnum.Success.GetValue() && resMobile.Code != CodeEnum.MallCardIsNull.GetValue())
            {
                result.Code = resMobile.Code;
                result.Message = resMobile.Message;
                return result;
            }
            result.Data.IsMallCard = !string.IsNullOrWhiteSpace(resMobile.Data.CardNo) ? true : false;
            #endregion

            ////如果已经存在会员卡，则不需要再开卡
            //if (result.Data.IsMallCard)
            //{
            //    return result;
            //}

            #region 是否有绑卡字段
            MallCardSettingGetRequest reqMallCardSetting = new MallCardSettingGetRequest();
            reqMallCardSetting.MallID = request.MallID;
            MallCardSettingResponse resMallCardSetting = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMallCardSetting);
            if (resMallCardSetting.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMallCardSetting.Code;
                result.Message = resMallCardSetting.Message;
                return result;
            }
            var bindCardList = resMallCardSetting.Data.MustFieldsList;
            var haveBindCardFieldsList = false;
            if (bindCardList != null && bindCardList.Count > 0)
            {
                if ((resMallCardSetting.Data.IsBingCard) && resMallCardSetting.Data.BindSearchType != BindSearchType.ChangBindCard)
                //当绑卡字段有值，开卡按钮与绑卡按钮同时打开，且绑卡查询类型是“绑卡”或“绑卡或开卡”时，则显示绑卡字段
                {
                    haveBindCardFieldsList = true;
                }
                //当绑卡字段有值，且绑卡查询类型是“换绑”或“绑卡或开卡”时，则显示绑卡字段
                else
                {
                    haveBindCardFieldsList = false;
                }
            }
            else
            {
                haveBindCardFieldsList = false;
            }
            result.Data.HaveBindCardFieldsList = haveBindCardFieldsList;

            if (!haveBindCardFieldsList)//如果没有绑卡字段则直接展示选卡（列表）页
            {
                //判断是否是第三方会员卡
                MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
                {
                    MallID = request.MallID,
                };
                MallCardSettingResponse resMCS = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

                //判断是否有会员卡配置项
                if (resMCS.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMCS.Code;
                    result.Message = resMCS.Message;
                    return result;
                }
                result.Data.IsOpenCard = resMCS.Data.IsRegisterOpenCard || resMCS.Data.IsOpenCard;

                if (resMCS.Data.IsThirdCRM)//如果是第三方会员卡但绑卡开关关闭
                {
                    MallCardThirdGetRequest reqThi = new MallCardThirdGetRequest()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile
                    };
                    var resThi = await userBusiness.GetUserCardThirdList(reqThi);
                    if (resThi.Code == CodeEnum.Success.GetValue() && resThi.Data.ThirdCardList != null)
                    {
                        if (!resMCS.Data.IsBingCard)
                        {
                            result.Code = CodeEnum.MallCardBindIsNull.GetValue();
                            result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
                            return result;
                        }
                        result.Data.IsChooseCard = true;
                    }
                }
            }
            #endregion
            return result;
        }


        /// <summary>
        /// 根据手机号查该用户是否存在
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckUserByMobileForOBCResponse> CheckUserByMobileForOBCV2(CheckUserByMobileForOBCRequest request)
        {
            CheckUserByMobileForOBCResponse result = new CheckUserByMobileForOBCResponse();
            result.Data = new CheckUserByMobileForOBCCModel();

            //验证参数
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.UserMobileIsErr.GetValue();
                result.Message = CodeEnum.UserMobileIsErr.GetDesc();
                return result;
            }

            #region 根据手机号查该用户是否存在
            MallCardGetRequest reqMobile = new MallCardGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            };
            var resMobile = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(reqMobile);
            if (resMobile.Code != CodeEnum.Success.GetValue() && resMobile.Code != CodeEnum.MallCardIsNull.GetValue())
            {
                result.Code = resMobile.Code;
                result.Message = resMobile.Message;
                return result;
            }
            result.Data.IsMallCard = !string.IsNullOrWhiteSpace(resMobile.Data.CardNo) ? true : false;
            #endregion

            ////如果已经存在会员卡，则不需要再开卡
            //if (result.Data.IsMallCard)
            //{
            //    return result;
            //}

            #region 是否有绑卡字段
            MallCardSettingGetRequest reqMallCardSetting = new MallCardSettingGetRequest();
            reqMallCardSetting.MallID = request.MallID;
            MallCardSettingResponse resMallCardSetting = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMallCardSetting);
            if (resMallCardSetting.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMallCardSetting.Code;
                result.Message = resMallCardSetting.Message;
                return result;
            }
            var bindCardList = resMallCardSetting.Data.MustFieldsList;
            var haveBindCardFieldsList = false;
            if (bindCardList != null && bindCardList.Count > 0)
            {
                if ((resMallCardSetting.Data.IsBingCard) && resMallCardSetting.Data.BindSearchType != BindSearchType.ChangBindCard)
                //当绑卡字段有值，开卡按钮与绑卡按钮同时打开，且绑卡查询类型是“绑卡”或“绑卡或开卡”时，则显示绑卡字段
                {
                    haveBindCardFieldsList = true;
                }
                else if (resMallCardSetting.Data.IsChangeMallCard && resMallCardSetting.Data.BindSearchType != BindSearchType.BindCard)
                {
                    haveBindCardFieldsList = true;
                }
                //当绑卡字段有值，且绑卡查询类型是“换绑”或“绑卡或开卡”时，则显示绑卡字段
                else
                {
                    haveBindCardFieldsList = false;
                }
            }
            else
            {
                haveBindCardFieldsList = false;
            }
            result.Data.HaveBindCardFieldsList = haveBindCardFieldsList;

            if (!haveBindCardFieldsList)//如果没有绑卡字段则直接展示选卡（列表）页
            {
                //判断是否是第三方会员卡
                MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
                {
                    MallID = request.MallID,
                };
                MallCardSettingResponse resMCS = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

                //判断是否有会员卡配置项
                if (resMCS.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resMCS.Code;
                    result.Message = resMCS.Message;
                    return result;
                }
                result.Data.IsOpenCard = resMCS.Data.IsRegisterOpenCard || resMCS.Data.IsOpenCard;

                if (resMCS.Data.IsThirdCRM)//如果是第三方会员卡但绑卡开关关闭
                {
                    MallCardThirdGetRequest reqThi = new MallCardThirdGetRequest()
                    {
                        MallID = request.MallID,
                        Mobile = request.Mobile
                    };
                    var resThi = await userBusiness.GetUserCardThirdList(reqThi);
                    if (resThi.Code == CodeEnum.Success.GetValue() && resThi.Data.ThirdCardList != null)
                    {
                        if (!resMCS.Data.IsBingCard)
                        {
                            result.Code = CodeEnum.MallCardBindIsNull.GetValue();
                            result.Message = CodeEnum.MallCardBindIsNull.GetDesc();
                            return result;
                        }
                        result.Data.IsChooseCard = true;
                    }
                }
            }
            #endregion
            return result;
        }

        /// <summary>
        /// 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Models.ResponseModel<WxMinUserInfoModel>> GetWxMinUserInfo(WxMinUserInfoRequest request)
        {
            Models.ResponseModel<WxMinUserInfoModel> result = new Models.ResponseModel<WxMinUserInfoModel>();
            var response = await Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetWxMinUserInfoAsync(request);
            result = new Models.ResponseModel<WxMinUserInfoModel>()
            {
                Code = (int)response.Code,
                Message = response.Message,
                Data = response.Data
            };
            return result;
        }


        /// <summary>
        /// 登出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Models.ResponseModel> WxMinLoginOut(LoginOutRequest request)
        {
            request.UserID = UID;
            Models.ResponseModel result = new Models.ResponseModel();
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOutAsync(request);
            result = new Models.ResponseModel()
            {
                Code = (int)response.Code,
                Message = response.Message
            };
            return result;
        }

        /// <summary>
        /// 注销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Models.ResponseModel> WxMinLoginOff(LoginOffRequest request)
        {
            var mallSettingRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(new MallCardSettingGetRequest()
            {
                MallID = request.MallID
            });
            if (mallSettingRes.Code != 1 || mallSettingRes.Data == null)
            {
                return new Models.ResponseModel()
                {
                    Code = 0,
                    Message = "网络异常，请联系客服台"
                };
            }
            if (mallSettingRes.Data.IsUserAccountLogout)
            {
                request.UserID = UID;
                request.UserLoginOffWays = UserLoginOffWays.UserInitiative;
                Models.ResponseModel result = new Models.ResponseModel();
                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOffAsync(request);
                result = new Models.ResponseModel()
                {
                    Code = (int)response.Code,
                    Message = response.Message
                };
                return result;
            }
            else
            {
                return new Models.ResponseModel()
                {
                    Code = 0,
                    Message = "该商场不支持注销"
                };
            }
        }

        /// <summary>
        /// 集团商场的openid
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Models.ResponseModel<GetWxGroupOpenIdsModel>> GroupOpenIdGet(GetWxGroupOpenIdsRequest request)
        {
            Models.ResponseModel<GetWxGroupOpenIdsModel> result = new Models.ResponseModel<GetWxGroupOpenIdsModel>()
            {
                Code = 1,
                Data = new GetWxGroupOpenIdsModel()
            };
            List<long> mallIdList = null;
            //基础数据校验
            if (request == null || request.MallId < 0)
            {
                //参数错误
                result.Code = (int)LiteAppApiCode.ParamError;
                result.Message = LiteAppApiCode.ParamError.GetDesc();
                return result;
            }

            Mc.Mall.Service.ContractModel.GetGroupMallRequest requestForMallList = new Mc.Mall.Service.ContractModel.GetGroupMallRequest()
            {
                MallID = request.MallId,

            };
            //先获取所有的集团商场
            var responseForMallList = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(requestForMallList);
            if (responseForMallList.Code == 1 && responseForMallList.Data != null)
            {
                mallIdList = responseForMallList?.Data?.List?.Select(l => l.MallID).ToList();
            }
            if (mallIdList == null || mallIdList.Count < 1)
            {
                //没有查询出来mallid列表的数据
                result.Code = (int)LiteAppApiCode.DataEmpty;
                result.Message = "未查询出来集团商场列表";
                return result;
            }

            //获取集团所有的openid
            GetUserSNSInfoByMallIDRequest requestForSnsInfo = new GetUserSNSInfoByMallIDRequest()
            {
                MallIDList = mallIdList,
                UID = UID,
                SNSType = Mc.Mall.Enum.SNSType.WeiXin
            };
            var responseForSnsInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoByMallID(requestForSnsInfo);
            if (responseForSnsInfo.Code != 1 || responseForSnsInfo.Data == null)
            {
                //获取集团商场mallid接口报错
                result.Code = (int)LiteAppApiCode.InvokeError;
                result.Message = "获取集团openid失败";
                return result;
            }

            //组装数据
            result.Data.Groups = responseForSnsInfo.Data.Select(l => new WxOpenIdModelForGroup()
            {
                MallId = l.MallID,
                OpenId = l.OpenID
            }).ToList();

            return result;

        }
    }
}