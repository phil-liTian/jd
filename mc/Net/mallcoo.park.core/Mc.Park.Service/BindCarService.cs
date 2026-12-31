using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static NPOI.HSSF.Util.HSSFColor;

namespace Mc.Park.Service
{
    public class BindCarService : BasicParkService
    {
        protected WXPayPonitService wxPayPonitService = RepositoryContainer.Resolve<WXPayPonitService>();

        protected CustomBindCarInfoRepo customBindCarInfoRepo = RepositoryContainer.Resolve<CustomBindCarInfoRepo>();
        protected CustomBindCarSettingRepo customBindCarSettingRepo = RepositoryContainer.Resolve<CustomBindCarSettingRepo>();


        /// <summary>
        /// 获取车场配置和绑车信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BindCarManageInfoResponse> GetBindCarConfig(long mallID)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            #region 获取数据集
            var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);

            #endregion

            #region 构造返回
            result.Data = new BindCarManageInfoModel();

            BindCarSettingModel bindCarSettingModel = new BindCarSettingModel();
            if (bindCarSetting != null)
            {
                bindCarSettingModel.BindCarNumber = bindCarSetting.BindCarNumber;
                bindCarSettingModel.NumberLimited = bindCarSetting.NumberLimited;
                result.Data.BindCarSetting = bindCarSettingModel;
            }
            else
            {
                result.Data.BindCarSetting = null;
            }
            
            #endregion

            return result;
        }

        /// <summary>        
        /// 根据商场ID和用户UID，获取对应的车牌号       
        /// </summary>       
        /// <param name="mallID"></param>      
        /// <param name="uid"></param>       
        /// <returns></returns>        
        public async Task<GetPlateNoByUIDResponse> GetPlateNoByUID(long mallID, long uid)
        {
            GetPlateNoByUIDResponse result = new GetPlateNoByUIDResponse();
            result.Data = new List<PlateNoUserModel>();
            try
            {
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0 && !x.IsDel, sortType: MallCoo.Framework.MongoDB.SortType.Descending, sortExp: x => x.ID);
                if (bindCarInfoList != null && bindCarInfoList.Count > 0)
                {
                    foreach (var item in bindCarInfoList)
                    {
                        result.Data.Add(new PlateNoUserModel()
                        {
                            PlateNo = item.PlateNo
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task<BindCarManageInfoResponse> GetBindCarAuthInfo(long mallID, long uid,string plateNo, string openid = "", int auth = 0
            , bool isWXApp = false, string wxappID = "")
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            

            try
            {
                AuthChannel channel = (AuthChannel)auth;

                #region 获取数据集
                var authConfig = await GetAuthConfig(mallID);
                #endregion

                #region 构造返回

                var authChannel = AuthChannel.NoChannel;

                result.Data = new BindCarManageInfoModel();
                result.Data.BindCarInfo = new List<BindCarModel>();
                result.Data.UID = uid;

                #region 商场开通权益验证
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                if (authConfig != null)
                {
                    list = authConfig.Data.AuthChannels;
                    if (!list.Contains(channel))
                    {
                        result.Data.BindCarInfo.Add(new BindCarModel()
                        {
                            PlateNo = plateNo,
                            AuthChannel = authChannel,
                        });
                        return result;
                    }
                    if (authConfig.Data.pidList.Count > 0)
                    {
                        pid = authConfig.Data.pidList.First();
                    }
                }
                #endregion


                switch (channel)
                {
                    case AuthChannel.AliPay:
                        AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
                        //支付宝代扣状态同步
                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: plateNo);
                        authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                        break;
                    case AuthChannel.WeiXinPay:
                        //微信代扣状态同步
                        PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                        {
                            MallId = mallID,
                            PayTarget = 3,
                            RouteParam = new Dictionary<string, string>() { }
                        };
                        payRequest.RouteParam = new Dictionary<string, string>();
                        payRequest.RouteParam.Add("ParkID", pid.ToString());
                        payRequest.RouteParam.Add("parkingid", pid.ToString());

                        //获取微信无感支付账号信息
                        try
                        {
                            var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                            if (account.Code == 1)
                            {
                                //微信渠道
                                WeChatPayService wechatParkService = null;
                                if (account.Data.IsSubAccount)
                                {
                                    wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                                }
                                else
                                {
                                    wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                                }

                                var agreementStatus_wx = await wechatParkService.QueryState(plateNo);
                                if (!string.IsNullOrEmpty(agreementStatus_wx.Data))
                                {
                                    result.Data.WeixinPath = agreementStatus_wx.Data;
                                    authChannel = AuthChannel.NoChannel;
                                }
                                else
                                {
                                    authChannel = agreementStatus_wx.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                                }
                            }
                        }
                        catch (Exception)
                        {

                        }
                        break;
                    case AuthChannel.WXPayPointPark:
                        //微信支付分停车
                        try
                        {
                            //var wxpointRes = await wxPayPonitService.EnterInfoNotify(mallID, pid, plateNo: plateNo, inTime: DateTime.Now, parkName: "ParkName"+ pid.ToString(), "1234");

                            var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, pid, plateNo, openid, isWXApp, wxappID);
                            authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                            result.Data.WeixinPath = agreementStatus_wx.Data;
                        }
                        catch (Exception ex)
                        {

                        }
                        break;
                    case AuthChannel.CMB:
                        //招行代扣状态同步
                        CMBCarService cmbService = new CMBCarService();
                        await cmbService.GetCMBPayParam(mallID, pid);
                        var cmsStatus = await cmbService.QueryState(mallID, uid);
                        authChannel = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y" ? AuthChannel.CMB : AuthChannel.NoChannel;
                        break;
                    case AuthChannel.JDPAY:
                        JDPayCarService _service = new JDPayCarService();
                        await _service.GetJDPayParam(mallID, pid);
                        var _status = await _service.QueryState(mallID, uid);
                        authChannel = _status.Code == 1 && _status.Data != null && _status.Data == "Y" ? AuthChannel.JDPAY : AuthChannel.NoChannel;
                        break;
                    default:
                        authChannel = AuthChannel.NoChannel;
                        break;
                }
                
                result.Data.BindCarInfo.Add(new BindCarModel()
                {
                    PlateNo = plateNo,
                    AuthChannel = authChannel,
                });
                return result;

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
        }

        public static async Task<Mc.Park.Service.ContractModel.ResponseModel<string>> GetWXStatus(long mallID,long parkID,string openid,string plateNo)
        {
            //if(ConfigUtil.EnvironmentType == 0)
            //{
            //    openid = "oMSSxt2JKTJ-fhHzptPDRiZSWge4";
            //}
            Mc.Park.Service.ContractModel.ResponseModel<string> res = new Mc.Park.Service.ContractModel.ResponseModel<string>();
            // 微信代扣状态同步
            PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
            {
                MallId = mallID,
                PayTarget = 3,
                RouteParam = new Dictionary<string, string>() { }
            };
            payRequest.RouteParam = new Dictionary<string, string>();
            payRequest.RouteParam.Add("ParkID", parkID.ToString());
            payRequest.RouteParam.Add("parkingid", parkID.ToString());

            //获取微信无感支付账号信息
            try
            {
                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                if (account.Code == 1)
                {
                    //微信渠道
                    WeChatPayService wechatParkService = null;
                    if (account.Data.IsSubAccount)
                    {
                        wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                    }
                    else
                    {
                        wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                    }

                    var agreementStatus = await wechatParkService.QueryState(plateNo);
                    res.Code = agreementStatus.Code;
                    res.Data = agreementStatus.Data;
                    res.Message = agreementStatus.Message;
                }
            }
            catch (Exception)
            {
                res.Code = Code.CodeEnum.Exception.GetValue();
                res.Message = Code.CodeEnum.Exception.GetDesc();
            }
            return res;
        }

        /// <summary>
        /// 微信支付分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="UID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<Mc.Park.Service.ContractModel.ResponseModel<string>> GetWXPayPointStatus(long mallID, long parkID, long UID, string plateNo)
        {
            Mc.Park.Service.ContractModel.ResponseModel<string> res = new Mc.Park.Service.ContractModel.ResponseModel<string>();
            res.Code = 0;
            try
            {
                // 从用户中心获取openid
                var user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest() { MallID = mallID, UID = UID, ISRealBonus = false });
                if (user.Code == 1 && user.Data != null && !string.IsNullOrWhiteSpace(user.Data.WXOPenID))
                {
                    var agreementStatus_wxq = await wxPayPonitService.QueryState(mallID, parkID, plateNo, user.Data.WXOPenID);
                    res.Code = agreementStatus_wxq.Code;
                    res.Data = agreementStatus_wxq.Data;
                }

            }
            catch (Exception)
            {
            }

            return res;
        }

        /// <summary>
        /// 获取车场配置和绑车信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BindCarManageInfoResponse> GetBindCarCondition(long mallID, long uid)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            #region 获取数据集
            var authConfig = await GetAuthConfig(mallID);
            //var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);

            #endregion

            #region 构造返回
            result.Data = new BindCarManageInfoModel();
            var BindCarModelList = new List<BindCarModel>();
            if(uid > 0)
            {
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0);
                bindCarInfoList.ForEach(x => {
                    if (!x.IsDel)
                    {
                        BindCarModelList.Add(new BindCarModel()
                        {
                            PlateNo = x.PlateNo,
                            AuthChannel = 0,
                        });
                    }
                });
            }
            
            result.Data.BindCarInfo = BindCarModelList;
            result.Data.IsSupportNoPwdPay = authConfig != null ? authConfig.Data.IsSupportNoPwdPay : false;
            result.Data.IsSupportRightsPay = authConfig != null ? authConfig.Data.IsSupportRightsPay : false;
            result.Data.AuthChannels = authConfig != null ? authConfig.Data.AuthChannels : null;
            //result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;
            //result.Data.BindCarSetting = GetData(bindCarSetting, bindCarInfoList);

            #endregion

            return result;
        }

        public async Task<BindCarManageInfoResponse> GetBindCarInfo_min(long mallID, long uid)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            try
            {
                #region 获取数据集
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0/* && x.IsDel == false*/);
                var authConfig = await GetAuthConfig(mallID);
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                #endregion

                #region 构造返回
                result.Data = new BindCarManageInfoModel();
                result.Data.BindCarInfo = new List<BindCarModel>();
                result.Data.UID = uid;

                result.Data.IsSupportNoPwdPay = authConfig != null ? authConfig.Data.IsSupportNoPwdPay : false;
                result.Data.AuthChannels = authConfig != null ? authConfig.Data.AuthChannels : new List<AuthChannel>();
                result.Data.IsSupportRightsPay = authConfig != null ? authConfig.Data.IsSupportRightsPay : false;

                result.Data.AuthInfos = new List<AuthInfo>();
                if(result.Data.AuthChannels?.Count > 0)
                {
                    var MallPayChannelTupe = await mallPayChannelRepo.GetList(result.Data.AuthChannels);
                    if(MallPayChannelTupe.Item1?.Count > 0)
                    {
                        var listOrder = await GetAuthOrder(mallID, result.Data.AuthChannels);
                        listOrder.ForEach(o =>
                        {
                            var item = MallPayChannelTupe.Item1.Where(x => x.Auth == o).FirstOrDefault();
                            if (item != null)
                            {
                                result.Data.AuthInfos.Add(new AuthInfo()
                                {
                                    Auth = item.Auth,
                                    Name = !string.IsNullOrWhiteSpace(item.Name) ? item.Name : item.Auth.GetDesc(),
                                    DiscountDesc = item.Desc ?? ""
                                });
                            }
                        });
                    }
                    else
                    {
                        result.Data.AuthChannels.ForEach(x => {
                            result.Data.AuthInfos.Add(new AuthInfo()
                            {
                                Auth = x,
                                Name = x.GetDesc(),
                                DiscountDesc = ""
                            });
                        });
                    }
                }

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                if (authConfig != null)
                {
                    list = authConfig.Data.AuthChannels;
                }
                #endregion

                var bindCarInfoNormalList = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1);
                foreach (var bindCarInfo in bindCarInfoNormalList)
                {
                    var authChannel = AuthChannel.NoChannel;
                    result.Data.BindCarInfo.Add(new BindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                        AuthChannel = authChannel,
                        CarInputType = bindCarInfo.CarInputType
                    });
                }

                result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;


                result.Data.BindCarSetting = GetData(bindCarSetting, bindCarInfoList);

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task<BindCarManageInfoResponse> GetBindCarInfo(long mallID, long uid)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            try
            { 
                #region 获取数据集
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0/* && x.IsDel == false*/);
                var authConfig = await GetAuthConfig(mallID);
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                #endregion

                #region 构造返回
                result.Data = new BindCarManageInfoModel();
                result.Data.BindCarInfo = new List<BindCarModel>();
                result.Data.UID = uid;

                result.Data.IsSupportNoPwdPay = authConfig != null ? authConfig.Data.IsSupportNoPwdPay : false;
                result.Data.AuthChannels = authConfig != null ? authConfig.Data.AuthChannels : null;
                result.Data.IsSupportRightsPay = authConfig != null ? authConfig.Data.IsSupportRightsPay : false;

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                if (authConfig != null)
                {
                    list = authConfig.Data.AuthChannels;
                }
                #endregion

                var bindCarInfoNormalList = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1);
                foreach (var bindCarInfo in bindCarInfoNormalList)
                {
                    var authChannel = AuthChannel.NoChannel;
                    result.Data.BindCarInfo.Add(new BindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                        AuthChannel = authChannel,
                    });
                }

                result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;


                result.Data.BindCarSetting = GetData(bindCarSetting, bindCarInfoList);

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 车辆管理列表页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <param name="isWXApp"></param>
        /// <param name="isConvOpenId"></param>
        /// <param name="sub_openid"></param>
        /// <returns></returns>
        public async Task<BindCarManageInfoResponse> GetBindCarManageInfoV3(long mallID, long parkID, long uid, string openid = "", bool isWXApp = false
            , bool isConvOpenId = false, string sub_openid = "")
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");

            try
            {
                #region 验证合法性
                //var park = await parkRepo.GetAsync(x => x.ID == parkID);
                //if (park == null)
                //{
                //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                //    return result;
                //}
                #endregion

                #region 获取数据集
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0/* && x.IsDel == false*/);
                //var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID /*&& x.ParkID == parkID*/);
                var authConfig = await GetAuthConfig(mallID);
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                //var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid);
                //var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID);
                #endregion

                #region 构造返回
                result.Data = new BindCarManageInfoModel();
                result.Data.BindCarInfo = new List<BindCarModel>();
                result.Data.UID = uid;

                result.Data.IsSupportNoPwdPay = authConfig != null ? authConfig.Data.IsSupportNoPwdPay : false;
                result.Data.AuthChannels = authConfig != null ? authConfig.Data.AuthChannels : null;
                result.Data.IsSupportRightsPay = authConfig != null ? authConfig.Data.IsSupportRightsPay : false;

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                if (authConfig != null)
                {
                    list = authConfig.Data.AuthChannels;
                    if (authConfig.Data.pidList.Count > 0)
                    {
                        pid = authConfig.Data.pidList.First();
                    }
                }
                #endregion

                var bindCarInfoNormalList = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1);
                foreach (var bindCarInfo in bindCarInfoNormalList)
                {
                    var authChannel = AuthChannel.NoChannel;//bindCarInfo.AuthChannel;
                    List<AuthChannel> channellist = new List<AuthChannel>();
                    //if (parkAuthConfig != null && parkAuthConfig.IsSupportNoPwdPay)
                    if (result.Data.IsSupportNoPwdPay)
                    {
                        //if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay))
                        if (list.Contains(AuthChannel.AliPay))
                        {
                            //支付宝代扣状态同步
                            var agreementStatus = await alipayParkService.AgreementQuery(car_number: bindCarInfo.PlateNo);
                            authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                            if (authChannel != AuthChannel.NoChannel) channellist.Add(authChannel);
                        }
                        //if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                        if (list.Contains(AuthChannel.WeiXinPay) && !string.IsNullOrWhiteSpace(openid))
                        {
                            //微信代扣状态同步 add by wulefu 2018-06-27

                            PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                            {
                                //MallId = park.MallID,
                                MallId = mallID,
                                PayTarget = 3,
                                RouteParam = new Dictionary<string, string>() { }
                            };
                            payRequest.RouteParam = new Dictionary<string, string>();
                            payRequest.RouteParam.Add("ParkID", pid.ToString());
                            payRequest.RouteParam.Add("parkingid", pid.ToString());

                            //获取微信无感支付账号信息
                            try
                            {
                                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                                if (account.Code == 1)
                                {
                                    //微信渠道
                                    WeChatPayService wechatParkService = null;
                                    //微信小程序，是否需要重新获取公众号Openid
                                    //if (isConvOpenId)
                                    //{
                                    //    GetWxUserInfoResponse userT = await APIClient.GetInstance.GetWxUserInfoAsync(new GetWxUserInfoRequest() { MallID = mallID, UserID = uid });
                                    //    if (userT.Code == 1 && userT.Data != null)
                                    //    {
                                    //        openid = userT.Data.Openid;
                                    //        if (!string.IsNullOrWhiteSpace(sub_openid))
                                    //        {
                                    //            sub_openid = userT.Data.Openid;
                                    //        }
                                    //    }
                                    //}
                                    if (ConfigUtil.EnvironmentType == 0)
                                    {
                                        //openid = dfOpenId; //超群
                                        //if (isWXApp)
                                        //{
                                        //    sub_openid = dfOpenId;
                                        //}
                                    }
                                    //这里微信无感不使用该参数 sub_openid = ""; 
                                    if (account.Data.IsSubAccount)
                                    {
                                        wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid, "");
                                    }
                                    else
                                    {
                                        wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid, "");
                                    }

                                    var agreementStatus = await wechatParkService.QueryState(bindCarInfo.PlateNo, isWXApp);

                                    if (!string.IsNullOrEmpty(agreementStatus.Data))
                                    {
                                        result.Data.WeixinPath = agreementStatus.Data;
                                        authChannel = AuthChannel.NoChannel;
                                    }
                                    else
                                    {
                                        authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                                    }
                                    if (authChannel != AuthChannel.NoChannel) channellist.Add(authChannel);
                                }
                            }
                            catch (Exception)
                            {
                                
                            }
                        }


                        if (list.Contains(AuthChannel.WXPayPointPark) && !string.IsNullOrWhiteSpace(sub_openid))
                        {
                            try
                            {
                                var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, pid, bindCarInfo.PlateNo, sub_openid);
                                authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                                result.Data.WeixinPath = agreementStatus_wx.Data;
                                if (authChannel != AuthChannel.NoChannel) channellist.Add(authChannel);
                            }
                            catch (Exception)
                            {

                            }
                        }

                        if (list.Contains(AuthChannel.CMB))
                        {
                            //招行代扣状态同步
                            CMBCarService cmbService = new CMBCarService();
                            await cmbService.GetCMBPayParam(mallID, pid);
                            var cmsStatus = await cmbService.QueryState(mallID, uid);
                            authChannel = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y" ? AuthChannel.CMB : AuthChannel.NoChannel;
                            if (authChannel != AuthChannel.NoChannel) channellist.Add(authChannel);
                        }

                        if (list.Contains(AuthChannel.JDPAY))
                        {
                            //京东代扣状态同步
                            JDPayCarService _service = new JDPayCarService();
                            await _service.GetJDPayParam(mallID, pid);
                            var cmsStatus = await _service.QueryState(mallID, uid);
                            authChannel = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y" ? AuthChannel.JDPAY : AuthChannel.NoChannel;
                            if (authChannel != AuthChannel.NoChannel) channellist.Add(authChannel);
                        }

                        //重置授权字段
                        authChannel = channellist.Count > 0 ? channellist[0] : AuthChannel.NoChannel;

                        await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.PlateNo == bindCarInfo.PlateNo && x.IsDel == false, x => x.Set(m => m.AuthChannel, authChannel).Set(n => n.AuthChannelList, channellist));
                    }
                    result.Data.BindCarInfo.Add(new BindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                        AuthChannel = authChannel,
                        AuthChannelList = channellist,
                        CarInputType = bindCarInfo.CarInputType
                    });
                }

                //result.Data.IsSupportNoPwdPay = parkAuthConfig != null ? parkAuthConfig.IsSupportNoPwdPay : false;
                //result.Data.AuthChannels = parkAuthConfig != null ? parkAuthConfig.AuthChannels : null;
                //result.Data.IsSupportRightsPay = parkAuthConfig != null ? parkAuthConfig.IsSupportRightsPay : false;


                result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;

                //result.Data.UserAllowDeductionTypes = userAuthInfo != null ? userAuthInfo.AllowDeductionTypes : new List<DeductionType>();
                //result.Data.OfflineDeductionTypes = park.OfflineDeductionTypes != null ? park.OfflineDeductionTypes : new List<DeductionType>();
                //result.Data.AllowDeductionTypes = result.Data.OfflineDeductionTypes.Intersect(result.Data.UserAllowDeductionTypes).ToList();
                //result.Data.UserOrderRecord = userAuthInfo != null ? userAuthInfo.AllowOrderRecord : new List<string>();
                //var OfflineOrderRecord = new List<string>();
                //var AllowOrderRecord = new List<string>();
                //if (mallRights != null && mallRights.Nosec != null && mallRights.Nosec.Count > 0)
                //{
                //    var list = mallRights.Nosec.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                //    if (list?.Count > 0)
                //    {
                //        OfflineOrderRecord = list;
                //        list = list.Intersect(result.Data.UserOrderRecord).ToList();
                //    }
                //    var discountSettingList = await parkDiscountSettingRepo.GetList(mallID, parkID, true, list);
                //    if (discountSettingList?.Count > 0)
                //    {
                //        AllowOrderRecord = discountSettingList.Select(x => x.OrderRecord).ToList();
                //    }
                //}
                //result.Data.OfflineOrderRecord = OfflineOrderRecord;
                //result.Data.AllowOrderRecord = AllowOrderRecord;

                result.Data.BindCarSetting = GetData(bindCarSetting, bindCarInfoList);

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task<BindCarManageInfoResponse> GetBindCarManageInfo(long mallID, long parkID, long uid, string openid = "")
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");

            try
            {
                #region 验证合法性
                var park = await parkRepo.GetAsync(x => x.ID == parkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                #endregion

                #region 获取数据集
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0 /* && x.IsDel == false*/);
                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid);
                #endregion

                #region 构造返回
                result.Data = new BindCarManageInfoModel();
                result.Data.BindCarInfo = new List<BindCarModel>();



                var bindCarInfoNormalList = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1);
                foreach (var bindCarInfo in bindCarInfoNormalList)
                {
                    var authChannel = bindCarInfo.AuthChannel;
                    if (parkAuthConfig != null && parkAuthConfig.IsSupportNoPwdPay)
                    {
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay))
                        {
                            //支付宝代扣状态同步
                            var agreementStatus = await alipayParkService.AgreementQuery(car_number: bindCarInfo.PlateNo);
                            authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                        }
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                        {
                            //微信代扣状态同步 add by wulefu 2018-06-27

                            PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                            {
                                //MallId = park.MallID,
                                MallId = mallID,
                                PayTarget = 3,
                                RouteParam = new Dictionary<string, string>() { }
                            };
                            payRequest.RouteParam = new Dictionary<string, string>();
                            payRequest.RouteParam.Add("ParkID", park.ID.ToString());
                            payRequest.RouteParam.Add("parkingid", park.ID.ToString());

                            //获取微信无感支付账号信息
                            try
                            {
                                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                                if (account.Code == 1)
                                {
                                    //微信渠道
                                    WeChatPayService wechatParkService = null;
                                    if (account.Data.IsSubAccount)
                                    {
                                        wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                                    }
                                    else
                                    {
                                        wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                                    }

                                    var agreementStatus = await wechatParkService.QueryState(bindCarInfo.PlateNo);

                                    if (!string.IsNullOrEmpty(agreementStatus.Data))
                                    {
                                        result.Data.WeixinPath = agreementStatus.Data;
                                        authChannel = AuthChannel.NoChannel;
                                    }
                                    else
                                    {
                                        authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                
                            }
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WXPayPointPark))
                        {
                            var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, park.ID, bindCarInfo.PlateNo, openid);
                            authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                            result.Data.WeixinPath = agreementStatus_wx.Data;
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.CMB))
                        {
                            //招行代扣状态同步
                            CMBCarService cmbService = new CMBCarService();
                            await cmbService.GetCMBPayParam(mallID, parkID);
                            var cmsStatus = await cmbService.GetCMBBindStatus(new CMBBindInfoRequest() { MallID = mallID, PlateNo = bindCarInfo.PlateNo, UID = uid });
                            authChannel = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data.Status == CUPBindStatus.Normal ? AuthChannel.CMB : AuthChannel.NoChannel;
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.JDPAY))
                        {
                            //京东代扣状态同步
                            JDPayCarService _service = new JDPayCarService();
                            await _service.GetJDPayParam(mallID, parkID);
                            var cmsStatus = await _service.GetCUPBindStatus(new JDPayBindInfoRequest() { MallID = mallID, UID = uid });
                            authChannel = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data.Status == CUPBindStatus.Normal ? AuthChannel.JDPAY : AuthChannel.NoChannel;
                        }

                        await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.PlateNo == bindCarInfo.PlateNo && x.IsDel == false, x => x.Set(m => m.AuthChannel, authChannel));
                    }
                    result.Data.BindCarInfo.Add(new BindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                        AuthChannel = authChannel,
                    });
                }

                result.Data.IsSupportNoPwdPay = parkAuthConfig != null ? parkAuthConfig.IsSupportNoPwdPay : false;
                result.Data.AuthChannels = parkAuthConfig != null ? parkAuthConfig.AuthChannels : null;
                result.Data.IsSupportRightsPay = parkAuthConfig != null ? parkAuthConfig.IsSupportRightsPay : false;
                result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;
                result.Data.UserAllowDeductionTypes = userAuthInfo != null ? userAuthInfo.AllowDeductionTypes : new List<DeductionType>();
                result.Data.OfflineDeductionTypes = park.OfflineDeductionTypes != null ? park.OfflineDeductionTypes : new List<DeductionType>();
                result.Data.AllowDeductionTypes = result.Data.OfflineDeductionTypes.Intersect(result.Data.UserAllowDeductionTypes).ToList();
                result.Data.BindCarSetting = GetData(bindCarSetting, bindCarInfoList);

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }
        const string dfOpenId = "oMSSxt3djSzk0zH-akl7LmDx-cVY"; //超群 "oMSSxt2JKTJ-fhHzptPDRiZSWge4"; //子亮 "ojjbivgfSlXo_xG9wJbSaeegy6Os"

        public async Task<BindCarManageInfoResponse> GetBindCarWeixin(long mallID, long parkID, long uid, string openid = "", string PlateNo = "", bool needQueryState = false, bool isWXApp = false, bool isConvOpenId = false
            , string sub_openid = "")
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            try
            {
                #region 验证合法性
                //var park = await parkRepo.GetAsync(x => x.ID == parkID);
                //if (park == null)
                //{
                //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                //    return result;
                //}
                #endregion

                string res = string.Empty;

                #region 用于获取车辆的微信代扣状态，获取当前商场中一个有效的开启微信代扣的车场。
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                    var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == mallID);
                    if (AuthConfig != null && AuthConfig.Count > 0)
                    {
                        var temp = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID) && x.AuthChannels.Contains(Enum.AuthChannel.WeiXinPay)).OrderByDescending(x => x.ParkID).Select(x => x.ParkID);
                        if (temp != null)
                        {
                            parkID = temp.First();
                        }
                    }
                }
                #endregion

                #region 构造返回

                PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                {
                    MallId = mallID,
                    PayTarget = 3,
                    RouteParam = new Dictionary<string, string>() { }
                };
                payRequest.RouteParam = new Dictionary<string, string>();
                payRequest.RouteParam.Add("ParkID", parkID.ToString());
                payRequest.RouteParam.Add("parkingid", parkID.ToString());

                //获取微信无感支付账号信息
                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                if (account.Code == 1)
                {
                    //微信渠道
                    WeChatPayService wechatParkService = null;
                    //微信小程序，是否需要重新获取公众号Openid
                    //if (isConvOpenId)
                    //{
                    //    GetWxUserInfoResponse userT = await APIClient.GetInstance.GetWxUserInfoAsync(new GetWxUserInfoRequest() { MallID = mallID, UserID = uid });
                    //    if(userT.Code == 1 && userT.Data != null)
                    //    {
                    //        openid = userT.Data.Openid;
                    //        if (!string.IsNullOrWhiteSpace(sub_openid))
                    //        {
                    //            sub_openid = userT.Data.Openid;
                    //        }
                    //    }
                    //}
                    if (ConfigUtil.EnvironmentType == 0)
                    {
                        //openid = dfOpenId; //超群
                        //if (isWXApp)
                        //{
                        //    sub_openid = dfOpenId;
                        //}
                    }
                    if (account.Data.IsSubAccount)
                    {
                        wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid, sub_openid);
                    }
                    else
                    {
                        wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid, sub_openid);
                    }
                    if (needQueryState)
                    {
                        var agreementStatus = await wechatParkService.QueryState(PlateNo, isWXApp);

                        if (!string.IsNullOrEmpty(agreementStatus.Data))
                        {
                            res = agreementStatus.Data + "?";
                        }
                        else
                        {
                            res = isWXApp ? "" : "https://act.weixin.qq.com/vehicleplat/index.html?";
                        }
                    }
                    res += wechatParkService.GetBindCarWeixin(PlateNo);
                }
                result.Data = new BindCarManageInfoModel() { WeixinPath = res };
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <param name="PlateNo"></param>
        /// <param name="needQueryState"></param>
        /// <param name="isWXApp"></param>
        /// <returns></returns>
        public async Task<BindCarManageInfoResponse> GetBindCarWeixinPoint(long mallID, long parkID, long uid, string openid = "", string PlateNo = ""
            , bool needQueryState = false, bool isWXApp = false, string wxappID = "")
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();

            try
            {
                string res = string.Empty;

                #region 用于获取车辆的微信代扣状态，获取当前商场中一个有效的开启微信代扣的车场。
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                    var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == mallID);
                    if (AuthConfig != null && AuthConfig.Count > 0)
                    {
                        var temp = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID) && x.AuthChannels.Contains(Enum.AuthChannel.WXPayPointPark)).OrderByDescending(x => x.ParkID).Select(x => x.ParkID);
                        if (temp != null)
                        {
                            parkID = temp.First();
                        }
                    }
                }
                #endregion

                #region 构造返回
                if (needQueryState)
                {
                    var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, parkID, PlateNo, openid, isWXApp, wxappID);
                    //agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                    res = agreementStatus_wx.Data;
                }
                else
                {
                    res = await wxPayPonitService.GetPayParam(mallID, parkID);
                }
                result.Data = new BindCarManageInfoModel() { WeixinPath = res };
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        ///  获取绑定车牌集合（商场，用户下）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetBindCarResponse> BindCarList(long mallID, long uid)
        {
            GetBindCarResponse result = new GetBindCarResponse();
            try
            {
                var bindCarInfoList = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0 && x.IsDel == false && x.Status == 1);
                result.Data = new List<BindCarModel>();
                foreach (var bindCarInfo in bindCarInfoList)
                {
                    result.Data.Add(new BindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                    });
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetUserAuthInfoResponse> GetUserDeductionTypes(long mallID, long uid)
        {
            GetUserAuthInfoResponse result = new GetUserAuthInfoResponse();
            try
            {
                var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid);
                if (userAuthInfo != null)
                    result.Data = GetData(userAuthInfo);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下） 优惠核心2.0
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<OfflineDeductionTypesResponse> GetOfflineOrderRecordByUID(long mallID, long uid)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            result.Data = new OfflineDeductionTypesModel();
            result.Data.OrderRecordName = new Dictionary<string, string>();
            try
            {
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                }
                List<string> parkIDStrList = parkIDList.ConvertAll<string>(x => x.ToString());
                
                var res = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.GetMallRightsDiscountList(new GetDiscountSettingListRequest
                {
                    MallID = mallID,
                    BusiType = 0,
                    mallRightsType = 1
                });
                if (res.Code == 1)
                {
                    var data = res.Data;
                    if (data?.Count > 0)
                    {
                        var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid);
                        if (userAuthInfo.AllowOrderRecord?.Count > 0)
                        {
                            var userOrderRecord = userAuthInfo.AllowOrderRecord;
                            var OfflineOrderRecordTemp = data.Where(x => x.IsOpen && userOrderRecord.Contains(x.OrderRecord)).Select(x => x.OrderRecord).Distinct().ToList();
                            foreach (var item in OfflineOrderRecordTemp)
                            {
                                if (result.Data.OrderRecordName == null)
                                {
                                    result.Data.OrderRecordName = new Dictionary<string, string>();
                                }
                                var itemValue = data.Where(x => x.OrderRecord == item && parkIDStrList.Contains(x.BusiID)).FirstOrDefault();
                                if (itemValue != null)
                                {
                                    result.Data.OrderRecordName.Add(item, itemValue.DiscountName);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }


        /// <summary>
        /// 获取车场配置的抵扣（线下） 优惠核心2.0
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<OfflineDeductionTypesResponse> GetOfflineOrderRecordV3(long mallID)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            result.Data = new OfflineDeductionTypesModel();
            result.Data.OfflineOrderRecord = new List<string>();
            try
            {
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                }
                List<string> parkIDStrList = parkIDList.ConvertAll<string>(x => x.ToString());
                var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID);
                if (mallRights != null)
                {
                    result.Data.DeduContent = mallRights.DeduContent;
                }
                result.Data.DeduContent = result.Data.DeduContent ?? "您开车出场至收费亭时，将依次自动使用以上开启的权益抵扣您停车费用";
                var res = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.GetMallRightsDiscountList(new GetDiscountSettingListRequest
                {
                    MallID = mallID,
                    BusiType = 0,
                    mallRightsType = 1
                });
                if(res.Code == 1)
                {
                    var data = res.Data;
                    if(data?.Count > 0)
                    {
                        List<string> OfflineOrderRecord = new List<string>();
                        var OfflineOrderRecordTemp = data.Where(x => x.IsOpen).Select(x => x.OrderRecord).Distinct().ToList();
                        foreach (var item in OfflineOrderRecordTemp)
                        {
                            if (result.Data.OrderRecordName == null)
                            {
                                result.Data.OrderRecordName = new Dictionary<string, string>();
                            }
                            var itemValue = data.Where(x => x.OrderRecord == item && parkIDStrList.Contains(x.BusiID)).FirstOrDefault();
                            if (itemValue != null)
                            {
                                if (!OfflineOrderRecord.Contains(item))
                                {
                                    OfflineOrderRecord.Add(item);
                                }
                                result.Data.OrderRecordName.Add(item, itemValue.DiscountName);
                            }
                        }
                        result.Data.OfflineOrderRecord = OfflineOrderRecord;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<OfflineDeductionTypesResponse> GetOfflineOrderRecord(long mallID)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            result.Data = new OfflineDeductionTypesModel();
            result.Data.OfflineOrderRecord = new List<string>();
            try
            {
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                }
                var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID);
                if (mallRights != null)
                {
                    result.Data.DeduContent = mallRights.DeduContent;
                    if (mallRights.Nosec != null && mallRights.Nosec.Count > 0)
                    {
                        List<string> OrderRecords = mallRights.Nosec.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                        var discountSettingList = await parkDiscountSettingRepo.GetList(mallID, 0, null, OrderRecords);
                        if (discountSettingList?.Count > 0)
                        {
                            result.Data.OfflineOrderRecord = discountSettingList.Select(x => x.OrderRecord).Distinct().ToList();
                            foreach (var item in result.Data.OfflineOrderRecord)
                            {
                                if (result.Data.OrderRecordName == null)
                                {
                                    result.Data.OrderRecordName = new Dictionary<string, string>();
                                }
                                var itemValue = discountSettingList.Where(x => x.OrderRecord == item && parkIDList.Contains(x.PID)).FirstOrDefault();
                                if (itemValue != null)
                                {
                                    result.Data.OrderRecordName.Add(item, itemValue.DiscountName);
                                }
                               
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypes(long parkID)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                result.Data = GetData(park);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }


        /// <summary>
        /// 获取车场配置的抵扣（线下）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<OfflineDeductionTypesResponse> GetOfflineDeductionTypesByMallID(long mallID)
        {
            OfflineDeductionTypesResponse result = new OfflineDeductionTypesResponse();
            try
            {
                var res = await parkOfflineDeductionTypesRepo.GetByMallID(mallID);
                result.Data = GetData(res);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 3.0绑车动作
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<BindCarResponse> BindCarV3(long mallID, string plateNo, long uid, string openid = "", string authApplyId = "", int carInputType = 0)
        {
            var authChannel = AuthChannel.NoChannel;
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            result.Data = new BindCarModel();
            BindCarInfo bindCarInfo = new BindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
            try
            {
                #region 验证合法性
                //var park = await parkRepo.GetAsync(x => x.ID == parkID);
                //if (park == null)
                //{
                //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                //    return result;
                //}
                if (uid == 0)
                {//UID=0的情况直接返回异常
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = Code.CodeEnum.Exception.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo) && carInputType == 0)
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                #endregion

                #region 绑车上限
                //绑车上限
                DateTime start = DateTime.Now;
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
                //var bindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;&& x.IsDel == false && x.Status == 1
                var userBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);

                var bindCarSettingModel = GetData(bindCarSetting, userBindCarInfo);

                //var bindCarInfoCount = 0;
                //var bindCarsCountOfMonth = 0;
                //if (userBindCarInfo != null)
                //{
                //    var userBindCarInfoNormal = userBindCarInfo.Where(x => x.IsDel == false).ToList();
                //    bindCarInfoCount = userBindCarInfoNormal.Count;

                //    var bindCarsOfMonth = userBindCarInfo.Where(x => x.CreateTime.Year == DateTime.Now.Year && x.CreateTime.Month == DateTime.Now.Month);
                //    bindCarsCountOfMonth = bindCarsOfMonth != null ? bindCarsOfMonth.Count() : 0;
                //}
                if (bindCarSettingModel.BindCarCount >= bindCarSettingModel.BindCarNumber)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarLimit.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarLimit.GetDesc();
                    return result;
                }
                #endregion

                #region 判重
                //判重
                bool isExitInfo = false;
                var oldBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo);
                if (oldBindCarInfo != null && oldBindCarInfo.Count > 0)
                {
                    isExitInfo = true;
                    if (oldBindCarInfo.Exists(x => x.IsDel == false && x.Status == 1))
                    {
                        // 已绑定的提供相应信息
                        var usedInfo = oldBindCarInfo.First(x => x.IsDel == false && x.Status == 1);
                        var mobile = usedInfo.Mobile;
                        string tel = string.Empty;
                        if (string.IsNullOrWhiteSpace(mobile))
                        {
                            // 查询手机号
                            try
                            {
                                //获取会员卡
                                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                                mobile = mallCardRes.Mobile;
                            }
                            catch { }
                        }

                        // 查询商场, Common里没有相关客服电话接口
                        try
                        {
                            var mallInfoNew = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                            {
                                MallID = mallID
                            });
                            if (mallInfoNew.Code == 1 && mallInfoNew.Data != null)
                            {
                                tel = mallInfoNew.Data.Telphone;
                            }
                        }
                        catch { }
                        result.Code = Mc.Park.Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.BindCarExist.GetDesc();
                        result.Data = new BindCarModel()
                        {
                            Mobile = CommonUtil.MaskPhone(mobile),
                            Tel = tel
                        };
                        return result;
                    }
                }

                if (bindCarSettingModel.NumberLimited > 0 && bindCarSettingModel.SurplusTimesOfMonth <= 0)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetDesc();
                    return result;
                }

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                #region 代扣状态(占不考虑双开)

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null && parkList.Count > 0)
                {
                    pid = parkList[0].ID;
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == pid);
                    if (parkAuthConfig != null)
                    {
                        list = parkAuthConfig.AuthChannels;
                    }
                }

                #endregion

                //代扣状态
                // var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
                //if (parkAuthConfig != null)
                if (list.Count > 0)
                {
                    //if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.AliPay))
                    if (list.Contains(Enum.AuthChannel.AliPay))
                    {//支付宝有接口可以取代扣状态
                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: plateNo);
                        authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                    }
                    //if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.WeiXinPay))
                    if (list.Contains(Enum.AuthChannel.WeiXinPay))
                    {//微信没有相关接口取代扣状态

                        PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                        {
                            MallId = mallID,
                            PayTarget = 3,
                            RouteParam = new Dictionary<string, string>() { }
                        };
                        payRequest.RouteParam = new Dictionary<string, string>();
                        payRequest.RouteParam.Add("ParkID", pid.ToString());
                        payRequest.RouteParam.Add("parkingid", pid.ToString());

                        //获取微信无感支付账号信息
                        var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                        if (account.Code == 1)
                        {
                            //微信渠道
                            WeChatPayService wechatParkService = null;
                            if (account.Data.IsSubAccount)
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                            }
                            else
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                            }

                            var agreementStatus = await wechatParkService.QueryState(plateNo);
                            if (!string.IsNullOrEmpty(agreementStatus.Data))
                            {
                                result.Data.PlateNo = agreementStatus.Data;
                                authChannel = AuthChannel.NoChannel;
                            }
                            else
                            {
                                authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                            }

                            //authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                            //if (!string.IsNullOrEmpty(agreementStatus.Data))//agreementStatus.Data当前只存path，因为用户可能已开通车主平台，但是当前车牌没有在微信车主平台绑定到该用户上
                            //{
                            //    result.Data.PlateNo = agreementStatus.Data;//存放微信返回的跳转地址
                            //}
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.WXPayPointPark))
                    {
                        var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, pid, plateNo, openid);
                        authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                        result.Data.PlateNo = agreementStatus_wx.Data;
                    }

                    if (list.Contains(Enum.AuthChannel.CMB))
                    {//招行代扣状态同步
                        CMBCarService cmbService = new CMBCarService();
                        await cmbService.GetCMBPayParam(mallID, pid);
                        var cmsStatus = await cmbService.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                        {
                            await cmbService.PostCMBBind(new PostCMBBindRequest() { MallID = mallID, UID = uid, PlateNo = plateNo
                                , Mobile = (user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "")  });
                            authChannel = AuthChannel.CMB;
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.JDPAY))
                    {
                        JDPayCarService _service = new JDPayCarService();
                        await _service.GetJDPayParam(mallID, pid);
                        var cmsStatus = await _service.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null)
                        {
                            if (cmsStatus.Data == "Y")
                            {
                                await _service.PostJDPayBind(new PostJDPayBindRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.JDPAY;
                            }
                            else
                            {
                                await _service.DelJDPayBind(new JDPayBindInfoRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.NoChannel;
                            }
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }
                }
                #endregion

                

                //if (isExitInfo)
                //{
                //    //记录存在修改状态
                //    await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.PlateNo == plateNo, x => x.Set(m => m.IsDel, false)
                //    .Set(m => m.Status, 1)
                //    .Set(m => m.UID, uid).Set(m => m.UserName, (user.Data != null ? user.Data.UserName : ""))
                //    .Set(m => m.Mobile, (mallCardRes != null ? mallCardRes.Mobile : ""))
                //    .Set(m => m.CardNo, (user.Data != null ? mallCardRes.CardNo : ""))
                //    .Set(m => m.CardID, (user.Data != null ? mallCardRes.RefID : ""))
                //    .Set(m => m.UpdateTime, DateTime.Now)
                //    , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                //    result.Data.AuthChannel = authChannel;
                //    return result;
                //}

                bindCarInfo.PlateNo = plateNo;
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = uid;
                //bindCarInfo.AuthChannel = authChannel;
                bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                bindCarInfo.AuthApplyId = authApplyId ?? "";
                bindCarInfo.CarInputType = carInputType;
                await bindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);

                //绑车相关处理
                await BindCarInfoHandle(mallID, plateNo, uid, list, bindCarInfo.CardNo, bindCarInfo.Mobile, bindCarInfo.UserName, bindCarInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), bindCarInfo.AuthApplyId, bindCarInfo.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Data.AuthChannel = authChannel;
            return result;
        }

        public async Task BindCarInfoHandle(long mallID, string plateNo, long uid, List<AuthChannel> list
            , string cardNo, string mobile, string name, string bindTime, string authApplyId, string bindTime1, bool useNow = true, int carInputType = 0)
        {
            //订阅入队
            try
            {
                BindCarPubMsgModel bindCarPubMsgModel = new BindCarPubMsgModel
                {
                    MallID = mallID,
                    PlateNo = plateNo,
                    Time = useNow ? DateTime.Now : DateTime.Parse(bindTime),
                    UID = uid,
                    Action = 1,
                    CarType = CommonUtil.GetCarType(plateNo).GetValue(),
                    CarInputType = carInputType
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(bindCarPubMsgModel, ConfigUtil.RabbitMq_BindCar_RouteKey, ConfigUtil.RabbitMq_BindCar);
            }
            catch { }

            try
            {
                StringBuilder rights = new StringBuilder();
                list.ForEach((item) =>
                {
                    if (item != AuthChannel.RightsPay)
                    {
                        rights.AppendFormat($"{item.GetDesc()},");
                    }
                });
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    UID = uid,
                    PlateNo = plateNo,
                    Type = EventUnitType.BindCar,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        CardNo = cardNo,
                        Mobile = mobile,
                        Name = name,
                        BindTime = bindTime1,
                        Rights = rights.ToString().TrimEnd(','),
                        AuthApplyId = authApplyId
                    })
                }); ;
            }
            catch{}
        }

        #region 定制绑车

        /// <summary>
        /// 3.0绑车动作
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<BindCarResponse> BindCarCustom(long mallID, string plateNo, long uid, DateTime bindCarTime, string openid = "", string authApplyId = "", int carInputType = 0)
        {
            var authChannel = AuthChannel.NoChannel;
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            result.Data = new BindCarModel();
            BindCarInfo bindCarInfo = new BindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
            try
            {
                #region 验证合法性
                if (uid == 0)
                {//UID=0的情况直接返回异常
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = Code.CodeEnum.Exception.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo) && carInputType == 0)
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                #endregion

                #region 绑车上限
                //绑车上限
                DateTime start = DateTime.Now;
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
             
                var userBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);

                var bindCarSettingModel = GetData(bindCarSetting, userBindCarInfo);
                if (bindCarSettingModel.BindCarCount >= bindCarSettingModel.BindCarNumber)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarLimit.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarLimit.GetDesc();
                    return result;
                }
                #endregion

                #region 判重
                //判重
                bool isExitInfo = false;
                var oldBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo);
                if (oldBindCarInfo != null && oldBindCarInfo.Count > 0)
                {
                    isExitInfo = true;
                    if (oldBindCarInfo.Exists(x => x.IsDel == false && x.Status == 1))
                    {
                        result.Code = Mc.Park.Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.BindCarExist.GetDesc();
                        return result;
                    }
                }

                if (bindCarSettingModel.NumberLimited > 0 && bindCarSettingModel.SurplusTimesOfMonth <= 0)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetDesc();
                    return result;
                }

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                #region 代扣状态(占不考虑双开)

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null && parkList.Count > 0)
                {
                    pid = parkList[0].ID;
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == pid);
                    if (parkAuthConfig != null)
                    {
                        list = parkAuthConfig.AuthChannels;
                    }
                }

                #endregion

                //代扣状态
                if (list.Count > 0)
                {
                    if (list.Contains(Enum.AuthChannel.AliPay))
                    {//支付宝有接口可以取代扣状态
                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: plateNo);
                        authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                    }
                    if (list.Contains(Enum.AuthChannel.WeiXinPay))
                    {//微信没有相关接口取代扣状态

                        PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                        {
                            MallId = mallID,
                            PayTarget = 3,
                            RouteParam = new Dictionary<string, string>() { }
                        };
                        payRequest.RouteParam = new Dictionary<string, string>();
                        payRequest.RouteParam.Add("ParkID", pid.ToString());
                        payRequest.RouteParam.Add("parkingid", pid.ToString());

                        //获取微信无感支付账号信息
                        var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                        if (account.Code == 1)
                        {
                            //微信渠道
                            WeChatPayService wechatParkService = null;
                            if (account.Data.IsSubAccount)
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                            }
                            else
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                            }

                            var agreementStatus = await wechatParkService.QueryState(plateNo);
                            if (!string.IsNullOrEmpty(agreementStatus.Data))
                            {
                                result.Data.PlateNo = agreementStatus.Data;
                                authChannel = AuthChannel.NoChannel;
                            }
                            else
                            {
                                authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                            }
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.WXPayPointPark))
                    {
                        var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, pid, plateNo, openid);
                        authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                        result.Data.PlateNo = agreementStatus_wx.Data;
                    }

                    if (list.Contains(Enum.AuthChannel.CMB))
                    {//招行代扣状态同步
                        CMBCarService cmbService = new CMBCarService();
                        await cmbService.GetCMBPayParam(mallID, pid);
                        var cmsStatus = await cmbService.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                        {
                            await cmbService.PostCMBBind(new PostCMBBindRequest()
                            {
                                MallID = mallID,
                                UID = uid,
                                PlateNo = plateNo
                                ,
                                Mobile = (user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "")
                            });
                            authChannel = AuthChannel.CMB;
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.JDPAY))
                    {
                        JDPayCarService _service = new JDPayCarService();
                        await _service.GetJDPayParam(mallID, pid);
                        var cmsStatus = await _service.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null)
                        {
                            if (cmsStatus.Data == "Y")
                            {
                                await _service.PostJDPayBind(new PostJDPayBindRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.JDPAY;
                            }
                            else
                            {
                                await _service.DelJDPayBind(new JDPayBindInfoRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.NoChannel;
                            }
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }
                }
                #endregion

                bindCarInfo.PlateNo = plateNo;
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = uid;
                //bindCarInfo.AuthChannel = authChannel;
                bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                bindCarInfo.AuthApplyId = authApplyId ?? "";
                bindCarInfo.CarInputType = carInputType;
                bindCarInfo.CreateTime = bindCarTime;
                await bindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);

                //绑车相关处理
                await BindCarInfoHandle(mallID, plateNo, uid, list, bindCarInfo.CardNo, bindCarInfo.Mobile, bindCarInfo.UserName, bindCarInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), bindCarInfo.AuthApplyId, bindCarInfo.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"), false, bindCarInfo.CarInputType);

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Data.AuthChannel = authChannel;
            return result;
        }



        /// <summary>
        /// 3.0绑车动作 - 去除月更换
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<BindCarResponse> BindCarCustomV1(long mallID, string plateNo, long uid, DateTime bindCarTime, string openid = "", string authApplyId = "", int carInputType = 0)
        {
            var authChannel = AuthChannel.NoChannel;
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            result.Data = new BindCarModel();
            BindCarInfo bindCarInfo = new BindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
            try
            {
                #region 验证合法性
                if (uid == 0)
                {//UID=0的情况直接返回异常
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = Code.CodeEnum.Exception.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo) && carInputType == 0)
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                #endregion

                #region 绑车上限
                //绑车上限
                DateTime start = DateTime.Now;
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");

                var userBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);

                var bindCarSettingModel = GetData(bindCarSetting, userBindCarInfo);
                
                #endregion

                #region 判重
                //判重
                bool isExitInfo = false;
                var oldBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo);
                if (oldBindCarInfo != null && oldBindCarInfo.Count > 0)
                {
                    isExitInfo = true;
                    if (oldBindCarInfo.Exists(x => x.IsDel == false && x.Status == 1))
                    {
                        result.Code = Mc.Park.Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.BindCarExist.GetDesc();
                        return result;
                    }
                }

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                #region 代扣状态(占不考虑双开)

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null && parkList.Count > 0)
                {
                    pid = parkList[0].ID;
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == pid);
                    if (parkAuthConfig != null)
                    {
                        list = parkAuthConfig.AuthChannels;
                    }
                }

                #endregion

                #endregion

                bindCarInfo.PlateNo = plateNo;
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = uid;
                bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                bindCarInfo.AuthApplyId = authApplyId ?? "";
                bindCarInfo.CarInputType = carInputType;
                bindCarInfo.CreateTime = bindCarTime;
                await bindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);

                //绑车相关处理
                await BindCarInfoHandle(mallID, plateNo, uid, list, bindCarInfo.CardNo, bindCarInfo.Mobile, bindCarInfo.UserName, bindCarInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), bindCarInfo.AuthApplyId, bindCarInfo.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"), false, bindCarInfo.CarInputType);

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Data.AuthChannel = authChannel;
            return result;
        }

        #endregion


        #region 定制绑车刷数据


        public async Task<BindCarResponse> BindCarCustomType(long mallID, string plateNo, long uid, DateTime bindCarTime, int operateType)
        {
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            if (operateType == 0)
            {
                await BindCarCustomTemp(mallID, plateNo, uid, bindCarTime);
            }
            else
            {
                await UnBindCarTemp(mallID, uid, plateNo, bindCarTime);
            }
            return result;
        }

        /// <summary>
        /// 绑车动作
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<BindCarResponse> BindCarCustomTemp(long mallID, string plateNo, long uid, DateTime bindCarTime, string openid = "", string authApplyId = "")
        {
            var authChannel = AuthChannel.NoChannel;
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            result.Data = new BindCarModel();
            BindCarInfo bindCarInfo = new BindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
            try
            {
                #region 验证合法性
                if (uid == 0)
                {//UID=0的情况直接返回异常
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = Code.CodeEnum.Exception.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo))
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                #region 代扣状态(占不考虑双开)

                #region 用于获取车辆的代扣状态，获取当前商场中一个有效的车场的代扣情况。
                List<AuthChannel> list = new List<AuthChannel>();
                long pid = 0;
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null && parkList.Count > 0)
                {
                    pid = parkList[0].ID;
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == pid);
                    if (parkAuthConfig != null)
                    {
                        list = parkAuthConfig.AuthChannels;
                    }
                }

                #endregion

                //代扣状态
                if (list.Count > 0)
                {
                    if (list.Contains(Enum.AuthChannel.AliPay))
                    {//支付宝有接口可以取代扣状态
                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: plateNo);
                        authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                    }
                    if (list.Contains(Enum.AuthChannel.WeiXinPay))
                    {//微信没有相关接口取代扣状态

                        PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                        {
                            MallId = mallID,
                            PayTarget = 3,
                            RouteParam = new Dictionary<string, string>() { }
                        };
                        payRequest.RouteParam = new Dictionary<string, string>();
                        payRequest.RouteParam.Add("ParkID", pid.ToString());
                        payRequest.RouteParam.Add("parkingid", pid.ToString());

                        //获取微信无感支付账号信息
                        var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                        if (account.Code == 1)
                        {
                            //微信渠道
                            WeChatPayService wechatParkService = null;
                            if (account.Data.IsSubAccount)
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                            }
                            else
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                            }

                            var agreementStatus = await wechatParkService.QueryState(plateNo);
                            if (!string.IsNullOrEmpty(agreementStatus.Data))
                            {
                                result.Data.PlateNo = agreementStatus.Data;
                                authChannel = AuthChannel.NoChannel;
                            }
                            else
                            {
                                authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                            }
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.WXPayPointPark))
                    {
                        var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, pid, plateNo, openid);
                        authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                        result.Data.PlateNo = agreementStatus_wx.Data;
                    }

                    if (list.Contains(Enum.AuthChannel.CMB))
                    {//招行代扣状态同步
                        CMBCarService cmbService = new CMBCarService();
                        await cmbService.GetCMBPayParam(mallID, pid);
                        var cmsStatus = await cmbService.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                        {
                            await cmbService.PostCMBBind(new PostCMBBindRequest()
                            {
                                MallID = mallID,
                                UID = uid,
                                PlateNo = plateNo
                                ,
                                Mobile = (user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "")
                            });
                            authChannel = AuthChannel.CMB;
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }

                    if (list.Contains(Enum.AuthChannel.JDPAY))
                    {
                        JDPayCarService _service = new JDPayCarService();
                        await _service.GetJDPayParam(mallID, pid);
                        var cmsStatus = await _service.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null)
                        {
                            if (cmsStatus.Data == "Y")
                            {
                                await _service.PostJDPayBind(new PostJDPayBindRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.JDPAY;
                            }
                            else
                            {
                                await _service.DelJDPayBind(new JDPayBindInfoRequest() { MallID = mallID, UID = uid });
                                authChannel = AuthChannel.NoChannel;
                            }
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }
                }
                #endregion

                var oldBindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && !x.IsDel);
                if (oldBindCarInfo != null)
                {
                    await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == oldBindCarInfo.ID, x => x.Set(m => m.CreateTime, bindCarTime));
                }
                else
                {
                    bindCarInfo.PlateNo = plateNo;
                    bindCarInfo.MallID = mallID;
                    bindCarInfo.UID = uid;
                    //bindCarInfo.AuthChannel = authChannel;
                    bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                    bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                    bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                    bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                    bindCarInfo.AuthApplyId = authApplyId ?? "";
                    bindCarInfo.CreateTime = bindCarTime;
                    await bindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);
                }

                //绑车相关处理
                await BindCarInfoHandle(mallID, plateNo, uid, list, bindCarInfo.CardNo, bindCarInfo.Mobile, bindCarInfo.UserName, bindCarInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), bindCarInfo.AuthApplyId, bindCarInfo.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"), false);

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Data.AuthChannel = authChannel;
            return result;
        }


        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<UnBindCarResponse> UnBindCarTemp(long mallID, long UID, string plateNo, DateTime bindCarTime)
        {
            UnBindCarResponse result = new UnBindCarResponse() { Code = 1 };
            if (string.IsNullOrEmpty(plateNo))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                var plateNos = plateNo.TrimEnd(',').Split(',');
                ///车牌号判断
                if (plateNos.Length == 1 && !CommonUtil.IsVehicleNumber(plateNos[0]))
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }
                for (int i = 0; i < plateNos.Length && i < 50; i++)
                {
                    var model = await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.UID == UID && x.PlateNo == plateNos[i] & x.IsDel == false, x => x.Set(m => m.IsDel, true).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.UnBindType, 1).Set(m => m.Updator, UID.ToString()).Set(m => m.UpdatorID, UID));

                    // 删除车主平台数据
                    await DelBindInfo(mallID, UID, plateNos[i]);

                    if (model != null)
                    {
                        await UnBindCarInfoHandle(mallID, plateNos[i], UID, model, bindCarTime);
                    }

                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 绑车 已废弃
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BindCarResponse> BindCar(long mallID, long parkID, string plateNo, long uid, string openid = "")
        {
            var authChannel = AuthChannel.NoChannel;
            BindCarResponse result = new BindCarResponse() { Code = 1 };
            result.Data = new BindCarModel();
            BindCarInfo bindCarInfo = new BindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
            try
            {
                #region 验证合法性
                var park = await parkRepo.GetAsync(x => x.ID == parkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo))
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }
                #endregion

                #region 绑车上限
                //绑车上限
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                //var bindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1; && x.IsDel == false && x.Status == 1
                var userBindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);

                var bindCarSettingModel = GetData(bindCarSetting, userBindCarInfo);

                //var bindCarInfoCount = 0;
                //var bindCarsCountOfMonth = 0;
                //if (userBindCarInfo != null)
                //{
                //    var userBindCarInfoNormal = userBindCarInfo.Where(x => x.IsDel == false).ToList();
                //    bindCarInfoCount = userBindCarInfoNormal.Count;

                //    var bindCarsOfMonth = userBindCarInfo.Where(x => x.CreateTime.Year == DateTime.Now.Year && x.CreateTime.Month == DateTime.Now.Month);
                //    bindCarsCountOfMonth = bindCarsOfMonth != null ? bindCarsOfMonth.Count() : 0;
                //}
                if (bindCarSettingModel.BindCarCount >= bindCarSettingModel.BindCarNumber)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarLimit.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarLimit.GetDesc();
                    return result;
                }
                #endregion

                #region 判重
                //判重
                bool isExitInfo = false;
                var oldBindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);
                if (oldBindCarInfo != null)
                {
                    isExitInfo = true;
                    if (oldBindCarInfo.IsDel == false && oldBindCarInfo.Status == 1)
                    {
                        result.Code = Mc.Park.Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.BindCarExist.GetDesc();
                        return result;
                    }
                }


                if (bindCarSettingModel.NumberLimited > 0 && bindCarSettingModel.SurplusTimesOfMonth <= 0)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarTimesLimitOfMonth.GetDesc();
                    return result;
                }

                //if (isExitInfo)
                //{
                //    //记录存在修改状态
                //    await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.PlateNo == plateNo, x => x.Set(m => m.IsDel, false).Set(m => m.Status, 1).Set(m => m.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                //    return result;
                //}

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                #region 代扣状态(占不考虑双开)

                //代扣状态
                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
                if (parkAuthConfig != null)
                {
                    if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.AliPay))
                    {//支付宝有接口可以取代扣状态
                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: plateNo);
                        authChannel = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                    }
                    if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.WeiXinPay))
                    {//微信没有相关接口取代扣状态

                        PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                        {
                            MallId = mallID,
                            PayTarget = 3,
                            RouteParam = new Dictionary<string, string>() { }
                        };
                        payRequest.RouteParam = new Dictionary<string, string>();
                        payRequest.RouteParam.Add("ParkID", park.ID.ToString());
                        payRequest.RouteParam.Add("parkingid", park.ID.ToString());

                        //获取微信无感支付账号信息
                        var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                        if (account.Code == 1)
                        {
                            //微信渠道
                            WeChatPayService wechatParkService = null;
                            if (account.Data.IsSubAccount)
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId, openid);
                            }
                            else
                            {
                                wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "", openid);
                            }

                            var agreementStatus = await wechatParkService.QueryState(plateNo);
                            authChannel = agreementStatus.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                            if (!string.IsNullOrEmpty(agreementStatus.Data))//agreementStatus.Data当前只存path，因为用户可能已开通车主平台，但是当前车牌没有在微信车主平台绑定到该用户上
                            {
                                result.Data.PlateNo = agreementStatus.Data;//存放微信返回的跳转地址
                            }
                        }
                    }

                    if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.WXPayPointPark))
                    {
                        var agreementStatus_wx = await wxPayPonitService.QueryState(mallID, park.ID, plateNo, openid);
                        authChannel = agreementStatus_wx.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                        result.Data.PlateNo = agreementStatus_wx.Data;
                    }

                    if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.CMB))
                    {
                        //招行代扣状态同步
                        CMBCarService cmbService = new CMBCarService();
                        await cmbService.GetCMBPayParam(mallID, parkID);
                        var cmsStatus = await cmbService.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                        {
                            await cmbService.PostCMBBind(new PostCMBBindRequest() { MallID = mallID, UID = uid, PlateNo = plateNo
                            ,Mobile = (user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "")});
                            authChannel = AuthChannel.CMB;
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }

                    if (parkAuthConfig.AuthChannels.Contains(Enum.AuthChannel.JDPAY))
                    {
                        JDPayCarService _service = new JDPayCarService();
                        await _service.GetJDPayParam(mallID, parkID);
                        var cmsStatus = await _service.QueryState(mallID, uid);
                        //此处和其他地方不同，需要多增加一条车主平台记录
                        if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                        {
                            await _service.PostJDPayBind(new PostJDPayBindRequest() { MallID = mallID, UID = uid });
                            authChannel = AuthChannel.JDPAY;
                        }
                        else
                        {
                            authChannel = AuthChannel.NoChannel;
                        }
                    }
                }
                #endregion


                bindCarInfo.PlateNo = plateNo;
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = uid;
                bindCarInfo.AuthChannel = authChannel;
                bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                await bindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            result.Data.AuthChannel = authChannel;
            return result;
        }

        /// <summary>
        /// 绑用户权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BindUserAuthInfoResponse> BindUserDeductionTypes(long mallID, long uid, string deductionTypes)
        {
            BindUserAuthInfoResponse result = new BindUserAuthInfoResponse() { Code = 1 };
            UserAuthInfo userAuthInfo = new UserAuthInfo();
            List<DeductionType> listDeductionType = null;

            try
            {
                if (!string.IsNullOrEmpty(deductionTypes))
                {
                    listDeductionType = JsonConvert.DeserializeObject<List<DeductionType>>(deductionTypes);
                }

                if (!await userAuthInfoRepo.ExistsAsync(x => x.MallID == mallID && /*x.ParkID == parkID &&*/ x.UID == uid))
                {
                    userAuthInfo.UID = uid;
                    userAuthInfo.MallID = mallID;
                    //userAuthInfo.ParkID = parkID;
                    userAuthInfo.CreateTime = DateTime.Now;
                    userAuthInfo.AllowDeductionTypes = listDeductionType;
                    await userAuthInfoRepo.InsertAsync(userAuthInfo);
                }
                else
                {
                    await userAuthInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID /*&& x.ParkID == parkID*/ && x.UID == uid, x => x.Set(m => m.AllowDeductionTypes, listDeductionType).Set(m => m.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }


        /// <summary>
        /// 绑用户权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BindUserAuthInfoResponse> BindUserDeductionTypesV3(long mallID, long uid, string deductionTypes)
        {
            BindUserAuthInfoResponse result = new BindUserAuthInfoResponse() { Code = 1 };
            UserAuthInfo userAuthInfo = new UserAuthInfo();
            List<string> listDeductionType = null;

            try
            {
                if (!string.IsNullOrEmpty(deductionTypes))
                {
                    listDeductionType = JsonConvert.DeserializeObject<List<string>>(deductionTypes);
                }

                var exitModel = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && /*x.ParkID == parkID &&*/ x.UID == uid);
                if (exitModel == null)
                {
                    userAuthInfo.UID = uid;
                    userAuthInfo.MallID = mallID;
                    userAuthInfo.CreateTime = DateTime.Now;
                    userAuthInfo.AllowOrderRecord = listDeductionType;
                    await userAuthInfoRepo.InsertAsync(userAuthInfo);
                }
                else
                {
                    await UpdateUserpPDepductionTypes(exitModel, listDeductionType);
                }
                //if (!await userAuthInfoRepo.ExistsAsync(x => x.MallID == mallID && /*x.ParkID == parkID &&*/ x.UID == uid))
                //{
                //    userAuthInfo.UID = uid;
                //    userAuthInfo.MallID = mallID;
                //    //userAuthInfo.ParkID = parkID;
                //    userAuthInfo.CreateTime = DateTime.Now;
                //    //userAuthInfo.AllowDeductionTypes = listDeductionType;
                //    userAuthInfo.AllowOrderRecord = listDeductionType;
                //    await userAuthInfoRepo.InsertAsync(userAuthInfo);
                //}
                //else
                //{
                //    await userAuthInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID /*&& x.ParkID == parkID*/ && x.UID == uid, x => x.Set(m => m.AllowOrderRecord, listDeductionType).Set(m => m.UpdateTime, DateTime.Now));
                //}
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 用户授权记录更改，并记日志
        /// </summary>
        /// <param name="model"></param>
        /// <param name="listDeductionType"></param>
        /// <returns></returns>
        private async Task UpdateUserpPDepductionTypes(UserAuthInfo model, List<string> listDeductionType)
        {
            try
            {
                // 修改日志
                await parkUserOperateLogRepo.InsertAsync(new ParkUserOperateLog()
                {
                    MallID = model.MallID,
                    OpeprateName = model.UID.ToString(),
                    OldContent = JsonConvert.SerializeObject(model),
                    NewContent = String.Join(",", listDeductionType.ToArray()),
                    CreateTime = DateTime.Now,
                    RefID = model.ID,
                    Method = nameof(UserAuthInfo)
                });
            }
            catch { }
            finally
            {
                await userAuthInfoRepo.FindOneAndUpdateAsync(x => x.ID == model.ID,
                    x => x.Set(m => m.AllowOrderRecord, listDeductionType).Set(m => m.UpdateTime, DateTime.Now));
            }

        }

        /// <summary>
        /// 删除车主平台数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        private async Task DelBindInfo(long mallID, long UID, string plateNo)
        {
            //招行车主平台要删除绑定关系
            CMBCarService carService = new CMBCarService();
            await carService.DelCMBBind(new CMBBindInfoRequest() { MallID = mallID, UID = UID, PlateNo = plateNo });

            //京东车主平台要删除绑定关系  京东不做删除操作
            //JDPayCarService _jdcarService = new JDPayCarService();
            //await _jdcarService.DelJDPayBind(new JDPayBindInfoRequest() { MallID = mallID, UID = UID });
        }

        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<UnBindCarResponse> UnBindCar(long mallID, long UID, string plateNo, int carInputType = 0, int unbindType = 1)
        {
            UnBindCarResponse result = new UnBindCarResponse() { Code = 1 };
            if (string.IsNullOrEmpty(plateNo))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                var plateNos = plateNo.TrimEnd(',').Split(',');
                ///车牌号判断
                if (plateNos.Length == 1 && !CommonUtil.IsVehicleNumber(plateNos[0]) && carInputType == 0)
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }
                for (int i = 0; i < plateNos.Length && i < 50; i++)
                {
                    var model = await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.UID == UID && x.PlateNo == plateNos[i] & x.IsDel == false, x => x.Set(m => m.IsDel, true).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.UnBindType, unbindType).Set(m => m.Updator, UID.ToString()).Set(m => m.UpdatorID, UID));

                    // 删除车主平台数据
                    await DelBindInfo(mallID, UID, plateNos[i]);

                    if (model != null)
                    {
                        await UnBindCarInfoHandle(mallID, plateNos[i], UID, model);
                    }
                    
                }
                //string bindCarRecMsgModel = null;
                //var recivedResult = RabbitMqHelper.RabbitClient.Recived<string>(ConfigUtil.RabbitMq_UnBindCar_RouteKey, (msg) =>{
                //    bindCarRecMsgModel = msg;
                //    return true;
                //});
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task UnBindCarInfoHandle(long mallID, string plateNo, long uid, BindCarInfo bindCarInfo, DateTime? unBindTime = null)
        {
            try
            {
                //订阅入队
                BindCarPubMsgModel bindCarPubMsgModel = new BindCarPubMsgModel
                {
                    MallID = mallID,
                    PlateNo = plateNo,
                    Time = unBindTime.HasValue ? unBindTime.Value : DateTime.Now,
                    UID = uid,
                    Action = 2,
                    CarType = CommonUtil.GetCarType(plateNo).GetValue(),
                    CarInputType = bindCarInfo.CarInputType
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(bindCarPubMsgModel, ConfigUtil.RabbitMq_BindCar_RouteKey, ConfigUtil.RabbitMq_BindCar);
            }
            catch { }

            try
            {
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    UID = uid,
                    PlateNo = plateNo,
                    Type = EventUnitType.UnbindCar,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        CardNo = bindCarInfo.CardNo,
                        Mobile = bindCarInfo.Mobile,
                        Name = bindCarInfo.UserName,
                        UnbindTime = unBindTime.HasValue ? unBindTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"),
                        Type = "1",
                        Reason = "",
                        AuthApplyId = bindCarInfo.AuthApplyId
                    })
                });
            }
            catch { }
        }

        /// <summary>
        /// 招行车主平台解绑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<UnBindCarResponse> UnBindCarCMB(long mallID, long UID, string plateNo)
        {
            UnBindCarResponse result = new UnBindCarResponse() { Code = 1 };
            if (string.IsNullOrEmpty(plateNo))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                var plateNos = plateNo.TrimEnd(',').Split(',');
                for (int i = 0; i < plateNos.Length && i < 50; i++)
                {
                    //招行车主平台要删除绑定关系
                    CMBCarService carService = new CMBCarService();
                    await carService.DelCMBBind(new CMBBindInfoRequest() { MallID = mallID, UID = UID, PlateNo = plateNo });
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取绑定相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetBindCarSettingResponse> GetBindCarSetting(long mallID)
        {
            GetBindCarSettingResponse result = new GetBindCarSettingResponse();
            try
            {
                var bindCarSetting = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                result.Data = GetData(bindCarSetting);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取商场高级配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ParkAuthConfigResponse> GetAuthConfig_min(long mallID)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            result.Data = new ParkAuthConfigModel();
            result.Data.AuthChannels = new List<AuthChannel>();
            result.Data.AuthInfos = new List<AuthInfo>();
            result.Data.pidList = new List<long>();
            try
            {
                List<long> parkIDList = new List<long>();

                var start = DateTime.Now;
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                var end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                    result.Data.IsSupportSpecailRegion = parkList.Exists(x => x.IsSupportSpecailRegion);
                }
                var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == mallID);
                if (AuthConfig != null && AuthConfig.Count > 0)
                {
                    result.Data.IsSupportNoPwdPay = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID)).Select(x => x.IsSupportNoPwdPay).FirstOrDefault();
                    result.Data.IsSupportRightsPay = AuthConfig.Where(x => x.IsSupportRightsPay == true && parkIDList.Contains(x.ParkID)).Select(x => x.IsSupportRightsPay).FirstOrDefault();
                    var temp = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID)).OrderByDescending(x => x.ParkID);//.Select(x => x.AuthChannels);
                    foreach (var item in temp)
                    {
                        result.Data.AuthChannels.AddRange(item.AuthChannels);
                        result.Data.pidList.Add(item.ParkID);
                    }
                    result.Data.AuthChannels = result.Data.AuthChannels.Distinct().ToList();
                    if (result.Data.AuthChannels?.Count > 0)
                    {
                        var MallPayChannelTupe = await mallPayChannelRepo.GetList(result.Data.AuthChannels);
                        if (MallPayChannelTupe.Item1?.Count > 0)
                        {
                            var listOrder = await GetAuthOrder(mallID, result.Data.AuthChannels);
                            listOrder.ForEach(o =>
                            {
                                var item = MallPayChannelTupe.Item1.Where(x => x.Auth == o).FirstOrDefault();
                                if(item != null)
                                {
                                    result.Data.AuthInfos.Add(new AuthInfo()
                                    {
                                        Auth = item.Auth,
                                        Name = !string.IsNullOrWhiteSpace(item.Name) ? item.Name : item.Auth.GetDesc(),
                                        DiscountDesc = item.Desc ?? ""
                                    });
                                }
                            });
                        }
                        else
                        {
                            result.Data.AuthChannels.ForEach(x => {
                                result.Data.AuthInfos.Add(new AuthInfo()
                                {
                                    Auth = x,
                                    Name = x.GetDesc(),
                                    DiscountDesc = ""
                                });
                            });
                        }
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取商场高级配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ParkAuthConfigResponse> GetAuthConfig(long mallID)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            result.Data = new ParkAuthConfigModel();
            result.Data.AuthChannels = new List<AuthChannel>();
            result.Data.pidList = new List<long>();
            try
            {
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                }
                var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == mallID);
                if (AuthConfig != null && AuthConfig.Count > 0)
                {
                    result.Data.IsSupportNoPwdPay = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID)).Select(x => x.IsSupportNoPwdPay).FirstOrDefault();
                    result.Data.IsSupportRightsPay = AuthConfig.Where(x => x.IsSupportRightsPay == true && parkIDList.Contains(x.ParkID)).Select(x => x.IsSupportRightsPay).FirstOrDefault();
                    var temp = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID)).OrderByDescending(x => x.ParkID);//.Select(x => x.AuthChannels);
                    foreach (var item in temp)
                    {
                        result.Data.AuthChannels.AddRange(item.AuthChannels);
                        result.Data.pidList.Add(item.ParkID);
                    }
                    var tempAuth = result.Data.AuthChannels.Distinct().ToList();
                    var authList = await GetAuthOrder(mallID, tempAuth);
                    result.Data.AuthChannels = authList;
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 根据传入的无感配置排序返回
        /// </summary>
        /// <param name="authParms"></param>
        /// <returns></returns>
        public async Task<List<AuthChannel>> GetAuthOrder(long mallID, List<AuthChannel> authParms)
        {
            List<AuthChannel> authList = new List<AuthChannel>();
            if(authParms == null || authParms.Count == 1)
            {
                return authParms == null ? authList : authParms;
            }
            authList = authParms;
            var MallPayChannelTupe = await mallPayChannelRepo.GetList(authParms);
            var listMallPayChannel = MallPayChannelTupe.Item1.Select(x => x.ID).ToList();

            MallPayChannelOrder item = new MallPayChannelOrder();
            item = await mallPayChannelOrderRepo.GetModel(mallID, 0);
            if (item == null)
            {
                item = await mallPayChannelOrderRepo.GetModel(0, 1);
            }
            
            if (listMallPayChannel.Count > 0 && item != null && item.AuthOrders?.Count > 0)
            {
                List<MallPayChannelOrderModel> listTemp = new List<MallPayChannelOrderModel>();
                MallPayChannelTupe.Item1.ForEach(x =>
                {
                    var itemAuthOrder = item.AuthOrders.Where(y => y.ID == x.ID).FirstOrDefault();
                    if (itemAuthOrder != null)
                    {
                        listTemp.Add(new MallPayChannelOrderModel()
                        {
                            authChannel = x.Auth,
                            pos = itemAuthOrder.pos
                        });
                    }
                });
                if (listTemp.Count > 0)
                {
                    authList = listTemp.OrderBy(x => x.pos).Select(x => x.authChannel).ToList();
                }
            }
            return authList;
        }

        /// <summary>
        /// 获取车场高级配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<ParkAuthConfigResponse> GetParkAuthConfig(long mallID, long parkID)
        {
            ParkAuthConfigResponse result = new ParkAuthConfigResponse();
            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
                if (parkAuthConfig != null)
                {
                    //处理顺序
                    //if(parkAuthConfig.AuthChannels?.Count > 0)
                    //{
                    //    parkAuthConfig.AuthChannels = await GetAuthOrder(mallID, parkAuthConfig.AuthChannels);
                    //}
                    result.Data = GetData(parkAuthConfig);
                }
                else
                {
                    result.Data = new ParkAuthConfigModel();
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取车场首页车辆
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetCarListResponse> GetCarList(long mallID, long uid, long pid)
        {
            GetCarListResponse result = new GetCarListResponse();
            result.Data = new List<CarListModel>();
            try
            {
                var bindCarInfo = await bindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.IsDel == false);
                foreach (var carList in bindCarInfo)
                {
                    var carStatus = await enterInfoRepo.Exist(mallID, 0, carList.PlateNo) ? 1 : 0;
                    result.Data.Add(new CarListModel()
                    {
                        PlateNo = carList.PlateNo,
                        AuthChannel = carList.AuthChannel,
                        CarStatus = carStatus,
                        CarInputType = carList.CarInputType
                    });
                }
                result.Data = result.Data.OrderByDescending(x => x.CarStatus).ToList();
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public UserAuthInfoModel GetData(UserAuthInfo data)
        {
            return new UserAuthInfoModel()
            {
                AllowOrderRecord = data.AllowOrderRecord,
                AllowDeductionTypes = data.AllowDeductionTypes
            };
        }

        public OfflineDeductionTypesModel GetData(Entity.Park data)
        {
            return new OfflineDeductionTypesModel()
            {
                OfflineDeductionTypes = data.OfflineDeductionTypes,
                DeduContent = data.DeduContent
            };
        }

        public OfflineDeductionTypesModel GetData(Entity.ParkOfflineDeductionTypes data)
        {
            return new OfflineDeductionTypesModel()
            {
                OfflineDeductionTypes = data == null ? new List<DeductionType>() : data.OfflineDeductionTypes,
                DeduContent = data?.DeduContent
            };
        }

        /// <summary>
        /// 绑车信息DTO
        /// </summary>
        /// <param name="bindCarSetting"></param>
        /// <param name="bindCarInfoList"></param>
        /// <returns></returns>
        public BindCarSettingModel GetData(BindCarSetting bindCarSetting, List<BindCarInfo> bindCarInfoList = null)
        {
            var model = new BindCarSettingModel();
            if (bindCarSetting == null)
            {
                //绑车默认为每月添加无限制，车辆绑定数量为2
                model.BindCarNumber = 2;
                model.NumberLimited = 0;
                if (bindCarInfoList != null)
                {
                    model.BindCarCount = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1).ToList().Count;
                    model.SurplusTimesOfMonth = 0;
                }
                else
                {
                    model.BindCarCount = 0;
                    model.SurplusTimesOfMonth = -1;
                }
            }
            else
            {
                model.BindCarNumber = bindCarSetting.BindCarNumber;
                model.NumberLimited = bindCarSetting.NumberLimited;
                if (bindCarInfoList != null)
                {
                    model.BindCarCount = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1).ToList().Count;

                    var bindCarsOfMonth = bindCarInfoList.Where(x => x.CreateTime.Year == DateTime.Now.Year && x.CreateTime.Month == DateTime.Now.Month).ToList();
                    model.SurplusTimesOfMonth = bindCarSetting.NumberLimited >= bindCarsOfMonth.Count ? bindCarSetting.NumberLimited - bindCarsOfMonth.Count : 0;
                }
                else
                {
                    model.SurplusTimesOfMonth = bindCarSetting.NumberLimited;
                }
            }
            return model;
        }

        public ParkAuthConfigModel GetData(ParkAuthConfig data)
        {
            return new ParkAuthConfigModel()
            {
                IsSupportNoPwdPay = data.IsSupportNoPwdPay,
                AuthChannels = data.AuthChannels,
                IsSupportRightsPay = data.IsSupportRightsPay
            };
        }


        #region 无感停车权益个人设置(刷新数据)

        public async Task<GetUserAuthInfoResponse> UserDeductionOrderRecord()
        {
            GetUserAuthInfoResponse result = new GetUserAuthInfoResponse();
            result.Data = new UserAuthInfoModel();
            try
            {
                string resultStr = string.Empty;
                #region 
                {
                    var Count = await userAuthInfoRepo.GetCount();
                    var length = 5;
                    if (Count > 0)
                    {
                        var pageSize = (Count % length == 0 ? Count / length : (Count / length + 1));
                        Task[] tasks = new Task[length];
                        for (var i = 0; i < length; i++)
                        {
                            tasks[i] = (DoWGOfflineTypes(i + 1, (int)pageSize));
                        }
                        Task.WaitAll(tasks);
                        resultStr = "Task-Success";
                    }
                    else
                    {
                        resultStr = "Success";
                    }
                    result.Data.AllowOrderRecord = new List<string>() { resultStr };
                }
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        private async Task DoWGOfflineTypes(int i, int pageSize)
        {
            var userAuthInfo = await userAuthInfoRepo.GetList(i, pageSize);
            foreach (var item in userAuthInfo)
            {
                if (item.AllowDeductionTypes != null && item.AllowDeductionTypes.Count > 0)
                {
                    List<string> orderRecord = new List<string>();
                    foreach (var type in item.AllowDeductionTypes)
                    {
                        switch (type)
                        {
                            case DeductionType.Right://权益 =》 2
                                orderRecord.Add("2");
                                break;
                            case DeductionType.Allowance://补贴 =》 1
                                orderRecord.Add("1");
                                break;
                            case DeductionType.Bonus://商场积分 =》 4
                                orderRecord.Add("4");
                                break;
                            case DeductionType.Coupon://商场停车券 =》 3
                                orderRecord.Add("3");
                                break;
                            default:
                                break;
                        }
                    }
                    await userAuthInfoRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x
                      .Set(u => u.AllowOrderRecord, orderRecord));
                }
            }
        }


        #endregion

        #region 10057 10345 无感支付 扣积分失败 刷数据

        public async Task<Mc.Park.Service.ContractModel.ResponseModel<string>> HqgRoolbackBonusData(long mid,int u=1)
        {
            ContractModel.ResponseModel<string> result = new ContractModel.ResponseModel<string>();

            string msg = "";
            ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
            DateTime st = DateTime.Parse("2018-08-28 00:00:00");
            DateTime et = DateTime.Parse("2018-09-08 00:00:00");
            var parkExternCallList = await parkExternCallRepo.RefreshGetList(mid, st, et, "HqgDiscount", "1100", 0, 500);

            try
            {
                if(u == 1)
                {
                    result.Data = "parkExternCallList count=" + parkExternCallList.Count;
                    return result;
                }
                if (parkExternCallList?.Count > 0)
                {
                    msg += "parkExternCallList count=" + parkExternCallList.Count+"\n";
                    for (int i = 0; i < parkExternCallList.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(parkExternCallList[i].Request) && parkExternCallList[i].Response.Contains("未将对象引用设置到对象的实例"))
                        {
                            JObject jObject = JObject.Parse(parkExternCallList[i].Request);
                            long orderId = (long)jObject["OrderId"];
                            var order = await parkFeeOrderRepo.GetAsync(orderId);
                            if (order != null)
                            {
                                var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.BonusRollbackAsync(new BonusRollbackRequest()
                                {
                                    MallID = order.MallID,
                                    UID = order.UID,
                                    BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return,
                                    TradeSerialNo = order.OrderTradeNo,
                                });
                                if (bonusRes.Code != 1)
                                {
                                    msg += i+".bonusRes false:" + order.ID + "|message|" + bonusRes.Message + "\n";
                                }
                                else
                                {
                                    msg += i+".bonusRes true:" + order.ID + "\n";
                                }
                            }
                            else
                            {
                                msg += i + ".order is null\n";
                            }
                        }
                        else
                        {
                            msg += i + ".Request is null\n";
                        }
                    }
                }
            }
            catch (Exception e)
            {
                msg += e.Message;
            }
            result.Data = msg;
            return result;
        }


        #endregion



        /// <summary>
        /// 获取车场首页车辆
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<GetUserInfoByPlateNoResponse> GetUserInfoByPlateNo(long mallID, string plateNo)
        {
            GetUserInfoByPlateNoResponse result = new GetUserInfoByPlateNoResponse();
            result.Data = new UserInfoByPlateNoModel();

            if (string.IsNullOrWhiteSpace(plateNo) || !(plateNo.Length == 7 || plateNo.Length == 8))
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = "不是车牌号";
                return result;
            }

            try
            {
                var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.PlateNo == plateNo && x.MallID == mallID && x.IsDel == false);
                if (bindCarInfo != null)
                {
                    result.Data.CardNo = bindCarInfo.CardNo;
                    result.Data.Phone = bindCarInfo.Mobile;
                    result.Data.UID = bindCarInfo.UID;
                    result.Data.UserName = bindCarInfo.UserName;
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        public async Task GetTokenCallback(string signNo, string cardNo, string bankCardType, string orderId)
        {
            string desc = string.Format("getToken回调：{0}，{1}，{2}，{3}", signNo, cardNo, bankCardType, orderId);
            ParkFeeOrderLog log = new ParkFeeOrderLog(new ParkFeeOrder { MallID = 10008, ParkID = 1 }, desc);
            await  RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }

        /// <summary>
        /// 获取招商银行 --- 签订支付协议（未安装招行APP）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="noticeUrl"></param>
        /// <returns></returns>
        public async Task<GetCMBNetPaymentResponse> GetCMBNetPayment(long mid, long uid, string returnUrl, string noticeUrl,string noticePara)
        {
            CMBCarService service = new CMBCarService();
            await service.GetCMBPayParam(mid, 0);
            return await service.NetPayment(mid, uid, returnUrl, noticeUrl, noticePara);
        }

        /// <summary>
        /// 解除支付协议
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetCMBCancelPaymentResponse> GetCMBCancelPayment(long mid, long uid)
        {
            CMBCarService service = new CMBCarService();
            await service.GetCMBPayParam(mid, 0);
            return await service.CancelPayment(mid, uid);
        }

        public async Task<GetJDPayNetPaymentResponse> GetJDNetPayment(long mid, long uid, string returnUrl, string noticeUrl, string retrunParams)
        {
            JDPayCarService service = new JDPayCarService();
            await service.GetJDPayParam(mid, 0);
            return await service.NetPayment(mid, uid, returnUrl, noticeUrl, retrunParams);
        }

        /// <returns></returns>
        public async Task<GetJDPayCancelPaymentResponse> GetJDPayCancelPayment(long mid, long uid)
        {
            JDPayCarService service = new JDPayCarService();
            await service.GetJDPayParam(mid, 0);
            return await service.CancelPayment(mid, uid);
        }

        public async Task<ContractModel.ResponseModel<string>> GetJDPayPaymentStatues(long mid, long uid, string outTradeNo = "")
        {
            JDPayCarService service = new JDPayCarService();
            await service.GetJDPayParam(mid, 0);
            return await service.QueryState(mid, uid, outTradeNo);
        }

        #region 处理函数

        /// <summary>
        /// 删除指定商场指定用户车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<BindCarManageInfoResponse> DelBindCarInfo(long mallID, long uid, string plateNo)
        {
            BindCarManageInfoResponse result = new BindCarManageInfoResponse();
            try
            {
                result.Data = new BindCarManageInfoModel();
                result.Data.UID = uid;
                List<long> MallIDList = new List<long>()
                {
                    10003,
                    10008
                };
                if (!MallIDList.Contains(mallID))
                {
                    result.Code = Mall.Code.CodeEnum.Error.GetValue();
                    result.Message = "未授权商场";
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(plateNo))
                {
                    await bindCarInfoRepo.DeleteManyAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo);
                }
                else
                {
                    await bindCarInfoRepo.DeleteManyAsync(x => x.MallID == mallID && x.UID == uid);
                }

                return result;

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
        }

        #endregion

        public async Task<string> GetWXPayPointPath(long mallID)
        {
            string res = string.Empty;
            try
            {
                long parkID = 0;
                #region 用于获取车辆的微信代扣状态，获取当前商场中一个有效的开启微信代扣的车场。
                List<long> parkIDList = new List<long>();
                var parkList = await parkRepo.ParkList(mallID);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID).ToList();
                    var AuthConfig = await parkAuthConfigRepo.GetListAsync(x => x.MallID == mallID);
                    if (AuthConfig != null && AuthConfig.Count > 0)
                    {
                        var temp = AuthConfig.Where(x => x.IsSupportNoPwdPay == true && parkIDList.Contains(x.ParkID) && x.AuthChannels.Contains(Enum.AuthChannel.WXPayPointPark)).OrderByDescending(x => x.ParkID).Select(x => x.ParkID);
                        if (temp != null)
                        {
                            parkID = temp.First();
                        }
                    }
                }
                #endregion

                #region 构造返回
                res = await wxPayPonitService.GetPayParam(mallID, parkID);
                #endregion
            }
            catch { }
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<bool> WXPointEnterCB(WXPointEnterCBRequest request)
        {

            return true;
        }

        #region 交投 - 绑定车牌

        /// <summary>
        /// 车辆管理列表页
        /// </summary>
        /// <returns></returns>
        public async Task<CustomBindCarManageInfoResponse> GetCustomBindCarManageInfo(long mallID, long parkID, long uid, string openid = "", bool isWXApp = false
            , bool isConvOpenId = false, string sub_openid = "")
        {
            CustomBindCarManageInfoResponse result = new CustomBindCarManageInfoResponse();

            try
            {
                #region 获取数据集
                var bindCarInfoList = await customBindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.UID > 0/* && x.IsDel == false*/);
                var bindCarSetting = await customBindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                #endregion

                #region 构造返回
                result.Data = new CustomBindCarManageInfoModel();
                result.Data.BindCarInfo = new List<CustomBindCarModel>();
                result.Data.UID = uid;
                 
                var bindCarInfoNormalList = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1);
                foreach (var bindCarInfo in bindCarInfoNormalList)
                {
                    result.Data.BindCarInfo.Add(new CustomBindCarModel()
                    {
                        PlateNo = bindCarInfo.PlateNo,
                        PlateNoColor = bindCarInfo.PlateNoColor,
                        PowerType = bindCarInfo.PowerType,
                        Ownership = bindCarInfo.Ownership,
                        ETCStatus = bindCarInfo.ETCStatus,
                        Mobile = bindCarInfo.Mobile,
                    });
                }

                result.Data.BindCarNumber = bindCarSetting != null ? bindCarSetting.BindCarNumber : 1;

                result.Data.BindCarSetting = GetCustomBindData(bindCarSetting, bindCarInfoList);

                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 绑车动作
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="openid"></param>
        /// <returns></returns>
        public async Task<CustomBindCarResponse> CustomBindCar(long mallID, string plateNo, long uid, string plateNoColor, string powerType, string ownership, int eTCStatus)
        {
            CustomBindCarResponse result = new CustomBindCarResponse() { Code = 1 };
            result.Data = new CustomBindCarModel();
            CustomBindCarInfo bindCarInfo = new CustomBindCarInfo();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();
            MallCardCModel mallCardRes = null;
            try
            {
                #region 验证合法性
                if (uid == 0)
                {//UID=0的情况直接返回异常
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = Code.CodeEnum.Exception.GetDesc();
                    return result;
                }
                ///车牌号判断
                if (!CommonUtil.IsVehicleNumber(plateNo))
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                #endregion

                #region 绑车上限
                //绑车上限
                DateTime start = DateTime.Now;
                var bindCarSetting = await customBindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                DateTime end = DateTime.Now;
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("TimeLog", $"{start.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}|{end.ToString("yyyy-MM-dd HH:mm:ss.ffffff")}");
                var userBindCarInfo = await customBindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, readPreference: ReadPreference.PrimaryPreferred);

                var bindCarSettingModel = GetCustomBindData(bindCarSetting, userBindCarInfo);

                if (bindCarSettingModel.BindCarCount >= bindCarSettingModel.BindCarNumber)
                {
                    result.Code = Mc.Park.Code.CodeEnum.BindCarLimit.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.BindCarLimit.GetDesc();
                    return result;
                }
                #endregion

                #region 判重
                //判重
                bool isExitInfo = false;
                var oldBindCarInfo = await customBindCarInfoRepo.GetListAsync(x => x.MallID == mallID && x.PlateNo == plateNo);
                if (oldBindCarInfo != null && oldBindCarInfo.Count > 0)
                {
                    isExitInfo = true;
                    if (oldBindCarInfo.Exists(x => x.IsDel == false && x.Status == 1))
                    {
                        // 已绑定的提供相应信息
                        var usedInfo = oldBindCarInfo.First(x => x.IsDel == false && x.Status == 1);
                        var mobile = usedInfo.Mobile;
                        string tel = string.Empty;
                        if (string.IsNullOrWhiteSpace(mobile))
                        {
                            // 查询手机号
                            try
                            {
                                //获取会员卡
                                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                                mobile = mallCardRes != null ? mallCardRes.Mobile : "";
                            }
                            catch { }
                        }

                        // 查询商场, Common里没有相关客服电话接口
                        try
                        {
                            var mallInfoNew = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                            {
                                MallID = mallID
                            });
                            if (mallInfoNew.Code == 1 && mallInfoNew.Data != null)
                            {
                                tel = mallInfoNew.Data.Telphone;
                            }
                        }
                        catch { }
                        result.Code = Mc.Park.Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.BindCarExist.GetDesc();
                        result.Data = new CustomBindCarModel()
                        {
                            Mobile = CommonUtil.MaskPhone(mobile),
                            Tel = tel
                        };
                        return result;
                    }
                }

                #endregion

                #region 用户信息
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                //获取会员卡
                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                #endregion

                bindCarInfo.PlateNo = plateNo;
                bindCarInfo.PlateNoColor = plateNoColor;
                bindCarInfo.PowerType = powerType;
                bindCarInfo.Ownership = ownership;
                bindCarInfo.ETCStatus = eTCStatus;
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = uid;
                bindCarInfo.UserName = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.UserName) ? user.Data.UserName : user.Data.NickName) : "";
                bindCarInfo.Mobile = user.Data != null ? (!string.IsNullOrWhiteSpace(user.Data.Mobile) ? user.Data.Mobile : (mallCardRes != null ? mallCardRes.Mobile : "")) : "";
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                await customBindCarInfoRepo.InsertAsync(bindCarInfo, MongoDB.Driver.WriteConcern.Acknowledged);

            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 解绑车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<UnBindCarResponse> CustomUnBindCar(long mallID, long UID, string plateNo)
        {
            UnBindCarResponse result = new UnBindCarResponse() { Code = 1 };
            if (string.IsNullOrEmpty(plateNo))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            try
            {
                var plateNos = plateNo.TrimEnd(',').Split(',');
                ///车牌号判断
                if (plateNos.Length == 1 && !CommonUtil.IsVehicleNumber(plateNos[0]))
                {
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }
                for (int i = 0; i < plateNos.Length && i < 50; i++)
                {
                    var model = await customBindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.UID == UID && x.PlateNo == plateNos[i] & x.IsDel == false, x => x.Set(m => m.IsDel, true).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.UnBindType, 1).Set(m => m.Updator, UID.ToString()).Set(m => m.UpdatorID, UID));
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 绑车信息DTO
        /// </summary>
        /// <param name="bindCarSetting"></param>
        /// <param name="bindCarInfoList"></param>
        /// <returns></returns>
        public CustomBindCarSettingModel GetCustomBindData(CustomBindCarSetting bindCarSetting, List<CustomBindCarInfo> bindCarInfoList = null)
        {
            var model = new CustomBindCarSettingModel();
            if (bindCarSetting == null)
            {
                //绑车默认为每月添加无限制，车辆绑定数量为2
                model.BindCarNumber = 2;
                if (bindCarInfoList != null)
                {
                    model.BindCarCount = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1).ToList().Count;
                }
                else
                {
                    model.BindCarCount = 0;
                }
            }
            else
            {
                model.BindCarNumber = bindCarSetting.BindCarNumber;
                if (bindCarInfoList != null)
                {
                    model.BindCarCount = bindCarInfoList.Where(x => x.IsDel == false && x.Status == 1).ToList().Count;
                }
            }
            return model;
        }

        #endregion

    }
}
