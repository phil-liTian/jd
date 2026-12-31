using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Open.ContractModel;
using Mc.Park.ThirdParty;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;

using Raven.Rpc.HttpProtocol.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Protocol.Std;
using Mc.Park.Enum.EventUnit;
using Mallcoo.XmlConfigHelper;

namespace Mc.Park.Service
{
    /// <summary>
    /// 车场开放服务
    /// </summary>
    public class ParkOpenService : BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();
        protected static PorscheService porscheService = new PorscheService();
        protected static CMBCarService cmbCarService = new CMBCarService();

        protected WXPayPonitService wxPayPonitService = RepositoryContainer.Resolve<WXPayPonitService>();
        protected AuthChannelsEnterNodeTaskService authChannelsEnterNodeTaskService = RepositoryContainer.Resolve<AuthChannelsEnterNodeTaskService>();
       
        protected static CalculateDiscountService calculateDiscountService = RepositoryContainer.Resolve<CalculateDiscountService>();

        #region 获取会员权益
        /// <summary>
        /// 获取会员权益
        /// </summary>                                                                                      ``
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.GetMemberRightResponse> GetMemberRight(long mallID, string cardNo, string mobile, MallCardGetResponse mallCard = null, Entity.Park park = null)
        {
            Open.ContractModel.GetMemberRightResponse result = new Open.ContractModel.GetMemberRightResponse();
            if (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var memberRight = !string.IsNullOrWhiteSpace(cardNo)
                ? await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && x.CardNo == cardNo && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date), readPreference: ReadPreference.PrimaryPreferred)
                : await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && x.Mobile == mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date), readPreference: ReadPreference.PrimaryPreferred);
            if (memberRight == null)
            {
                if (mallCard == null)
                    mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, CardNO = cardNo, Mobile = mobile, IsOnlyThirdCRM = true });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                {
                    memberRight = new Entity.ParkMemberRight(mallID, mallCard.Data.UID, mallCard.Data.Mobile, mallCard.Data.RefID, mallCard.Data.CardNo);
                    memberRight.Right.MemberLevel = mallCard.Data.CardTitle;
                    await parkMemberRightsRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    result.Code = mallCard.Code;
                    result.Message = mallCard.Message;
                    return result;
                }
            }
            if (memberRight.Status != Park.Enum.Status.Normal)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                return result;
            }
            else
            {
                if (park == null)
                    park = await parkRepo.GetAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var memberLevel = (mallCard != null && mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) ? mallCard.Data.CardTitle : memberRight.Right.MemberLevel;
                var memberRightConfig = park.MemberRights.Find(x => x.MemberLevel == memberLevel);
                if (memberRightConfig == null)
                {
                    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                    return result;
                }
                if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount == 0)
                    || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime == 0))
                {
                    result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                    return result;
                }
                memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
                memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

                if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                memberRight.Right = memberRightConfig;
            }

            result.Data = GetMemberRightData(memberRight);
            return result;
        }
        #endregion

        #region 核销会员权益
        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.UseMemberRightResponse> UseMemberRight(long mallID, string cardNo, string mobile, string rightID, Park.Enum.Status desStatus = Park.Enum.Status.Freezed)
        {
            Open.ContractModel.UseMemberRightResponse result = new Open.ContractModel.UseMemberRightResponse();
            if (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && (x.CardNo == cardNo || x.Mobile == mobile) && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
            if (memberRight == null)
            {
                result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                return result;
            }
            if (memberRight.CreateTime < DateTime.Now.Date || memberRight.CreateTime >= DateTime.Now.AddDays(1).Date)
            {
                result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                return result;
            }
            if ((memberRight.Status != Park.Enum.Status.Normal) && (desStatus == Park.Enum.Status.Freezed))
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                return result;
            }

            await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, desStatus).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            result.Code = 1;
            return result;
        }
        #endregion

        #region 根据车牌获取会员信息
        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetMemberInfoOpenResponse> GetMemberInfo(long mallID, string parkCode, string plateNo)
        {
            GetMemberInfoOpenResponse result = new GetMemberInfoOpenResponse();
            MallCardCModel mallCardRes = null;
            try
            {
                #region 校验
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);
                if (bindCarInfo == null)
                {
                    result.Code = Code.CodeEnum.NoMemberInfo.GetValue();
                    result.Message = Code.CodeEnum.NoMemberInfo.GetDesc();
                    return result;
                }
                #endregion

                var mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = bindCarInfo.UID, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                result.Data = new MemberInfoOpenModel() { MemberGrade = mallCardRes.CardTitle };
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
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

        #region 根据车牌获取会员卡号----为仁恒置地提供
        /// <summary>
        /// 根据车牌获取会员卡号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetMemberCardNoOpenResponse> GetMemberCardNo(long mallID, string parkCode, string plateNo)
        {
            GetMemberCardNoOpenResponse result = new GetMemberCardNoOpenResponse();
            MallCardCModel mallCardRes = null;
            try
            {
                #region 校验
                //var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
                //if (park == null)
                //{
                //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                //    return result;
                //}

                var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);
                if (bindCarInfo == null)
                {
                    result.Code = Code.CodeEnum.NoMemberInfo.GetValue();
                    result.Message = Code.CodeEnum.NoMemberInfo.GetDesc();
                    return result;
                }
                #endregion

                var mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = bindCarInfo.UID, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                result.Data = new MemberCardNoOpenModel() { CardNo = mallCardRes.CardNo };
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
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

        #region 入场通知（仅猫酷 Ver1）
        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetParkUserOpenResponse> GetParkUserByPlateNo(long mallID, string parkCode, string plateNo)
        {
            GetParkUserOpenResponse result = new GetParkUserOpenResponse();

            var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //var commonPlate = await commonPlateRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID && x.PlateNo == plateNo, null, x => x.ID, MongoDB.Repository.SortType.Descending);
            //var userID = commonPlate == null ? 0 : commonPlate.UID;
            var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);
            var userID = bindCarInfo == null ? 0 : bindCarInfo.UID;

            result.Data = new ParkUserOpenModel() { ID = userID, ParkID = park.ID, ParkName = park.ParkName };
            return result;
        }
        #endregion

        #region 车辆入场
        /// <summary>
        /// 车辆入场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="tradeid">交易Id,非必填，用于出场时知道对应的是哪个入场</param>
        /// <returns></returns>
        public async Task<Open.ContractModel.ResponseModel> EnterInfoNotify(long mallID, string parkCode, string plateNo, DateTime inTime, string tradeID = "", string inAttr1 = ""
            , string brand = "")
        {
            Open.ContractModel.ResponseModel result = new Open.ContractModel.ResponseModel();
            try
            {
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode && x.Status == Status.Normal);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                
                if (!IsVehicleNumber(plateNo))
                {
                    //如果不是车牌，则直接返回车牌信息有误
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);

                // 创建或更新本地入场记录---车一进场就创建记录
                var enterInfo = new EnterInfo(mallID, park.ID, parkCode, park.ThirdPayParkID, plateNo, inTime, AuthChannel.NoChannel, DateTime.Now, tradeID, inAttr1, brand);
                enterInfo.GlobalSerialNumber = await IncrementedService.GetInstance.GetGlobalSerialNumber(mallID);
                await enterInfoRepo.InsertAsync(enterInfo);

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID);
                if (parkAuthConfig != null)
                {
                    if (parkAuthConfig.IsSupportNoPwdPay)
                    {
                        if (parkAuthConfig.AuthChannels == null || parkAuthConfig.AuthChannels.Count == 0)
                        {//这种情况应该不会出现
                            result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                            result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                            return result;
                        }

                        // 添加第三方免密入场通知任务
                        await authChannelsEnterNodeTaskService.AddTask(parkAuthConfig.AuthChannels, mallID, park.ID, plateNo, inTime, bindCarInfo?.ID, enterInfo.GlobalSerialNumber, park.ThirdPayParkID, (int)park.DelayTime);
                        //增加新的逻辑  给商场开通的免密支付全部都推送通知 add by wulefu20190509
                        //if (bindCarInfo != null)
                        //{
                        //    foreach (var item in parkAuthConfig.AuthChannels)
                        //    {
                        //        await EnterNotifyToPayChannel(item, mallID, park, plateNo, inTime, bindCarInfo, enterInfo);
                        //    }
                        //}

                    }

                    // 猫酷入场通知
                    if (parkAuthConfig.IsEnterNotify)
                    {
                        if (bindCarInfo != null)
                        {//因为没有绑定车辆的用户信息，消息中心不知道给谁发消息
                            await EnterNotifyToMessageCenter(park.ID.ToString(), park.ParkName, plateNo, inTime, mallID, bindCarInfo.UID);
                        }
                    }
                }
                //订阅入队
                EnterNotifyToBI(mallID, park.ParkName, plateNo, bindCarInfo == null ? 0 : bindCarInfo.UID, inTime, inAttr1);

                //保时捷入场
                await PorscheParkEnterNotify(mallID, park.ID, tradeID, bindCarInfo == null ? 0 : bindCarInfo.UID, plateNo, inTime);
                // 招商入场
                await CMBParkEnterNotify(mallID, park.ID, tradeID, bindCarInfo == null ? 0 : bindCarInfo.UID, plateNo, inTime, park.MallName, bindCarInfo == null ? "" : bindCarInfo.Mobile);
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            result.Code = 1;
            result.Message = "成功";
            return result;
        }

        /// <summary>
        /// 向第三方支付方式推送入场通知
        /// </summary>
        /// <param name="chennel"></param>
        /// <param name="mallID"></param>
        /// <param name="park"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="bindCarInfo"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.ResponseModel> EnterNotifyToPayChannel(AuthChannel channel, long mallID, Entity.Park park, string plateNo, DateTime inTime, Entity.BindCarInfo bindCarInfo
            , EnterInfo enterInfo = null)
        {
            Open.ContractModel.ResponseModel res = new Open.ContractModel.ResponseModel();

            switch (channel)
            {
                case AuthChannel.AliPay:
                    //渠道为支付宝
                    AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
                    string car_color = WXPayPonitService.getPlateNoColor(plateNo);
                    //支付宝车辆驶入通知
                    var enterInfoNotify = await alipayParkService.EnterInfoNotify(parking_id: park.ThirdPayParkID, car_number: plateNo, in_time: inTime, car_color);
                    if (enterInfoNotify.Code != 1)
                    {
                        //通知失败把绑定用户的授权方式删除 edit by wulefu 20190425

                        if (bindCarInfo != null)
                            await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.NoChannel));
                    }
                    
                    break;
                case AuthChannel.WeiXinPay:
                    PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                    {
                        MallId = park.MallID,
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
                            wechatParkService = new WeChatPayService(mallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId);
                        }
                        else
                        {
                            wechatParkService = new WeChatPayService(mallID, account.Data.AppId, account.Data.MchId, "", "");
                        }

                        //微信车辆驶入通知
                        enterInfoNotify = await wechatParkService.EnterInfoNotify(plateNo: plateNo, inTime: inTime, parkName: park.ParkName);
                        if (enterInfoNotify.Code != 1)
                        {
                            //通知失败把绑定用户的授权方式删除 edit by wulefu 20190425

                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.NoChannel));
                        }
                    }
                    break;
                case AuthChannel.WXPayPointPark:
                    try
                    {
                        var wxpointRes = await wxPayPonitService.EnterInfoNotify(mallID, park.ID, plateNo: plateNo
                            , inTime: inTime, parkName: park.ParkName, outParkingNo: enterInfo?.ID);
                        if (wxpointRes.Code != 1)
                        {
                            //通知失败把绑定用户的授权方式删除
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.NoChannel));
                        }
                        else
                        {
                            //更新入场id
                            if (enterInfo != null)
                            {
                                await enterInfoRepo.FindOneAndUpdateAsync(x => x.ID == enterInfo.ID, x => x.Set(m => m.ThirdID, wxpointRes.Data));
                            }
                            // 入场成功后进行信息记录
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.WXPayPointPark));
                        }
                    }
                    catch { }
                    break;
                case AuthChannel.RightsPay:
                    //以后可能会加其他逻辑
                    break;
                case AuthChannel.ChinaUnionPay:
                    //以后可能会加其他逻辑
                    break;
                default:
                    break;

            }

            return res;
        }

        /// <summary>
        /// 往消息中心推送入场消息
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="parkName"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        public async Task EnterNotifyToMessageCenter(string parkId, string parkName, string plateNo, DateTime inTime, long mallID, long uid)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("parkId", parkId);
            parameters.Add("parkName", parkName);
            parameters.Add("carNumber", plateNo);
            parameters.Add("enterTime", inTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
            try
            {
                MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(new MessageCenter.Protocol.Std.TemplateMessage
                {
                    BusinessModuleId = "park",
                    BusinessNodeId = "enter",
                    MallId = (int)mallID,
                    Parameters = parameters,
                    UserId = uid,
                });
            }
            catch (Exception ex){}

            // msg2 消息中心
            try
            {
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    ParkID = long.Parse(parkId),
                    ParkName = parkName,
                    UID = uid,
                    PlateNo = plateNo,
                    Type = EventUnitType.CarIn,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        EnterTime = inTime.ToString("yyyy年MM月dd日 HH:mm:ss")
                    })
                });
            }
            catch (Exception ex){}
        }

        /// <summary>
        /// BI要求的订阅
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkName"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        public void EnterNotifyToBI(long mallID, string parkName,string plateNo,long uid, DateTime InTime, string inAttr1)
        {
            //订阅入队
            try
            {
                EnterOrExitNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new EnterOrExitNotifyPubMsgModel
                {
                    MallID = mallID,
                    ParkName = parkName,
                    PlateNo = plateNo,
                    Time = InTime,
                    UID = uid,
                    Action = 1,
                    CarType = CommonUtil.GetCarType(plateNo).GetValue(),
                    InAttr1 = inAttr1
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_EnterOrExitNotify_RouteKey, ConfigUtil.RabbitMq_EnterOrExitNotify);
            }
            catch { }
        }

        /// <summary>
        /// 保时捷入场任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task PorscheParkEnterNotify(long mallID, long parkID, string tradeID, long uid, string plateNo, DateTime InTime)
        {
            try
            {
                await porscheService._AddEnterNotifyTask(mallID, parkID, tradeID, uid, plateNo, InTime);
            }
            catch{ }
        }

        /// <summary>
        /// 招商入场任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task CMBParkEnterNotify(long mallID, long parkID, string tradeID, long uid
            , string plateNo, DateTime InTime, string mallName, string mobile)
        {
            try
            {
                await cmbCarService._AddEnterNotifyTask(mallID, parkID, tradeID, uid, plateNo, InTime, mallName, mobile);
            }
            catch { }
        }
        #endregion

        #region 寻车
        /// <summary>
        /// 寻车
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<CarLocationOpenResponse> GetCarLocToOpen(long mallID, string plateNo, int pageIndex, int pageSize)
        {
            CarLocationOpenResponse result = new CarLocationOpenResponse();
            var parklist = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
            foreach (var park in parklist)
            {
                try
                {
                    var parkService = await ParkServiceFactory.CreateParkService(mallID, park.ID);
                    var carLocInfo = await parkService.GetCarLocInfoList(park.ParkCode, plateNo, pageIndex, pageSize);
                    if (carLocInfo.Data != null && carLocInfo.Data.Count > 0)
                    {
                        var sepCarLocs = carLocInfo.Data.GroupBy(x => x.FloorName);
                        result.Data = new List<CarLocationOpenModel>();
                        foreach (var locs in sepCarLocs)
                        {
                            var floorConfig = park.FloorConfigList.FirstOrDefault(x => x.Floor.Equals(locs.Key, StringComparison.CurrentCultureIgnoreCase));
                            if (floorConfig == null) continue;

                            var floorParking = await Mc.MallServiceTwo.Service.Client.ServiceClient.GetInstance.GetFloorParkingAsync(new MallServiceTwo.Service.ContractModel.GetFloorParkingRequest()
                            {
                                mallID = mallID,
                                floorName = floorConfig.CmsFloor
                            });
                            if (floorParking.Code == 1 && floorParking.Data.bizCode == 1 && floorParking.Data.data != null && floorParking.Data.data.parkingDTOS?.Count > 0)
                            {
                                foreach (var loc in locs)
                                {
                                    var parkItem = floorParking.Data.data.parkingDTOS.FirstOrDefault(p => p.parkingNo.Equals(loc.SpaceNo, StringComparison.CurrentCultureIgnoreCase));
                                    if (parkItem == null) continue;

                                    result.Data.Add(new CarLocationOpenModel()
                                    {
                                        ParkID = park.ID,
                                        ParkName = park.ParkName,
                                        PlateNo = loc.PlateNo,
                                        FloorID = floorParking.Data.data.floorId,
                                        FloorName = floorConfig.CmsFloor,
                                        Area = string.IsNullOrWhiteSpace(parkItem.area) ? string.Empty : string.Format("{0}区", parkItem.area),
                                        MapAreaID = parkItem.mapAreaID,
                                        SpaceNo = parkItem.parkingNo,
                                        CarImage = loc.CarImage,
                                    });
                                    result.IsSupportCarSnapshot = park.IsSupportCarSnapshot;
                                }
                            }
                        }
                    }

                    if (result.Data != null && result.Data.Count > 0) break;
                }
                catch (CustomException ex)
                {
                    result.Code = ex.ErrorCode;
                    result.Message = ex.Message;
                    return result;
                }
                catch (Exception ex)
                {
                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    result.Message = ex.Message;
                    return result;
                }
            }

            return result;
        }

        #endregion

        #region 缴费查询

        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public async Task<GetParkFeeOpenResponse> GetParkFeeToOpen(long mallID, string plateNo, string barcode, string mobile = "")
        {
            GetParkFeeOpenResponse result = new GetParkFeeOpenResponse();
            var parklist = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
            foreach (var park in parklist)
            {
                var parkService = await ParkServiceFactory.CreateParkService(mallID, park.ID);
                var parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, "", "", "", mobile, 0, 0, parkId: park.ParkCode);
                if (parkFee.Code != 1)
                {
                    continue;
                }

                result.Data = new ParkFeeOpenModel()
                {
                    ParkID = park.ID,
                    ParkName = park.ParkName,
                    PayType = park.PaymentSearchType,
                    PlateNo = plateNo,
                    Barcode = barcode,
                    EntryTime = parkFee.Data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ParkingMinutes = parkFee.Data.ParkingMinutes,
                    ParkingTotalFee = parkFee.Data.ParkingTotalFee,
                    ParkingFee = parkFee.Data.ParkingFee,
                    PaidAmount = parkFee.Data.PaidAmount,
                };
            }

            return result;
        }

        #endregion

        #region 缴费代扣

        /// <summary>
        ///  缴费代扣----edit by wulefu 2018-06-22
        ///  此函数废弃不用，新函数在CalculateDiscountService.cs中
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="parkingTotalFee"></param>
        /// <param name="parkingFee"></param>
        /// <param name="paidAmount"></param>
        /// <param name="carType">0蓝牌车，1新能源车，2黄牌车，3特殊车牌（军领学警），4两地车牌（粤港澳）  0.1.4可正常缴费,其他直接失败</param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> PayOrder(long mallID, string parkCode, string plateNo, string outOrderNo, int parkingMinutes, int parkingTotalFee, int parkingFee, int paidAmount, int? carType = 0)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();
            UserGetResponse user = null;
            UserCModel userRes = null;
            MallCardGetResponse mallCard = null;
            MallCardCModel mallCardRes = null;
            UserAuthInfo userAuthInfo = null;
            ParkFeeOrder order = null;
            ParkFeeOrderLog log = null;
            string desc = "";
            try
            {

                #region 合法性判断
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var enterInfo = await enterInfoRepo.GetEnterInfo(mallID, park.ID, plateNo);
                if (enterInfo == null)
                {
                    result.Code = Code.CodeEnum.CarIsNotIn.GetValue();
                    result.Message = Code.CodeEnum.CarIsNotIn.GetDesc();
                    return result;
                }
                else
                {
                    enterInfo.TradeID = (string.IsNullOrEmpty(enterInfo.TradeID) ? "" : enterInfo.TradeID);//防止后面用到该参数时为Null
                }

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID);
                if (parkAuthConfig == null)
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }
                #endregion

                string errorMsg = "该车辆未获得免密代扣授权";

                //当停车费==0时，直接返回数据----add by wulefu 2018-03-15
                if (parkingFee == 0)
                {
                    result = await RenderZeroOrder(mallID, parkCode, plateNo, outOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, enterInfo, park);
                    return result;
                }
                else
                {

                    //0.1.4可正常缴费,其他直接失败 add by wulefu 2018-06-22
                    if (carType.HasValue && (carType != 0 && carType != 1 && carType != 4))
                    {
                        result = await RenderCloseOrder(mallID, parkCode, plateNo, outOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, enterInfo, park, "该车牌不在无感停车支持范围内，请线下缴费出场");
                        return result;
                    }

                    //商场未设置免密代扣
                    if (!parkAuthConfig.IsSupportNoPwdPay)
                    {
                        result = await RenderCloseOrder(mallID, parkCode, plateNo, outOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, enterInfo, park, "商场未设置免密代扣");
                        return result;
                    }

                    /*临时改动为不判断入场车辆是否有代扣途径*/
                    //该车辆未获得免密代扣授权
                    //if (enterInfo.AuthChannel == AuthChannel.NoChannel && !parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                    //{
                    //    result = await RenderCloseOrder(mallID, parkCode, plateNo, outOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, enterInfo, park, errorMsg);
                    //    return result;
                    //}

                    //商场与车辆的免密代扣不同
                    //if (enterInfo.AuthChannel != AuthChannel.NoChannel && !parkAuthConfig.AuthChannels.Contains(enterInfo.AuthChannel))
                    //{
                    //    result = await RenderCloseOrder(mallID, parkCode, plateNo, outOrderNo, parkingMinutes, parkingTotalFee, parkingFee, paidAmount, enterInfo, park, "商场与车辆的免密代扣不同");
                    //    return result;
                    //}

                    //PayType payType = PayType.Cash;
                    //if (enterInfo.AuthChannel == AuthChannel.AliPay)
                    //{
                    //    payType = PayType.AliNoSec;
                    //}
                    //else if (enterInfo.AuthChannel == AuthChannel.WeiXinPay || (enterInfo.AuthChannel == AuthChannel.NoChannel && parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay)))
                    //{
                    //    payType = PayType.WxNoSec;
                    //}

                    PayType payType = PayType.Cash;
                    if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay))
                    {
                        payType = PayType.AliNoSec;
                    }
                    else if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                    {
                        payType = PayType.WxNoSec;
                    }

                    #region 权益查询和抵扣流程

                    double orderPrice = (double)parkingFee;

                    #region 先创建订单，后面再更新权益
                    order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ThirdParkCode == parkCode && x.FeeID == outOrderNo);

                    //判断订单幂等性
                    result = IdempotenceOfOrder(order);
                    if (result.Code != 1 || (result.Code == 1 && result.Data != null && result.Data.IsFixed == 0))
                    {
                        return result;
                    }

                    order = new ParkFeeOrder();
                    order.MemberRightsID = "";
                    order.MemberRights = "";
                    order.MemberRightTimeOffset = 0;
                    order.MemberRightAmountOffset = 0;
                    order.MallAllowanceID = "";
                    order.MallTimeOffset = 0;
                    order.MallAmountOffset = 0;
                    order.CouponCodes = "";
                    order.CouponAmountOffset = 0;
                    order.CouponTimeOffset = 0;
                    order.Bonus = 0;
                    order.BonusAmountOffset = 0;
                    order.BonusTimeOffset = 0;
                    order.FreeMinutes = 0;
                    order.FreeAmount = 0;
                    order.PlateNo = plateNo;
                    order.EntryTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
                    order.SerialNumber = enterInfo.TradeID;//add by wulefu 2018-04-20
                    order.Memo = "";
                    order.Extensions = "";
                    order.FeeID = outOrderNo;
                    order.MallID = mallID;
                    order.MallName = park.MallName;
                    order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
                    order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, payType);
                    order.OrderPrice = orderPrice;
                    order.ParkID = park.ID;
                    order.ThirdParkCode = parkCode;
                    order.ThirdPayParkID = park.ThirdPayParkID;
                    order.PaidAmount = paidAmount;
                    order.ParkingFee = parkingFee;
                    order.ParkingTotalFee = parkingTotalFee;
                    order.ParkingMinutes = parkingMinutes;
                    order.PayType = PayType.NoSelect;
                    order.OpenId = "";
                    order.ParkName = park.ParkName;
                    order.PayChannel = 2;//现在失败时也为无感停车，所以默认为无感停车
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;//add by wulefu 2018-04-20
                    order.VerifyStatus = VerifyStatus.VerifySuccess;//默认设置成核销成功，因为无感支付流程中核销失败也可以走下去。所以最后订单失败也要走到退单流程中 edit by wulefu 2018-05-22
                    order.MemberInfo = new ParkMemberInfo(
                        userRes != null ? userRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.RefID : "",
                        mallCardRes != null ? mallCardRes.CardNo : "",
                        mallCardRes != null ? mallCardRes.CardTitle : "",
                        mallCardRes != null ? mallCardRes.Bonus : 0
                    );
                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                    desc = string.Format("业务系统--->创建订单，订单状态为待支付", order.OrderTradeNo);
                    log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    #endregion

                    // 是否支持权益
                    List<DeductionType> supportDeduction = new List<DeductionType>();
                    if (parkAuthConfig.IsSupportRightsPay)
                    {
                        var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.Status == 1 && x.IsDel == false);
                        if (bindCarInfo != null)
                        {
                            //获取用户
                            user = ClientUser.Service.StandardClient.APIClient.GetInstance.GetUser(new UserGetRequest() { MallID = mallID, UID = bindCarInfo.UID });
                            if (user.Code == 1 && user.Data != null)
                            {
                                //获取会员卡
                                mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = bindCarInfo.UID /*, ISRealBonus = true */ });
                                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;

                                //用户相关权益
                                userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == bindCarInfo.UID);
                                if (userAuthInfo != null && userAuthInfo.AllowDeductionTypes != null && userAuthInfo.AllowDeductionTypes.Count > 0)
                                {
                                    supportDeduction = park.OfflineDeductionTypes.Intersect(userAuthInfo.AllowDeductionTypes).ToList();
                                }

                                userRes = user.Data;
                                //给Order的用户相关信息赋值
                                order.UID = userRes != null ? userRes.ID : 0;
                                order.MemberInfo = new ParkMemberInfo(
                                    userRes != null ? userRes.Mobile : "",
                                    mallCardRes != null ? mallCardRes.Mobile : "",
                                    mallCardRes != null ? mallCardRes.RefID : "",
                                    mallCardRes != null ? mallCardRes.CardNo : "",
                                    mallCardRes != null ? mallCardRes.CardTitle : "",
                                    mallCardRes != null ? mallCardRes.Bonus : 0
                                );

                                string err = string.Empty;

                                #region 无感停车优惠流程
                                double freeMinutes = 0;
                                double freeAmount = 0;

                                ParkDeduThirdService parkDeduThirdService = new ParkDeduThirdService();

                                //现在只支持金额，不支持时长

                                #region 权益变量
                                double rightMinutes = 0;
                                double rightAmount = 0;
                                string rightInfo = "无";
                                string rightId = string.Empty;
                                #endregion

                                #region 补贴变量
                                double allowanceMinutes = 0;
                                double allowanceAmount = 0;
                                string allowanceId = string.Empty;
                                #endregion

                                #region 停车券变量
                                double couponMinutes = 0;
                                double couponAmount = 0;
                                string couponId = string.Empty;
                                #endregion

                                #region 积分变量
                                double needBonus = 0;
                                double bonusMinutes = 0;
                                double bonusAmount = 0;
                                #endregion

                                #region 第三方优惠
                                double privilegeAmount = 0;
                                double privilegeMinutes = 0;
                                string privilegeID = string.Empty;
                                string privilegeInfo = string.Empty;

                                //supportDeduction.Contains(DeductionType.ThirdPrivilege) && 暂时不加上这个判断，因为需要后台加功能
                                if (orderPrice > 0 && mallCardRes != null && park.IsHaveThirdPrivilege)
                                {
                                    //var para = new
                                    //{
                                    //    parkingFee = order.ParkingFee.ToString()
                                    //};
                                    // TODO 调用三方接口取第三方特权  
                                    var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes, order, out err);
                                    if (thirdParkDedu != null)
                                    {
                                        privilegeMinutes = thirdParkDedu.DeduMinutes;
                                        privilegeAmount = thirdParkDedu.DeduAmount;
                                        privilegeID = thirdParkDedu.DeduIds;
                                        if (privilegeMinutes > 0)
                                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>停车费", privilegeMinutes.Revert()) : thirdParkDedu.DeduInfo;
                                        if (privilegeAmount > 0)
                                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>元停车费", (privilegeAmount / (double)100.0).ToString("f2")) : thirdParkDedu.DeduInfo;

                                        #region 第三方特权核销
                                        if (!string.IsNullOrWhiteSpace(privilegeID) && privilegeAmount > 0)
                                        {
                                            var parass = new
                                            {
                                                serialNo = order.OrderTradeNo,
                                                parkingFee = order.ParkingFee
                                            };
                                            err = string.Empty;
                                            // TODO核销第三方特权                   
                                            if (!parkDeduThirdService.UseThirdParkDedu(order.MallID, order, out err, Newtonsoft.Json.JsonConvert.SerializeObject(parass)))
                                            {//失败了继续往下走
                                                //order.VerifyStatus = Enum.VerifyStatus.ThirdPrivilegeVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                                //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);
                                                desc = string.Format("业务系统--->交易号为:{0}的第三方优惠（ID:{1}）核销失败,原因：{2}", order.OrderTradeNo, privilegeID, err);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);
                                                //核销失败重置参数
                                                privilegeAmount = 0;
                                                privilegeMinutes = 0;
                                                privilegeID = string.Empty;
                                                privilegeInfo = string.Empty;
                                            }
                                            else
                                            {
                                                desc = string.Format("业务系统--->交易号为:{0}的第三方优惠（ID:{1},金额{2}分）核销成功", order.OrderTradeNo, privilegeID, privilegeAmount);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);

                                                orderPrice -= privilegeAmount;//现在只支持金额，不支持时长
                                                freeAmount += privilegeAmount;
                                            }

                                        }
                                        else
                                        {
                                            //核销失败重置参数
                                            privilegeAmount = 0;
                                            privilegeMinutes = 0;
                                            privilegeID = string.Empty;
                                            privilegeInfo = string.Empty;
                                        }
                                        #endregion
                                    }

                                }
                                #endregion

                                #region 商场补贴
                                if (supportDeduction.Contains(DeductionType.Allowance) && orderPrice > 0 && mallCardRes != null)
                                {
                                    if (userRes != null && park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                                    {
                                        var allowance = await parkDeduService.GetMallAllowance(mallID, park.ID, userRes.ID, mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", user, mallCard);

                                        if (allowance.Code == 1)
                                        {
                                            allowanceMinutes = allowance.Data.AllowanceTime;
                                            allowanceAmount = allowance.Data.AllowanceAmount;
                                            allowanceId = allowance.Data.AllowanceID;
                                        }

                                        if (!string.IsNullOrWhiteSpace(allowanceId) && allowanceAmount > 0)
                                        {
                                            var allowanceUse = await parkDeduService.UseMallAllowance(order.MallID, order.UID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, allowanceId);

                                            if (allowanceUse.Code != 1)
                                            {//失败了继续往下走
                                                //order.VerifyStatus = Enum.VerifyStatus.AllowanceVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                                //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单商场补贴核销失败", order.OrderTradeNo);
                                                log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, allowanceUse.Message));
                                                await parkFeeOrderLogRepo.InsertAsync(log);
                                                //核销失败重置参数
                                                allowanceMinutes = 0;
                                                allowanceAmount = 0;
                                                allowanceId = string.Empty;
                                            }
                                            else
                                            {
                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单商场补贴核销成功", order.OrderTradeNo);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);

                                                orderPrice -= allowanceAmount;//现在只支持金额，不支持时长
                                                freeAmount += allowanceAmount;
                                            }
                                        }
                                        else
                                        {
                                            //核销失败重置参数
                                            allowanceMinutes = 0;
                                            allowanceAmount = 0;
                                            allowanceId = string.Empty;
                                        }
                                    }
                                }
                                #endregion

                                #region 会员权益
                                if (supportDeduction.Contains(DeductionType.Right) && orderPrice > 0 && mallCardRes != null)
                                {
                                    if (userRes != null)
                                    {
                                        var rightLog = await memberRightsLogRepo.GetAsync(x => x.MallID == mallID && x.UID == userRes.ID
                                                                && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
                                        var memRight = await parkDeduService.GetMemberRight(mallID, mallCardRes.CardNo, mallCardRes.Mobile, mallCard, park);
                                        if (rightLog == null && memRight.Code == 1)
                                        {
                                            var memberRights = park.MemberRights.Find(x => x.MemberLevel == mallCardRes.CardTitle);
                                            if (memberRights != null)
                                            {
                                                if (memberRights.RightType == Enum.MallAllowanceType.Cash)
                                                {
                                                    rightAmount = memberRights.MemberAmount;
                                                    if (rightAmount > 0)
                                                        rightInfo = string.Format("{1}会员免<span>{0}元</span>停车费", (rightAmount / (double)100.0).ToString("f2"), mallCardRes.CardTitle);
                                                }
                                                else
                                                {
                                                    rightMinutes = memberRights.MemberTime;
                                                    if (rightMinutes > 0)
                                                        rightInfo = string.Format("{1}会员免<span>{0}</span>停车费", rightMinutes.Revert(), mallCardRes.CardTitle);
                                                }
                                            }
                                            rightId = memRight.Data.RightID;
                                        }

                                        if (rightLog != null && memRight.Code == 1)
                                            rightInfo = string.Format("{0}会员免<span>{1}</span>停车费", mallCardRes.CardTitle, mallCardRes.CardTitle.Equals("至尊卡") ? "全额" : "3小时");

                                        if (!string.IsNullOrWhiteSpace(rightId) && rightAmount > 0)
                                        {
                                            var memberRight = await parkDeduService.UseMemberRight(order.MallID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, rightId);
                                            if (memberRight.Code != 1)//失败了继续往下走
                                            {
                                                //order.VerifyStatus = Enum.VerifyStatus.RightVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                                //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单会员权益核销失败", order.OrderTradeNo);
                                                log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, memberRight.Message));
                                                await parkFeeOrderLogRepo.InsertAsync(log);
                                                //核销失败重置参数
                                                rightMinutes = 0;
                                                rightAmount = 0;
                                                rightInfo = "无";
                                                rightId = string.Empty;
                                            }
                                            else
                                            {
                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单会员权益核销成功", order.OrderTradeNo);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);

                                                orderPrice -= rightAmount;//现在只支持金额，不支持时长
                                                freeAmount += rightAmount;
                                            }
                                        }
                                        else
                                        {
                                            //核销失败重置参数
                                            rightMinutes = 0;
                                            rightAmount = 0;
                                            rightInfo = "无";
                                            rightId = string.Empty;
                                        }
                                    }
                                }
                                #endregion

                                #region 优惠券
                                if (supportDeduction.Contains(DeductionType.Coupon) && orderPrice > 0 && mallCardRes != null)
                                {
                                    List<Tuple<double, ParkCouponModel>> coupons = new List<Tuple<double, ParkCouponModel>>();
                                    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, userRes.ID, park.ID);
                                    if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                                    {
                                        ParkCouponModel coupon = null;
                                        var couponAmountOffsetList = parkCouponList.Data.Where(x => x.CouponAmountOffset > 0);
                                        var couponTimeOffsetList = parkCouponList.Data.Where(x => x.CouponTimeOffset > 0);
                                        if (couponAmountOffsetList.Count() > 0)
                                        {
                                            foreach (var couponList in couponAmountOffsetList)
                                            {
                                                coupons.Add(new Tuple<double, ParkCouponModel>((double)((decimal)orderPrice - (decimal)couponList.CouponAmountOffset), couponList));
                                            }

                                            //优先覆盖停车费
                                            if (coupons.Count(x => x.Item1 <= 0) > 0)
                                            {//先找出大于停车费的，选一张最小的
                                                var templist = coupons.Where(x => x.Item1 <= 0);
                                                coupon = templist.Where(x => x.Item1 == templist.Max(y => y.Item1)).OrderBy(x => x.Item2.ExpireTime).First().Item2;
                                            }
                                            else
                                            {
                                                //再找出小于停车费的，选一张最大的
                                                var templist = coupons.Where(x => x.Item1 > 0);
                                                coupon = templist.Where(x => x.Item1 == templist.Min(y => y.Item1)).OrderBy(x => x.Item2.ExpireTime).First().Item2;
                                            }
                                            //coupon = coupons.Where(x => x.Item1 == coupons.Min(y => y.Item1)).OrderBy(x => x.Item2.ExpireTime).First().Item2;
                                        }
                                        else
                                        {
                                            coupon = couponTimeOffsetList.OrderByDescending(x => x.CouponTimeOffset).ThenBy(x => x.ExpireTime).First();
                                        }

                                        couponMinutes = coupon != null ? coupon.CouponTimeOffset : 0;
                                        couponAmount = coupon != null ? coupon.CouponAmountOffset : 0;
                                        couponId = coupon != null ? coupon.CouponId : string.Empty;
                                    }
                                    if (!string.IsNullOrWhiteSpace(couponId) && couponAmount > 0)
                                    {
                                        if (!string.IsNullOrWhiteSpace(couponId) && !couponId.Equals("0"))
                                        {
                                            var parkCoupon = await parkDeduService.UseParkCoupon(order.MallID, order.UID, couponId, mallName: order.MallName);
                                            if (parkCoupon.Code != 1)//失败了继续往下走
                                            {
                                                //order.VerifyStatus = Enum.VerifyStatus.CouponVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                                //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券（ID:{1}）核销失败,原因：{2}", order.OrderTradeNo, couponId, parkCoupon.Message);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);
                                                //核销失败重置参数
                                                couponMinutes = 0;
                                                couponAmount = 0;
                                                couponId = string.Empty;
                                            }
                                            else
                                            {
                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券核销成功,券码：{1}", order.OrderTradeNo, couponId);
                                                log = new ParkFeeOrderLog(order, desc);
                                                await parkFeeOrderLogRepo.InsertAsync(log);

                                                orderPrice -= couponAmount;//现在只支持金额，不支持时长
                                                freeAmount += couponAmount;
                                            }
                                        }

                                    }
                                    else
                                    {
                                        //核销失败重置参数
                                        couponMinutes = 0;
                                        couponAmount = 0;
                                        couponId = string.Empty;
                                    }
                                }
                                #endregion

                                #region 积分
                                if (supportDeduction.Contains(DeductionType.Bonus) && orderPrice > 0 && mallCardRes != null)
                                {
                                    string bonusMsg = "";
                                    ParkBonusRules parkBonusRules = null;
                                    Dictionary<string, double> dic = new Dictionary<string, double>();
                                    DateTime time = DateTime.Now;
                                    List<double> bonusConvertTime = new List<double>();
                                    List<ParkBonusRules> newParkBonusRulesList = new List<ParkBonusRules>();
                                    int deductionType = 0;
                                    if (supportDeduction.Contains(DeductionType.Bonus) && orderPrice > 0 && mallCardRes != null && mallCardRes.Bonus > 0)
                                    {
                                        //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                                        foreach (ParkBonusRules parkBonusRulesList in park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                                        {
                                            switch (parkBonusRulesList.BonusConvertTimeType)
                                            {
                                                case Enum.BonusConvertTimeType.PlanTime:
                                                    if (time >= parkBonusRulesList.PlanStartTime && time <= parkBonusRulesList.PlanEndTime)
                                                        newParkBonusRulesList.Add(parkBonusRulesList);
                                                    break;
                                                case Enum.BonusConvertTimeType.Holiday:
                                                    var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);
                                                    if (calendarList.Contains(time.ToString("yyyy-MM-dd")))
                                                        newParkBonusRulesList.Add(parkBonusRulesList);
                                                    break;
                                                case Enum.BonusConvertTimeType.Workday:
                                                    if (time.DayOfWeek != DayOfWeek.Saturday && time.DayOfWeek != DayOfWeek.Sunday)
                                                        newParkBonusRulesList.Add(parkBonusRulesList);
                                                    break;
                                                case Enum.BonusConvertTimeType.Weekend:
                                                    if (time.DayOfWeek == DayOfWeek.Saturday || time.DayOfWeek == DayOfWeek.Sunday)
                                                        newParkBonusRulesList.Add(parkBonusRulesList);
                                                    break;
                                                case Enum.BonusConvertTimeType.AllTime:
                                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        if (newParkBonusRulesList != null && newParkBonusRulesList.Count > 0)
                                        {
                                            //当前时间段对应的积分规则
                                            parkBonusRules = (ParkBonusRules)newParkBonusRulesList.Find(x => x.BonusConvertTimeType == newParkBonusRulesList.Min(y => y.BonusConvertTimeType));
                                            deductionType = parkBonusRules.DeductionType;
                                            //积分使用次数限制
                                            if (parkBonusRules.BonusLimitType == 1 || (parkBonusRules.BonusLimitType == 0 && await parkBonusLogRepo.GetBonusNumber(mallID, park.ID, userRes.ID, time) < parkBonusRules.Number))
                                            {
                                                //积分抵扣金额
                                                if (parkBonusRules.DeductionType == 0)
                                                {
                                                    //定制
                                                    double bonusRules = parkBonusRules.NewBonusConvertRules;
                                                    if (double.TryParse(mallID.GetDefaultConfig(mallCardRes.CardTitle), out bonusRules)) parkBonusRules.NewBonusConvertRules = bonusRules;

                                                    if (parkBonusRules.NewBonusConvertUnit == 0) parkBonusRules.NewBonusConvertUnit = 1;

                                                    if (parkBonusRules.NewIsOpenBonusUnit)
                                                    {
                                                        if (parkBonusRules.LeastBonus == 0 || ((parkBonusRules.LeastBonus % parkBonusRules.NewBonusConvertRules) != 0)) parkBonusRules.LeastBonus = 1 * parkBonusRules.NewBonusConvertRules;
                                                        //最小兑换单位对应积分数
                                                        var leastBonusUnit = parkBonusRules.LeastBonus;
                                                        //最小兑换单位对应金额数
                                                        var leastBonusMoney = Math.Floor(leastBonusUnit / parkBonusRules.NewBonusConvertRules * parkBonusRules.NewBonusConvertUnit);
                                                        //车费对应最大抵扣金额（向下取整）
                                                        var leastMoney = Math.Ceiling(Math.Floor(orderPrice / leastBonusMoney / (double)100.0) * leastBonusMoney);
                                                        //车费最大抵扣积分（向下取整）
                                                        var leastBonus = Math.Ceiling(leastMoney / parkBonusRules.NewBonusConvertUnit * parkBonusRules.NewBonusConvertRules);
                                                        //需要使用积分
                                                        needBonus = leastBonus >= mallCardRes.Bonus ? Math.Ceiling(Math.Floor(mallCardRes.Bonus / leastBonusUnit) * leastBonusUnit) : leastBonus;
                                                        //设置了用户最多可使用
                                                        if (parkBonusRules.MaxBonbus > 0)
                                                            needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                                        if (mallCardRes.Bonus < leastBonusUnit || needBonus == 0)
                                                        {
                                                            bonusMsg = "当前积分暂不可抵扣车费";
                                                            needBonus = 0;
                                                        }
                                                    }
                                                    else
                                                    {

                                                        //根据当前停车费计算需要多少积分
                                                        //如果积分不够的话，则用积分计算可以抵扣多少停车费
                                                        double needMaxBonus = Math.Ceiling(orderPrice * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                                        needBonus = needMaxBonus >= mallCardRes.Bonus ? mallCardRes.Bonus : needMaxBonus;

                                                        //设置了用户最多可使用
                                                        if (parkBonusRules.MaxBonbus > 0)
                                                            needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                                    }

                                                    bonusAmount = Math.Round((needBonus / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero);
                                                    if (needBonus > 0) bonusMsg = string.Format("可使用{0}积分抵扣{1}元", needBonus, ((decimal)bonusAmount / (decimal)100.0).ToString("f2"));
                                                }
                                                ////积分抵扣时长
                                                //else if (parkBonusRules.DeductionType == 1)
                                                //{
                                                //    bonusMsg = "请选择抵扣积分项";
                                                //    //最多可用积分
                                                //    var mostBonus = Math.Floor(mallCardRes.Bonus / parkBonusRules.NewBonusConvertRules);
                                                //    bonusConvertTime.Add(mostBonus);
                                                //    //最多可用时长
                                                //    var mostTime = Math.Ceiling(parkFee.Data.ParkingMinutes / ((parkBonusRules.NewBonusConvertTimeUnit == 0) ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                                                //    bonusConvertTime.Add(mostTime);
                                                //    if (parkBonusRules.MaxBonbus > 0)
                                                //        bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                                                //    for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                                                //    {
                                                //        dic.Add((parkBonusRules.NewBonusConvertRules * i).ToString("f2"), parkBonusRules.NewBonusConvertTime * i);
                                                //    }
                                                //    newBonusConvertTimeUnit = parkBonusRules.NewBonusConvertTimeUnit;

                                                //    if (dic.Count == 0)
                                                //        bonusMsg = "当前积分暂不可抵扣车费";
                                                //}
                                            }
                                            else
                                            {
                                                bonusMsg = "您本日可用积分抵扣的次数不足";
                                            }
                                        }
                                    }

                                    #region 扣减积分分成两种情况，标准是按算出来的needBonus来扣减，定制的是按钱来扣减，直接传钱过去就行
                                    if (mallID == 10057 || mallID == 10345)
                                    {
                                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                                        {
                                            MallID = mallID,
                                            UserID = order.UID,
                                            BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu,
                                            Cost = (double)((decimal)orderPrice / (decimal)100.0),
                                            RefID = order.OrderTradeNo,
                                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                                            IsAsynchronous = true,
                                        });

                                        if (bonusPostResponse.Code != 1)
                                        {
                                            //order.VerifyStatus = Enum.VerifyStatus.BounsVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                            //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减失败", order.OrderTradeNo);
                                            log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, bonusPostResponse.Message));
                                            await parkFeeOrderLogRepo.InsertAsync(log);
                                            //没有核销成功，重置参数
                                            needBonus = 0;
                                            bonusMinutes = 0;
                                            bonusAmount = 0;
                                        }
                                        else
                                        {

                                            //这个情况比较特殊，因为可以负积分<与其他项目不同
                                            needBonus = bonusPostResponse.Data != null ? bonusPostResponse.Data.Park_Bonus : 0;
                                            bonusMinutes = 0;
                                            bonusAmount = orderPrice;

                                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减成功,扣减金额{1}分,当前用户积分{2}", order.OrderTradeNo, bonusAmount, mallCardRes.Bonus);
                                            log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                                            await parkFeeOrderLogRepo.InsertAsync(log);

                                            orderPrice -= bonusAmount;
                                            freeAmount += bonusAmount;
                                        }
                                    }
                                    else
                                    {
                                        if (needBonus > 0 && bonusAmount > 0)
                                        {
                                            // 核销积分
                                            var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                                            {
                                                MallID = order.MallID,
                                                UserID = order.UID,
                                                Bonus = -needBonus,
                                                BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                                                BonusTime = DateTime.Now,
                                                Reason = "停车费扣减",
                                                RefID = order.OrderTradeNo,
                                                Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                                                Cost = (double)((decimal)orderPrice / (decimal)100.0),
                                                IsAsynchronous = true,
                                            });

                                            if (bonusPostResponse.Code != 1)
                                            {
                                                //order.VerifyStatus = Enum.VerifyStatus.BounsVerifyFail;//无感支付核销失败了以后，不需要更新订单
                                                //await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减失败", order.OrderTradeNo);
                                                log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, bonusPostResponse.Message));
                                                await parkFeeOrderLogRepo.InsertAsync(log);
                                                //没有核销成功，重置参数
                                                needBonus = 0;
                                                bonusMinutes = 0;
                                                bonusAmount = 0;
                                            }
                                            else
                                            {
                                                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减成功,扣减积分数{1},当前用户积分{2}", order.OrderTradeNo, needBonus, mallCardRes.Bonus);
                                                log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                                                await parkFeeOrderLogRepo.InsertAsync(log);

                                                orderPrice -= bonusAmount;
                                                freeAmount += bonusAmount;
                                            }
                                        }
                                        else
                                        {
                                            //没有核销成功，重置参数
                                            needBonus = 0;
                                            bonusMinutes = 0;
                                            bonusAmount = 0;
                                        }
                                    }
                                    #endregion

                                }
                                #endregion

                                //再次更新价格和各优惠字段
                                order.ThirdPrivilegeID = privilegeID;
                                order.ThirdPrivileges = privilegeInfo;
                                order.ThirdPrivilegeAmountOffset = privilegeAmount;
                                order.ThirdPrivilegeTimeOffset = privilegeMinutes;
                                order.MemberRightsID = rightId;
                                order.MemberRights = rightInfo;
                                order.MemberRightTimeOffset = rightMinutes;
                                order.MemberRightAmountOffset = rightAmount;
                                order.MallAllowanceID = allowanceId;
                                order.MallTimeOffset = allowanceMinutes;
                                order.MallAmountOffset = allowanceAmount;
                                order.CouponCodes = couponId;
                                order.CouponAmountOffset = couponAmount;
                                order.CouponTimeOffset = couponMinutes;
                                order.Bonus = needBonus;
                                order.BonusAmountOffset = bonusAmount;
                                order.BonusTimeOffset = bonusMinutes;
                                order.FreeMinutes = freeMinutes;
                                order.FreeAmount = freeAmount;
                                order.OrderPrice = orderPrice < 0 ? 0 : orderPrice;
                                order.Memo = string.Format("该单会员权益抵扣{0}分钟,抵扣{1}分，共抵扣{2}分，商场补贴抵扣{3}分钟，抵扣{4}分，共抵扣{5}分，停车券{6}抵扣{7}分钟，抵扣{8}分，共抵扣{9}分,第三方优惠抵扣{10}分，积分抵扣{11}分钟，抵扣{12}分，共抵扣{13}分",
                    rightMinutes, rightAmount, order.MemberRightAmountOffset, order.MallTimeOffset, order.MallAmountOffset
                    , order.MallAmountOffset, order.CouponCodes, couponMinutes, couponAmount
                    , order.CouponAmountOffset, order.ThirdPrivilegeAmountOffset
                    , order.BonusTimeOffset, order.BonusAmountOffset, order.BonusAmountOffset);


                                desc = order.Memo;
                                log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                                await parkFeeOrderLogRepo.InsertAsync(log);

                                if (!string.IsNullOrEmpty(rightId))
                                {
                                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, (int)order.MemberRightAmountOffset));
                                }
                                if (!string.IsNullOrEmpty(allowanceId))
                                {
                                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                                }
                                if (!string.IsNullOrEmpty(couponId))
                                {
                                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                                }
                                if (needBonus > 0)
                                {
                                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));
                                }

                                #endregion

                                //最后剩余的钱用免密支付
                                if (orderPrice > 0)
                                {
                                    //先更新会员信息
                                    order.VerifyStatus = VerifyStatus.VerifySuccess;
                                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                                    result = await PayOrderByAuthChannel(enterInfo, order, parkAuthConfig, errorMsg);
                                    return result;
                                }
                                else
                                {
                                    order.OrderStatus = PayOrderStatus.Payed;
                                    order.PayTime = DateTime.Now;
                                    order.PayType = PayType.NoSelect;//权益抵扣完成的全部显示成无
                                    order.UpdateTime = DateTime.Now;
                                    order.ExternCallStatus = ExternCallStatus.Success;
                                    order.VerifyStatus = VerifyStatus.VerifySuccess;
                                    order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20
                                    order.PayChannel = 2;
                                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);


                                    desc = string.Format("业务系统--->交易号为:{0}的待支付的订单更改状态为已支付", order.OrderTradeNo);
                                    log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                                    await parkFeeOrderLogRepo.InsertAsync(log);
                                }
                            }
                            else
                            {
                                //没有查到用户也直接支付
                                //调起支付中心支付
                                result = await PayOrderByAuthChannel(enterInfo, order, parkAuthConfig, errorMsg);
                                return result;
                            }
                        }
                        else
                        {
                            //没有查到用户也直接支付
                            //调起支付中心支付
                            result = await PayOrderByAuthChannel(enterInfo, order, parkAuthConfig, errorMsg);
                            return result;
                        }
                    }
                    else
                    {
                        //没有权益直接支付
                        //调起支付中心支付
                        result = await PayOrderByAuthChannel(enterInfo, order, parkAuthConfig, errorMsg);
                        return result;
                    }
                    #endregion

                    #region 构建返回数据
                    result.Data = new PayOrderOpenModel();
                    result.Data.OrderTradeNo = order.OrderTradeNo;
                    result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                    result.Data.ParkingFee = order.ParkingFee.ToString();
                    result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                    result.Data.Deduction = order.FreeAmount.ToString();
                    result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                    result.Data.IsFixed = order.OrderStatus == PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                    #endregion

                    #region 积分、券使用日志(后期实时积分会迭代此处)
                    if (order.UID > 0 || !string.IsNullOrWhiteSpace(order.OpenId))
                    {
                        if (!string.IsNullOrWhiteSpace(order.CouponCodes) && !order.CouponCodes.Equals("0"))
                            order.CouponCodes.Split(',').ToList().ForEach(x => parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
                    }
                    #endregion
                }
            }
            catch (InvokeTimeoutException itex)
            {
                // 创建退款单
                if (order != null)
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->向支付中心发起免密代扣失败，原因：{0}，创建回滚单", itex.Message), "发起免密代扣失败", order);

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = itex.Message;
                return result;
            }
            catch (Exception ex)
            {
                // 创建退款单
                if (order != null)
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->向支付中心发起免密代扣失败，原因：{0}，创建回滚单", ex.Message), "发起免密代扣失败", order);

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 接口幂等性判断
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public PayOrderOpenResponse IdempotenceOfOrder(ParkFeeOrder order)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();
            if (order != null)
            {
                switch (order.OrderStatus)
                {
                    case PayOrderStatus.WaitPay:
                        result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                        result.Message = "订单已创建，支付中，请用同样参数重新发起调用获得支付结果";
                        return result;
                        break;
                    case PayOrderStatus.Payed:
                        //判断是否超过15分钟，如果超过15分钟，则返回订单已完成
                        if (order.UpdateTime.AddMinutes(15) > DateTime.Now)
                        {
                            result.Code = 1;
                            result.Message = "";
                            result.Data = new PayOrderOpenModel();
                            result.Data.OrderTradeNo = order.OrderTradeNo;
                            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                            result.Data.ParkingFee = order.ParkingFee.ToString();
                            result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                            result.Data.Deduction = order.FreeAmount.ToString();
                            result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                            result.Data.IsFixed = (int)OrderFixed.Fixed;
                            return result;
                        }
                        else
                        {
                            result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                            result.Message = "OutOrderNo重复，请更换后发起一笔新的交易请求";
                            return result;
                        }
                        break;
                    default:
                        result.Code = Code.CodeEnum.NeedCreateOrderAgain.GetValue();
                        result.Message = "代扣失败，请更改订单号重新下单";
                        return result;
                        break;
                }

                //// 接口幂等性
                //if (order.VerifyStatus == VerifyStatus.NotVerify)
                //{
                //    result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                //    result.Message = "订单已创建，等待抵扣核销";
                //    return result;
                //}
                //else if (order.VerifyStatus == VerifyStatus.VerifySuccess)
                //{
                //    if (order.OrderStatus == PayOrderStatus.WaitPay)
                //    {
                //        result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                //        result.Message = "订单已创建，等待代扣";
                //        return result;
                //    }
                //    else if (order.OrderStatus == PayOrderStatus.Payed)
                //    {
                //        result.Data = new PayOrderOpenModel();
                //        result.Data.OrderTradeNo = order.OrderTradeNo;
                //        result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                //        result.Data.ParkingFee = order.ParkingFee.ToString();
                //        result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                //        result.Data.Deduction = order.FreeAmount.ToString();
                //        result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                //        return result;
                //    }
                //    else
                //    {
                //        result.Code = Code.CodeEnum.NeedCreateOrderAgain.GetValue();
                //        result.Message = "代扣失败，请更改订单号重新下单";
                //        return result;
                //    }
                //}
                //else
                //{
                //    result.Code = Code.CodeEnum.NeedCreateOrderAgain.GetValue();
                //    result.Message = "抵扣核销失败，请更改订单号重新下单";
                //    return result;
                //}
            }
            return result;
        }

        /// <summary>
        /// 创建关闭的订单，并置为现金支付
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> RenderCloseOrder(long mallID, string parkCode, string plateNo, string outOrderNo
            , int parkingMinutes, int parkingTotalFee, int parkingFee, int paidAmount
            , EnterInfo enterInfo
            , Entity.Park park
            , string message)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();
            ParkFeeOrder order = null;

            #region 创建订单
            order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes) && x.ThirdParkCode == parkCode && x.FeeID == outOrderNo);

            //判断订单幂等性
            result = IdempotenceOfOrder(order);
            if (result.Code != 1)
            {
                return result;
            }



            #region 线上失败订单
            order = new ParkFeeOrder();
            order.MemberRightsID = "";
            order.MemberRights = "";
            order.MemberRightTimeOffset = 0;
            order.MemberRightAmountOffset = 0;
            order.MallAllowanceID = "";
            order.MallTimeOffset = 0;
            order.MallAmountOffset = 0;
            order.CouponCodes = "";
            order.CouponAmountOffset = 0;
            order.CouponTimeOffset = 0;
            order.Bonus = 0;
            order.BonusAmountOffset = 0;
            order.BonusTimeOffset = 0;
            order.FreeMinutes = 0;
            order.FreeAmount = 0;
            order.PlateNo = plateNo;
            order.EntryTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
            order.SerialNumber = enterInfo.TradeID;//add by wulefu 2018-04-20
            order.Memo = "";
            order.Extensions = message;
            order.FeeID = outOrderNo;
            order.MallID = mallID;
            order.MallName = park.MallName;
            order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
            order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, PayType.Cash);
            order.OrderPrice = parkingFee;
            order.ParkID = park.ID;
            order.ThirdParkCode = parkCode;
            order.ThirdPayParkID = park.ThirdPayParkID;
            order.PaidAmount = paidAmount;
            order.ParkingFee = parkingFee;
            order.ParkingTotalFee = parkingTotalFee;
            order.ParkingMinutes = parkingMinutes;
            //order.PayType = PayType.NoSelect;
            order.UID = 0;
            order.OpenId = "";
            order.ParkName = park.ParkName;
            order.PayChannel = 2;
            order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));

            order.OrderStatus = PayOrderStatus.Payed;
            order.PayTime = null;
            order.PayType = PayType.NoSelect;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Fail;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "业务系统--->" + message));

            #endregion

            #region 线下缴费成功订单
            order = new ParkFeeOrder();
            order.MemberRightsID = "";
            order.MemberRights = "";
            order.MemberRightTimeOffset = 0;
            order.MemberRightAmountOffset = 0;
            order.MallAllowanceID = "";
            order.MallTimeOffset = 0;
            order.MallAmountOffset = 0;
            order.CouponCodes = "";
            order.CouponAmountOffset = 0;
            order.CouponTimeOffset = 0;
            order.Bonus = 0;
            order.BonusAmountOffset = 0;
            order.BonusTimeOffset = 0;
            order.FreeMinutes = 0;
            order.FreeAmount = 0;
            order.PlateNo = plateNo;
            order.EntryTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
            order.SerialNumber = enterInfo.TradeID;//add by wulefu 2018-04-20
            order.Memo = "";
            order.Extensions = message;
            order.FeeID = outOrderNo;
            order.MallID = mallID;
            order.MallName = park.MallName;
            order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
            order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, PayType.Cash);
            order.OrderPrice = parkingFee;
            order.ParkID = park.ID;
            order.ThirdParkCode = parkCode;
            order.ThirdPayParkID = park.ThirdPayParkID;
            order.PaidAmount = paidAmount;
            order.ParkingFee = parkingFee;
            order.ParkingTotalFee = parkingTotalFee;
            order.ParkingMinutes = parkingMinutes;
            //order.PayType = PayType.NoSelect;
            order.UID = 0;
            order.OpenId = "";
            order.ParkName = park.ParkName;
            order.PayChannel = 1;
            order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));

            order.OrderStatus = PayOrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.PayType = PayType.Cash;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
            #endregion

            #endregion

            #region 构建返回数据
            result.Data = new PayOrderOpenModel();
            result.Data.OrderTradeNo = order.OrderTradeNo;
            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
            result.Data.ParkingFee = order.ParkingFee.ToString();
            result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
            result.Data.Deduction = order.FreeAmount.ToString();
            result.Data.RemainFee = order.OrderPrice.ToString();
            result.Data.IsFixed = (int)OrderFixed.UnFixed;//返回未结清
            #endregion

            return result;
        }


        /// <summary>
        /// 创建0元订单，并置为已支付状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> RenderZeroOrder(long mallID, string parkCode, string plateNo, string outOrderNo
            , int parkingMinutes, int parkingTotalFee, int parkingFee, int paidAmount
            , EnterInfo enterInfo
            , Entity.Park park)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();
            ParkFeeOrder order = null;

            #region 创建订单
            order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes) && x.ThirdParkCode == parkCode && x.FeeID == outOrderNo);

            //判断订单幂等性
            result = IdempotenceOfOrder(order);
            if (result.Code != 1)
            {
                return result;
            }

            order = new ParkFeeOrder();
            order.MemberRightsID = "";
            order.MemberRights = "";
            order.MemberRightTimeOffset = 0;
            order.MemberRightAmountOffset = 0;
            order.MallAllowanceID = "";
            order.MallTimeOffset = 0;
            order.MallAmountOffset = 0;
            order.CouponCodes = "";
            order.CouponAmountOffset = 0;
            order.CouponTimeOffset = 0;
            order.Bonus = 0;
            order.BonusAmountOffset = 0;
            order.BonusTimeOffset = 0;
            order.FreeMinutes = 0;
            order.FreeAmount = 0;
            order.PlateNo = plateNo;
            order.EntryTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
            order.SerialNumber = enterInfo.TradeID;//add by wulefu 2018-04-20
            order.Memo = "";
            order.Extensions = "";
            order.FeeID = outOrderNo;
            order.MallID = mallID;
            order.MallName = park.MallName;
            order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
            order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, PayType.Cash);
            order.OrderPrice = 0;
            order.ParkID = park.ID;
            order.ThirdParkCode = parkCode;
            order.ThirdPayParkID = park.ThirdPayParkID;
            order.PaidAmount = paidAmount;
            order.ParkingFee = parkingFee;
            order.ParkingTotalFee = parkingTotalFee;
            order.ParkingMinutes = parkingMinutes;
            //order.PayType = PayType.NoSelect;
            order.UID = 0;
            order.OpenId = "";
            order.ParkName = park.ParkName;
            order.PayChannel = 0;
            order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));

            order.OrderStatus = PayOrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.PayType = PayType.Cash;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
            #endregion

            #region 构建返回数据
            result.Data = new PayOrderOpenModel();
            result.Data.OrderTradeNo = order.OrderTradeNo;
            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
            result.Data.ParkingFee = order.ParkingFee.ToString();
            result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
            result.Data.Deduction = order.FreeAmount.ToString();
            result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
            result.Data.IsFixed = order.OrderStatus == PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
            #endregion

            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "业务系统--->订单已结清"));

            return result;
        }


        /// <summary>
        /// 无感支付支付失败以后，生成一笔线下现金成功订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> RenderNoSecOrder(EnterInfo enterInfo, ParkFeeOrder orderOld)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();
            ParkFeeOrder order = null;

            order = new ParkFeeOrder();
            order.MemberRightsID = "";
            order.MemberRights = "";
            order.MemberRightTimeOffset = 0;
            order.MemberRightAmountOffset = 0;
            order.MallAllowanceID = "";
            order.MallTimeOffset = 0;
            order.MallAmountOffset = 0;
            order.CouponCodes = "";
            order.CouponAmountOffset = 0;
            order.CouponTimeOffset = 0;
            order.Bonus = 0;
            order.BonusAmountOffset = 0;
            order.BonusTimeOffset = 0;
            order.FreeMinutes = 0;
            order.FreeAmount = 0;
            order.PlateNo = orderOld.PlateNo;
            order.EntryTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
            order.SerialNumber = enterInfo.TradeID;//add by wulefu 2018-04-20
            order.Memo = "";
            order.Extensions = "";
            order.FeeID = orderOld.FeeID;
            order.MallID = orderOld.MallID;
            order.MallName = orderOld.MallName;
            order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(orderOld.MallID);
            order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(orderOld.MallID, PayType.Cash);
            order.OrderPrice = orderOld.ParkingFee;
            order.ParkID = orderOld.ParkID;
            order.ThirdParkCode = orderOld.ThirdParkCode;
            order.ThirdPayParkID = orderOld.ThirdPayParkID;
            order.PaidAmount = orderOld.PaidAmount;
            order.ParkingFee = orderOld.ParkingFee;
            order.ParkingTotalFee = orderOld.ParkingTotalFee;
            order.ParkingMinutes = orderOld.ParkingMinutes;
            //order.PayType = PayType.NoSelect;
            order.UID = orderOld.UID;
            order.OpenId = orderOld.OpenId;
            order.ParkName = orderOld.ParkName;
            order.PayChannel = 1;
            order.MemberInfo = orderOld.MemberInfo;
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));

            order.OrderStatus = PayOrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.PayType = PayType.Cash;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);


            return result;
        }

        /// <summary>
        /// 微信或支付宝免密支付，调起支付中心
        /// </summary>
        /// <param name="enterInfo"></param>
        /// <param name="order"></param>
        /// <param name="parkAuthConfig"></param>
        /// <returns></returns>
        public async Task<PayOrderOpenResponse> PayOrderByAuthChannel(EnterInfo enterInfo, ParkFeeOrder order, ParkAuthConfig parkAuthConfig, string errorMsg,BindCarInfo bindCarInfo=null)
        {
            PayOrderOpenResponse result = new PayOrderOpenResponse();

            #region 待支付金额大于0的前提下,判断是否支持免密 并做代扣处理
            if (parkAuthConfig.IsSupportNoPwdPay)
            {
                //edit by wulefu 20190509
                //按商场设置的优先级来扣款
                foreach (var item in parkAuthConfig.AuthChannels)
                {
                    switch (item)
                    {
                        case AuthChannel.AliPay:

                            #region 支付宝免密
                            order = await PayOrderByAli(enterInfo, order, errorMsg);
                            #endregion
                            break;
                        case AuthChannel.WeiXinPay:
                            order = await PayOrderByWeiXin(enterInfo, order, errorMsg);
                            break;
                        case AuthChannel.ChinaUnionPay:
                            //等待接入
                            order = await PayOrderByChinaUnionPay(enterInfo, order, errorMsg, bindCarInfo);
                            break;
                        default:
                            //没有代扣渠道时，直接记录失败
                            errorMsg = "";
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->代扣渠道为无,且还有未支付费用,则订单失败", errorMsg)));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(enterInfo, order);
                            break;
                    }
                }
                
                if (order.OrderStatus != PayOrderStatus.Payed)//不判断免密支付失败是否回滚 edit by wulefu 2018-05-22
                {
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->向支付中心发起免密代扣失败，原因：{0}，创建回滚单", errorMsg), "发起免密代扣失败", order);
                    
                    #region 构建返回数据
                    result.Data = new PayOrderOpenModel();
                    result.Data.OrderTradeNo = order.OrderTradeNo;
                    result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                    result.Data.ParkingFee = order.ParkingFee.ToString();
                    result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                    result.Data.Deduction = order.FreeAmount.ToString();
                    result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                    result.Data.IsFixed = order.OrderStatus == PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                    #endregion
                }
                else
                {
                    #region 构建返回数据
                    result.Data = new PayOrderOpenModel();
                    result.Data.OrderTradeNo = order.OrderTradeNo;
                    result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                    result.Data.ParkingFee = order.ParkingFee.ToString();
                    result.Data.PayMoney = order.OrderStatus == PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                    result.Data.Deduction = order.FreeAmount.ToString();
                    result.Data.RemainFee = order.OrderStatus == PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                    result.Data.IsFixed = order.OrderStatus == PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                    #endregion
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 支付宝免密代扣
        /// </summary>
        /// <param name="enterInfo"></param>
        /// <param name="order"></param>
        /// <param name="errorMsg"></param>
        /// <returns></returns>
        public async Task<ParkFeeOrder> PayOrderByAli(EnterInfo enterInfo,ParkFeeOrder order,string errorMsg)
        {
            bool isOpen = false;

            //渠道为支付宝
            AlipayParkService alipayParkService = new AlipayParkService(mallID: order.MallID, appid: "", privatekey: "", publickey: "");

            var agreementStatus = await alipayParkService.AgreementQuery(car_number: order.PlateNo);
            isOpen = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? true : false;
            
            if (isOpen)
            {
                PayOrderRequest payOrder = new PayOrderRequest();
                payOrder.OrderNo = order.OrderTradeNo;
                payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                payOrder.MallId = order.MallID;
                payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                payOrder.UserId = order.UID;
                payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                payOrder.PayTarget = 3;
                payOrder.CreateTime = DateTime.Now;
                payOrder.RouteParam = new Dictionary<string, string>();
                payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                payOrder.OrderType = "车场线下无感支付";
                payOrder.ParkingExtend = new ParkingExtenssion()
                {
                    AllowNoSecPay = true,
                    AllowWxNoSecPay = false,
                    CarNumber = order.PlateNo,
                    ParkingId = order.ParkID.ToString(),
                    AliParkingId = order.ThirdPayParkID,
                };
                var payRes = await Mc.PayCenter.Client.PayService.Instance.AliNoSecPayAsync(payOrder);
                if (payRes.Code != 1 || !payRes.Data.Success)
                {
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                        .Set(u => u.PayChannel, 2)
                        .Set(u => u.PayType, PayType.AliNoSec)
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                    errorMsg = payRes.Code != 1 ? payRes.Message : string.Format("下单结果：{0},查询结果：{1}", payRes.Data.Msg, payRes.Data.QueryMsg);
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是支付宝免密支付，原因：{0}", errorMsg)));

                    //失败以后生成一笔线下订单
                    await RenderNoSecOrder(enterInfo, order);
                }
                else
                {
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                        .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                        .Set(u => u.OrderStatus, PayOrderStatus.Payed)
                        .Set(u => u.OpenId, payRes.Data.AliUserId)
                        .Set(u => u.FWSIdentity, payRes.Data.AliUserId)
                        .Set(u => u.PayTime, payRes.Data.TradeTime)
                        .Set(u => u.PayType, PayType.AliNoSec)
                        .Set(u => u.PayChannel, 2)
                        .Set(u => u.PaymentPlatformTradeNo, payRes.Data.TransactionId)
                        .Set(u => u.PayOrderID, payRes.Data.PayOrderId)
                        .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                        .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                        .Set(u => u.PayStatus, PayOrderStatus.Payed)//add by wulefu 2018-05-3
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣成功，渠道是支付宝免密支付,更新订单状态为已支付，PayOrderID为{0}", payRes.Data.PayOrderId)));

                    // 如果绑车牌记录存在则更新记录中的代扣状态  edit by wulefu 20190509 不记录授权
                    //if (bindCarInfo != null)
                    //    await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.AliPay), writeConcern: WriteConcern.Acknowledged);

                    //现已不同步到支付宝 edit by wulefu 2019-11-21
                    //await parkFeeService.ParkFeeOrderSync("", "", "", "", DateTime.Now, order);
                }
            }
            else
            {//该车牌没有开通支付宝免密，则失败
                order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                    .Set(u => u.PayChannel, 2)
                    .Set(u => u.PayType, PayType.AliNoSec)
                    .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                errorMsg = "该车牌没有开通支付宝免密代扣";
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是支付宝免密支付，原因：{0}", errorMsg)));

                //失败以后生成一笔线下订单
                await RenderNoSecOrder(enterInfo, order);
            }

            return order;
        }

        /// <summary>
        /// 微信免密代扣
        /// </summary>
        /// <param name="enterInfo"></param>
        /// <param name="order"></param>
        /// <param name="errorMsg"></param>
        /// <returns></returns>
        public async Task<ParkFeeOrder> PayOrderByWeiXin(EnterInfo enterInfo, ParkFeeOrder order, string errorMsg)
        {
            #region 微信免密
            //入场通知中是微信或者入场通知中没有&商场中设置的是微信
            bool isOpen = true;
            //目前后台是查不了代扣状态，因为需要传递Openid字段
            if (isOpen)
            {
                PayOrderRequest payOrder = new PayOrderRequest();
                payOrder.OrderNo = order.OrderTradeNo;
                payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                payOrder.MallId = order.MallID;
                payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                payOrder.UserId = order.UID;
                payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                payOrder.PayTarget = 3;
                payOrder.CreateTime = DateTime.Now;
                payOrder.RouteParam = new Dictionary<string, string>();
                payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                payOrder.OrderType = "车场线下无感支付";
                payOrder.ParkingExtend = new ParkingExtenssion()
                {
                    AllowNoSecPay = false,
                    AllowWxNoSecPay = true,
                    CarNumber = order.PlateNo,
                    ParkingId = order.ParkName,
                    ChargingTime = order.ParkingMinutes * 60
                };
                var payRes = await Mc.PayCenter.Client.PayService.Instance.WxNoSecPayAsync(payOrder);
                if (payRes.Code != 1 || !payRes.Data.Success)
                {
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                        .Set(u => u.PayChannel, 2)
                        .Set(u => u.PayType, PayType.WxNoSec)
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                    errorMsg = payRes.Code != 1 ? payRes.Message : string.Format("失败代码：{0},失败描述：{1}", payRes.Data.ErrorCode == "VEHICLE_NOT_EXIST" ? (payRes.Data.ErrorCode + "(该车牌尚未绑定微信车主平台)") : payRes.Data.ErrorCode, payRes.Data.ErrorDesc);
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是微信免密支付，原因：{0}", errorMsg)));

                    //失败以后生成一笔线下订单
                    await RenderNoSecOrder(enterInfo, order);
                }
                else
                {
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                        .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                        .Set(u => u.OrderStatus, PayOrderStatus.Payed)//此处直接设为已支付，不管后面微信是否扣款
                                                                      //.Set(u => u.OpenId, "")
                                                                      //.Set(u => u.PayTime, payRes.Data.TradeTime)
                        .Set(u => u.PayType, PayType.WxNoSec)
                        .Set(u => u.PayChannel, 2)
                        //.Set(u => u.PaymentPlatformTradeNo, payRes.Data.TransactionId)
                        //.Set(u => u.PayOrderID, payRes.Data.PayOrderId)
                        .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                        .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                        .Set(u => u.PayStatus, PayOrderStatus.Payed)//add by wulefu 2018-05-3
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣成功，渠道是微信免密支付,更新订单状态为已支付")));

                }
            }
            else
            {//该车牌没有开通微信免密，则失败
                order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                    .Set(u => u.PayChannel, 2)
                    .Set(u => u.PayType, PayType.WxNoSec)
                    .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                errorMsg = "该车牌没有开通微信免密代扣";
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是微信免密支付，原因：{0}", errorMsg)));

                //失败以后生成一笔线下订单
                await RenderNoSecOrder(enterInfo, order);
            }

            return order;
            #endregion
        }

        /// <summary>
        /// 银联免密代扣
        /// </summary>
        /// <param name="enterInfo"></param>
        /// <param name="order"></param>
        /// <param name="errorMsg"></param>
        /// <returns></returns>
        public async Task<ParkFeeOrder> PayOrderByChinaUnionPay(EnterInfo enterInfo, ParkFeeOrder order, string errorMsg,BindCarInfo bindCarInfo)
        {
            bool isOpen = false;

            if (bindCarInfo != null)
            {
                //先判断该车牌是否有代扣状态，如果有代扣状态，则直接扣减，如果没有，则先去支付查有没有开通
                //渠道为支付宝
                CUPCarService cupCarService = new CUPCarService();
                CUPBindInfoRequest request = new CUPBindInfoRequest()
                {
                    MallID = order.MallID,
                    UID = bindCarInfo.UID
                };
                var agreementStatus = await cupCarService.GetCUPBindStatus(request);//此处还会返回银联相关的参数，到时候用于无感支付接口

                isOpen = agreementStatus.Code == 1 && agreementStatus.Data.Status == CUPBindStatus.Normal ? true : false;

                //抵扣程序还需要修改
                if (isOpen)
                {
                    PayOrderRequest payOrder = new PayOrderRequest();
                    payOrder.OrderNo = order.OrderTradeNo;
                    payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                    payOrder.MallId = order.MallID;
                    payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                    payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    payOrder.UserId = order.UID;
                    payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                    payOrder.PayTarget = 3;
                    payOrder.CreateTime = DateTime.Now;
                    payOrder.RouteParam = new Dictionary<string, string>();
                    payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                    payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                    payOrder.OrderType = "车场线下无感支付";
                    payOrder.ParkingExtend = new ParkingExtenssion()
                    {
                        AllowNoSecPay = true,
                        AllowWxNoSecPay = false,
                        CarNumber = order.PlateNo,
                        ParkingId = order.ParkID.ToString(),
                        AliParkingId = order.ThirdPayParkID,
                    };
                    var payRes = await Mc.PayCenter.Client.PayService.Instance.AliNoSecPayAsync(payOrder);//此处需要修改
                    if (payRes.Code != 1 || !payRes.Data.Success)
                    {
                        order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                            .Set(u => u.PayChannel, 2)
                            .Set(u => u.PayType, PayType.AliNoSec)//此处需要修改
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                        errorMsg = payRes.Code != 1 ? payRes.Message : string.Format("下单结果：{0},查询结果：{1}", payRes.Data.Msg, payRes.Data.QueryMsg);
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是银联免密支付，原因：{0}", errorMsg)));

                        //失败以后生成一笔线下订单
                        await RenderNoSecOrder(enterInfo, order);
                    }
                    else
                    {
                        order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                            .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                            .Set(u => u.OrderStatus, PayOrderStatus.Payed)
                            .Set(u => u.OpenId, payRes.Data.AliUserId)
                            .Set(u => u.FWSIdentity, payRes.Data.AliUserId)
                            .Set(u => u.PayTime, payRes.Data.TradeTime)
                            .Set(u => u.PayType, PayType.AliNoSec)//此处需要修改
                            .Set(u => u.PayChannel, 2)
                            .Set(u => u.PaymentPlatformTradeNo, payRes.Data.TransactionId)
                            .Set(u => u.PayOrderID, payRes.Data.PayOrderId)
                            .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                            .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)
                            .Set(u => u.PayStatus, PayOrderStatus.Payed)
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣成功，渠道是银联免密支付,更新订单状态为已支付，PayOrderID为{0}", payRes.Data.PayOrderId)));
                        
                    }
                }
                else
                {//该车牌没有开通支付宝免密，则失败
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                        .Set(u => u.PayChannel, 2)
                        .Set(u => u.PayType, PayType.AliNoSec)
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                    errorMsg = "该车牌没有开通支付宝免密代扣";
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->向支付中心发起免密代扣失败，渠道是银联免密支付，原因：{0}", errorMsg)));

                    //失败以后生成一笔线下订单
                    await RenderNoSecOrder(enterInfo, order);
                }
            }
            return order;
        }
        
        #endregion

        #region 车辆出场
        public static bool IsVehicleNumber(string vehicleNumber)
        {
            bool result = false;

            if (vehicleNumber.Length == 7 || vehicleNumber.Length == 8)
            {
                string express = @"(^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳领使]{1,2}$)|([0-9]{6}使)";
                result = System.Text.RegularExpressions.Regex.IsMatch(vehicleNumber, express, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
            return result;
        }

        /// <summary>
        /// 车辆出场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outTime"></param>
        /// <returns></returns>
        public async Task<Open.ContractModel.ResponseModel> ExitInfoNotify(long mallID, string parkCode, string plateNo, DateTime outTime, string tradeID = "", string outAttr1 = "", string brand = "")
        {
            Open.ContractModel.ResponseModel result = new Open.ContractModel.ResponseModel();
            ParkFeeOrder order = null;

            try
            {
                var park = await parkRepo.GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode && x.Status == Status.Normal);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                if (!IsVehicleNumber(plateNo))
                {
                    //如果不是车牌，则直接返回车牌信息有误
                    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                    return result;
                }

                var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID && x.PlateNo == plateNo && x.CarStatus == 1 && x.TradeID == tradeID, null, x => x.ID, SortType.Descending);
                if (enterInfo == null)
                {
                    result.Code = Code.CodeEnum.CarIsNotIn.GetValue();
                    result.Message = Code.CodeEnum.CarIsNotIn.GetDesc();
                    return result;
                }

                if (!string.IsNullOrWhiteSpace(brand))
                {
                    await enterInfoRepo.UpdateManyAsync(x => x.MallID == mallID && x.ParkID == park.ID && x.PlateNo == plateNo && x.CarStatus == 1,//&& x.TradeID == tradeID
                    x => x.Set(m => m.CarStatus, 0).Set(m => m.OutTime, outTime).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.OutAttr1, outAttr1).Set(m => m.Brand, brand), writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    await enterInfoRepo.UpdateManyAsync(x => x.MallID == mallID && x.ParkID == park.ID && x.PlateNo == plateNo && x.CarStatus == 1,//&& x.TradeID == tradeID
                                        x => x.Set(m => m.CarStatus, 0).Set(m => m.OutTime, outTime).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.OutAttr1, outAttr1), writeConcern: WriteConcern.Acknowledged);
                }

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == mallID && x.ParkID == park.ID);
                if (parkAuthConfig != null && parkAuthConfig.IsSupportNoPwdPay)
                {
                    //目前只有支付宝支持出场接口
                    if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) && await calculateDiscountService.CanUseOrder(enterInfo, AuthChannel.AliPay, VerifyStatus.VerifySuccess))
                    {
                        //支付宝：车辆出场通知
                        AlipayParkService alipayParkService = new AlipayParkService(mallID: mallID, appid: "", privatekey: "", publickey: "");
                        var exitInfoNotify = await alipayParkService.ExitInfoNotify(park.ThirdPayParkID, plateNo, outTime
                            , enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.AliPay).ThirdID
                            , WXPayPonitService.getPlateNoColor(plateNo));
                        if (exitInfoNotify.Code != 1)
                        {
                            //result.Code = exitInfoNotify.Code;
                            //result.Message = exitInfoNotify.Message;
                            //return result;
                        }
                    }
                }

                var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.IsDel == false && x.Status == 1);
                // 猫酷出场通知
                if (parkAuthConfig.IsExitNotify)
                {
                    //因为不做更新，所以把条件做简单一点,为了兼容有可能各服务器的时间不同步的问题，所以OutTime再加上10分钟，保证能取上订单。而入场时间那里不减，因为正常入场以后过段时间才会抵扣，本质上服务器时间影响不大。
                    // 增加 线上和无感支付渠道限定
                    //order = await orderRepo.GetAsync(x => x.MallID == mallID && x.CreateTime > enterInfo.CreateTime && x.PlateNo == plateNo && x.UpdateTime <= outTime.AddMinutes(10) && (x.PayChannel == 0 || x.PayChannel == 2)
                    //, sortExp: s => s.CreateTime, sortType: MongoDB.Repository.SortType.Descending);

                    //改成取最近一条交易成功的订单，包括线下订单
                    order = await orderRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime > DateTime.Now.AddMinutes(-61) && x.CreateTime <= DateTime.Now.AddMinutes(10) && x.ParkOrderStatus == ParkOrderStatus.Success
                   , sortExp: s => s.CreateTime, sortType: SortType.Descending);

                    //交易成功订单发送模板
                    if (order != null && bindCarInfo != null)
                    {
                        await ExitNotityToMessageCenterWithOrder(order, park, plateNo, outTime, enterInfo, mallID, bindCarInfo);
                    }

                    //只接出入场时调这个通知
                    if (order == null && bindCarInfo != null)
                    {
                        await ExitNotityToMessageCenterWithoutOrder(park, plateNo, enterInfo, outTime, mallID, bindCarInfo);
                    }
                    //订阅入队
                    ExitNotityToBI(mallID, park.ParkName, plateNo, bindCarInfo != null ? bindCarInfo.UID : 0, outTime, outAttr1);
                }
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            result.Code = 1;
            result.Message = "成功";
            return result;
        }

        /// <summary>
        /// 有订单时推送订单到消息中心,带着订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="park"></param>
        /// <param name="plateNo"></param>
        /// <param name="outTime"></param>
        /// <param name="enterInfo"></param>
        /// <param name="mallID"></param>
        /// <param name="bindCarInfo"></param>
        public async Task ExitNotityToMessageCenterWithOrder(ParkFeeOrder order, Entity.Park park, string plateNo, DateTime outTime, EnterInfo enterInfo, long mallID, BindCarInfo bindCarInfo)
        {
            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("orderId", order.ID.ToString());
                parameters.Add("parkId", park.ID.ToString());
                parameters.Add("parkName", park.ParkName);
                parameters.Add("carNumber", plateNo);
                parameters.Add("outTime", outTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("parkingFee", (order.ParkingFee / 100.0).ToString("f2") + "元");
                parameters.Add("orderPrice", (order.OrderPrice / 100.0).ToString("f2") + "元");
                parameters.Add("freeAmount", (order.TotalDiscount / 100.0).ToString("f2") + "元");
                parameters.Add("inTime", enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("parkingMinutes", order.ParkingMinutes + "分钟");

                Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(new MessageCenter.Protocol.Std.TemplateMessage
                {
                    BusinessModuleId = "park",
                    BusinessNodeId = "Exit",
                    MallId = (int)mallID,
                    Parameters = parameters,
                    UserId = bindCarInfo.UID,
                    CustomExpireMinutes = 30
                });
            }
            catch (Exception ex)
            { }

            // msg2 消息中心
            try
            {
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    ParkID = park.ID,
                    ParkName = park.ParkName,
                    UID = bindCarInfo.UID,
                    PlateNo = plateNo,
                    Type = EventUnitType.CarOut,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        InTime = enterInfo.InTime.ToString("yyyy年MM月dd日 HH:mm:ss"),
                        OutTime = outTime.ToString("yyyy年MM月dd日 HH:mm:ss"),
                        CardNo = bindCarInfo.CardNo,
                        Mobile = bindCarInfo.Mobile,
                        Name = bindCarInfo.UserName,
                        ParkMinutes = order.ParkingMinutes,
                        OrderId = order.ID,
                        OrderTradeNo = order.OrderTradeNo,
                        OrderPrice = order.OrderPrice,
                        ParkingFee = order.ParkingFee,
                        TotalFreeAmount = order.ParkingFee - order.OrderPrice
                    })
                });
            }
            catch (Exception ex) { }
        }
        /// <summary>
        /// 推送出场到消息中心
        /// </summary>
        /// <param name="park"></param>
        /// <param name="plateNo"></param>
        /// <param name="enterInfo"></param>
        /// <param name="outTime"></param>
        /// <param name="mallID"></param>
        /// <param name="bindCarInfo"></param>
        public async Task ExitNotityToMessageCenterWithoutOrder(Entity.Park park, string plateNo, EnterInfo enterInfo, DateTime outTime, long mallID, BindCarInfo bindCarInfo)
        {
            //edit by wulefu 20200615
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            try
            {
                parameters.Add("orderId", "");
                parameters.Add("parkId", park.ID.ToString());
                parameters.Add("parkName", park.ParkName);
                parameters.Add("carNumber", plateNo);
                parameters.Add("outTime", outTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("parkingFee", "0元");
                parameters.Add("orderPrice", "0元");
                parameters.Add("freeAmount", "0元");
                parameters.Add("inTime", enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("parkingMinutes", "");
            }
            catch (Exception){}
            try
            {
                Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(new MessageCenter.Protocol.Std.TemplateMessage
                {
                    BusinessModuleId = "park",
                    BusinessNodeId = "Exit",
                    MallId = (int)mallID,
                    Parameters = parameters,
                    UserId = bindCarInfo.UID,
                    CustomExpireMinutes = 30
                });
            }
            catch (Exception ex) { }
            // msg2 消息中心
            try
            {
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    ParkID = park.ID,
                    ParkName = park.ParkName,
                    UID = bindCarInfo.UID,
                    PlateNo = plateNo,
                    Type = EventUnitType.CarOut,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        InTime = enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        OutTime = outTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        CardNo = bindCarInfo.CardNo,
                        Mobile = bindCarInfo.Mobile,
                        Name = bindCarInfo.UserName,
                        ParkMinutes = "",
                        OrderId = "",
                        OrderTradeNo = "",
                        OrderPrice = 0,
                        ParkingFee = 0,
                        TotalFreeAmount = 0

                    })
                });
                //Mc.MessageCenter2.Client.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.contract.SendMessageRequest
                //{
                //    Module = "park",
                //    Event = "Exit",
                //    MallId = mallID,
                //    UserAuth = new MessageCenter2.Client.contract.UserAuth()
                //    {
                //        UserId = bindCarInfo.UID,
                //        UserType = 1
                //    },
                //    Parameters = parameters
                //});
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 推送出场消息给BI
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkName"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        public void ExitNotityToBI(long mallID, string parkName, string plateNo, long uid, DateTime outTime, string outAttr1)
        {
            try
            {
                EnterOrExitNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new EnterOrExitNotifyPubMsgModel
                {
                    MallID = mallID,
                    ParkName = parkName,
                    PlateNo = plateNo,
                    Time = outTime,
                    UID = uid,
                    Action = 2,
                    CarType = CommonUtil.GetCarType(plateNo).GetValue(),
                    OutAttr1 = outAttr1
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_EnterOrExitNotify_RouteKey, ConfigUtil.RabbitMq_EnterOrExitNotify);
            }
            catch { }
        }
        #endregion

        #region 代扣状态更新
        /// <summary>
        /// 代扣状态更新
        /// </summary>
        /// <param name="biz_content"></param>
        /// <param name="signType"></param>
        /// <param name="sign"></param>
        /// <returns></returns>
        public async Task<AgreementNofifyResponse> AgreementNotifyByAlipay(string service, string charset, string sign_type, string sign, string biz_content, string operate, string _request_path)
        {
            AgreementNofifyResponse result = new AgreementNofifyResponse();

            try
            {
                var bizObj = Newtonsoft.Json.JsonConvert.DeserializeObject<AgreementNotifyModel>(biz_content);

                #region bizObj 合法性判断
                if (string.IsNullOrEmpty(bizObj.car_number))
                {
                    result.Code = 40004;
                    result.Message = "业务处理失败";
                    result.SubCode = "isv:param-error";
                    result.SubMessage = "biz_content.car_number";
                    result.DealStatus = "fail";
                    return result;
                }
                if (string.IsNullOrEmpty(bizObj.agreement_status))
                {
                    result.Code = 40004;
                    result.Message = "业务处理失败";
                    result.SubCode = "isv:param-error";
                    result.SubMessage = "biz_content.agreement_status";
                    result.DealStatus = "fail";
                    return result;
                }

                if (string.IsNullOrEmpty(bizObj.update_time))
                {
                    result.Code = 40004;
                    result.Message = "业务处理失败";
                    result.SubCode = "isv:param-error";
                    result.SubMessage = "biz_content.update_time";
                    result.DealStatus = "fail";
                    return result;
                }
                #endregion

                var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID > 0 && x.PlateNo == bizObj.car_number && x.CarStatus == 1);
                if (enterInfo != null)
                {
                    DateTime updateTime;
                    if (!DateTime.TryParse(bizObj.update_time, out updateTime))
                    {
                        result.Code = 40001;
                        result.Message = "业务处理失败";
                        result.SubCode = "isv:param-error";
                        result.SubMessage = "biz_content.update_time format error";
                        result.DealStatus = "fail";
                        return result;
                    }

                    AlipayParkService parkService = new AlipayParkService(enterInfo.MallID, "", "", "");
                    var paramters = new AopDictionary();
                    paramters.Add("service", service);
                    paramters.Add("charset", charset);
                    paramters.Add("sign_type", sign_type);
                    paramters.Add("biz_content", biz_content);
                    paramters.Add("operate", operate);
                    paramters.Add("_request_path", _request_path);

                    if (!parkService.RSACheckContent(parkService.GetSignContent(paramters), sign, charset, sign_type))
                    {
                        result.Code = 40001;
                        result.Message = "来源验证失败";
                        result.SubCode = "isv:invalid-signature";
                        result.SubMessage = "无效签名";
                        result.DealStatus = "fail";
                        return result;
                    }

                    if (!enterInfo.OutUpdateTime.HasValue || enterInfo.OutUpdateTime.Value < updateTime)
                    {
                        var authChannel = bizObj.agreement_status.Equals("0") ? AuthChannel.AliPay : AuthChannel.NoChannel;
                        await enterInfoRepo.FindOneAndUpdateAsync(x => x.PlateNo == bizObj.car_number && x.CarStatus == 1, u => u.Set(m => m.AuthChannel, authChannel).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.OutUpdateTime, updateTime));
                        await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.MallID == enterInfo.MallID && x.PlateNo == bizObj.car_number && x.IsDel == false, u => u.Set(m => m.AuthChannel, authChannel).Set(m => m.UpdateTime, DateTime.Now));
                    }
                }

                result.Code = 10000;
                result.DealStatus = "success";
            }
            catch (Exception ex)
            {
                result.Code = 40004;
                result.Message = "业务处理失败";
                result.SubCode = "isv:unknown-error";
                result.SubMessage = ex.Message;
                result.DealStatus = "fail";
            }

            return result;
        }

        #endregion

        #region 检查用户绑定车牌

        ///// <summary>
        ///// 检查用户是否绑定该车牌
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="plateNo"></param>
        ///// <param name="uid"></param>
        ///// <returns></returns>
        //public async Task<CheckUserBindCarResponse> CheckUserBindCar(CheckUserBindCarRequest request)
        //{
        //    CheckUserBindCarResponse result = new CheckUserBindCarResponse();
        //    if (request == null)
        //    {
        //        result.Code = CodeEnum.ParamsError.GetValue();
        //        result.Message = CodeEnum.ParamsError.GetDesc();
        //        return result;
        //    }
        //    var user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest
        //    {
        //        MallID = request.MallID,
        //        Mobile = request.Mobile
        //    });
        //    if (user.Code != 1 || user.Data == null)
        //    {
        //        result.Code = CodeEnum.Fail.GetValue();
        //        result.Message = user.Message;
        //        return result;
        //    }
        //    var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == user.Data.ID && x.PlateNo == request.PlateNo && x.IsDel == false);
        //    result.Data = new CheckUserBindCarModel { IsBind = bindCarInfo != null };
        //    return result;
        //}

        /// <summary>
        /// 获取用户绑定的车牌
        /// </summary>
        /// <returns></returns>
        public async Task<GetUserBindCarListResponse> GetUserBindCarList(GetUserBindCarListRequest request)
        {
            GetUserBindCarListResponse result = new GetUserBindCarListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            long uid = 0;
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                var user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile
                });
                if (user.Code != 1 || user.Data == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = user.Message;
                    return result;
                }
                uid = user.Data.ID;
            }
            else
            {
                var mallcard = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = request.MallID,
                    CardNO = request.CardNo
                });
                if (mallcard.Code != 1 || mallcard.Data == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = mallcard.Message;
                    return result;
                }
                uid = mallcard.Data.UID;
            }

            var bindCarList = await bindCarInfoRepo.GetListAsync(x => x.MallID == request.MallID && x.UID == uid && x.IsDel == false);
            if (bindCarList?.Count > 0)
            {
                result.Data = new List<string>();
                result.Data.AddRange(bindCarList.Select(x => x.PlateNo));
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 北京荟聚 登录取token，接口给3rd会员业务调用
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<HjToken> BjHjLoginForToken(long mallID)
        {
            HjToken res = new HjToken();
            try
            {
                string cacheKey = string.Format("{0}_{1}", mallID, "JsToken");
                var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                if (cacheObj != null)
                {
                    res.message = "登录成功";
                    res.resultCode = 0;
                    res.token = cacheObj.Token;
                    return res;
                }
                else
                {
                    await GetParkFeeToOpen(mallID, "京T11111", "");
                    cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                    if (cacheObj != null)
                    {
                        res.message = "登录成功";
                        res.resultCode = 0;
                        res.token = cacheObj.Token;
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            res.message = "登录失败";
            res.resultCode = 1;
            res.token = "";
            return res;
        }

        /// <summary>
        /// 登录取token，接口给3rd会员业务调用
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<HjToken> LoginForTokenByThird(long mallID, string mobile)
        {
            HjToken res = new HjToken();
            try
            {
                string cacheKey = $"{mallID}_ParkToken{(string.IsNullOrWhiteSpace(mobile) ? "" : "_" + mobile)}";
                var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                if (cacheObj != null)
                {
                    res.message = "登录成功";
                    res.resultCode = 0;
                    res.token = cacheObj.Token;
                    return res;
                }
                else
                {
                    await GetParkFeeToOpen(mallID, "京T11111", "", mobile);
                    cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                    if (cacheObj != null)
                    {
                        res.message = "登录成功";
                        res.resultCode = 0;
                        res.token = cacheObj.Token;
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            res.message = "登录失败";
            res.resultCode = 1;
            res.token = "";
            return res;
        }

        #region DTO转换
        /// <summary>
        /// DTO转换
        /// </summary>
        /// <param name="right"></param>
        /// <returns></returns>
        private MemberRightOpenModel GetMemberRightData(Entity.ParkMemberRight right)
        {
            return new MemberRightOpenModel()
            {
                MemberGrade = right.Right.MemberLevel,
                RightID = right.ID,
                RightType = right.Right.RightType.GetValue(),
                RightTime = right.Right.MemberTime,
                RightAmount = right.Right.MemberAmount,
            };
        }
        #endregion

        #region 根据订单号查询订单详情

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeNo"></param>
        /// <returns></returns>
        public async Task<OrderQueryResponse> OrderQuery(long mallID, string orderTradeNo)
        {
            OrderQueryResponse result = new OrderQueryResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.OrderTradeNo == orderTradeNo);
            if (order == null)
            {
                result.Code = 1124;
                result.Message = "订单不存在";
                return result;
            }

            List<Open.ContractModel.DeductionDetailItem> list = new List<Open.ContractModel.DeductionDetailItem>();

            List<int> orderRecordsList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            foreach (var item in orderRecordsList)
            {
                string Name = "";
                int Minutes = 0;
                int Amount = 0;
                if (item <= 10)
                {
                    Name = GetModelValue(string.Concat("StandardFeeName", item), order);
                    int.TryParse(GetModelValue(string.Concat("StandardFeeTimeOffset", item), order), out Minutes);
                    int.TryParse(GetModelValue(string.Concat("StandardFeeAmountOffest", item), order), out Amount);
                }
                else
                {
                    Name = GetModelValue(string.Concat("CustomFeeName", item), order);
                    int.TryParse(GetModelValue(string.Concat("CustomFeeTimeOffset", item), order), out Minutes);
                    int.TryParse(GetModelValue(string.Concat("CustomFeeAmountOffest", item), order), out Amount);
                }
                if (!string.IsNullOrWhiteSpace(Name) && (Minutes > 0 || Amount > 0))
                {
                    list.Add(new Open.ContractModel.DeductionDetailItem()
                    {
                        Name = Name,
                        Minutes = Minutes,
                        Amount = Amount
                    });
                }
            }
            string PayType = "默认";
            try
            {
                switch (order.PayType)
                {
                    case Mc.Park.Enum.PayType.AliPay:
                    case Mc.Park.Enum.PayType.AliPayWap:
                    case Mc.Park.Enum.PayType.AliAppPay:
                    case Mc.Park.Enum.PayType.AliWapPay:
                    case Mc.Park.Enum.PayType.AliNoSec:
                    case Mc.Park.Enum.PayType.AliJsPay:
                        PayType = "支付宝";
                        break;
                    case Mc.Park.Enum.PayType.MpPay:
                    case Mc.Park.Enum.PayType.WeixinPay:
                    case Mc.Park.Enum.PayType.WxNoSec:
                    case Mc.Park.Enum.PayType.WxMin:
                        PayType = "微信";
                        break;
                    case Mc.Park.Enum.PayType.EBank:
                    case Mc.Park.Enum.PayType.UnionPay:
                    case Mc.Park.Enum.PayType.UnionPayControl:
                    case Mc.Park.Enum.PayType.UnionPayAllWay:
                        PayType = "银联全渠道";
                        break;
                    case Mc.Park.Enum.PayType.Cash:
                        PayType = "现金";
                        break;
                    case Mc.Park.Enum.PayType.PaPay:
                        PayType = "平安付";
                        break;
                    case Mc.Park.Enum.PayType.WftWx:
                        PayType = "威富通";
                        break;
                    case Mc.Park.Enum.PayType.UmsWxPay:
                    case Mc.Park.Enum.PayType.UmsMinPay:
                        PayType = "银联商务";
                        break;
                    case Mc.Park.Enum.PayType.TenPay:
                        PayType = "财付通";
                        break;
                    case Mc.Park.Enum.PayType.BaiDuWapPay:
                        PayType = "百度Wap支付";
                        break;
                    case Mc.Park.Enum.PayType.Mobile:
                    case Mc.Park.Enum.PayType.CinemaCard:
                        PayType = "其他";
                        break;
                    case Mc.Park.Enum.PayType.NoSelect:
                    case Mc.Park.Enum.PayType.MemberPoint:
                        PayType = "无";
                        break;
                    case Mc.Park.Enum.PayType.CmbNoSecPay:
                    case Mc.Park.Enum.PayType.CmbPay:
                    case Mc.Park.Enum.PayType.CmbQRPay:
                        PayType = "招行一网通支付";
                        break;
                    case Mc.Park.Enum.PayType.JdPay:
                        PayType = "京东白条";
                        break;
                    case Mc.Park.Enum.PayType.JdNoSecPay:
                        PayType = "白条无感支付";
                        break;
                    case Mc.Park.Enum.PayType.YunShanFuMinPay:
                        PayType = "云闪付";
                        break;
                }
                #region 支付中心枚举提供枚举
                try
                {
                    if (PayType == "默认")
                    {
                        switch ((Mc.PayCenter.Enum.Std.PayChannel)((int)order.PayType))
                        {
                            case PayCenter.Enum.Std.PayChannel.QmfMinPay:
                                PayType = "银联商务";
                                break;
                        }
                    }
                }
                catch (Exception ex) { }
                #endregion
            }
            catch (Exception ex) { }
            
            #region 缴费方式

            string PayChannel = "无";
            switch (order.PayChannel)
            {
                case 0:
                    PayChannel = "线上缴费";
                    break;
                case 1:
                    PayChannel = "线下缴费";
                    break;
                case 2:
                    PayChannel = "无感停车";
                    break;
                case 3:
                    PayChannel = "无";
                    break;
            }
            #endregion

            result.Data = new OrderQueryOpenModel()
            {
                PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode,
                ParkName = order.ParkName,
                EntryTime = order.EntryTime,
                ParkingMinutes = order.ParkingMinutes,
                ParkingTotalFee = order.ParkingTotalFee,
                FreeMinutes = order.FreeMinutes,
                FreeAmount = order.FreeAmount,
                OrderStatus = order.ParkOrderStatus.GetDesc(),
                PayType = PayType,
                PayTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                PayChannel = PayChannel,
                OrderPrice = (int)order.OrderPrice,
                CreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                DeductionDetails = list,
                OpenID = order.OpenId
            };

            return result;
        }

        private string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region 出入场相关

        /// <summary>
        /// 更新授权信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="gsn"></param>
        /// <param name="authChannel"></param>
        /// <param name="thirdNo"></param>
        /// <returns></returns>
        public async Task UpdateEnterAuthInfo(long mallID, string plateNo, string gsn, AuthChannel authChannel, string thirdNo)
        {
            var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.GlobalSerialNumber == gsn
            , null, x => x.ID, SortType.Descending
            , readPreference: ReadPreference.Primary);
            var authDetail = enterInfo.AuthDetail;
            if (authDetail == null)
            {
                authDetail = new List<AuthDetail>();
            }
            bool isExit = false;
            authDetail.ForEach(item =>
            {
                if (item.AuthChannel == authChannel)
                {
                    item.ThirdID = thirdNo;
                    isExit = true;
                };
            });
            if (!isExit)
            {
                authDetail.Add(new AuthDetail()
                {
                    AuthChannel = authChannel,
                    ThirdID = thirdNo
                });
            }
            if (authChannel == AuthChannel.WXPayPointPark)
            {
                await enterInfoRepo.FindOneAndUpdateAsync(x => x.ID == enterInfo.ID, x => x.Set(m => m.ThirdID, thirdNo).Set(m => m.AuthDetail, authDetail));
            }
            else
            {
                await enterInfoRepo.FindOneAndUpdateAsync(x => x.ID == enterInfo.ID, x => x.Set(m => m.AuthDetail, authDetail));
            }
        }

        /// <summary>
        /// 修改入场流水号核销状态
        /// </summary>
        /// <param name="enterInfoID"></param>
        /// <param name="verifyStatus"></param>
        /// <returns></returns>
        public async Task UpdateGSNStatus(string enterInfoID, VerifyStatus verifyStatus = VerifyStatus.VerifySuccess)
        {
            await enterInfoRepo.FindOneAndUpdateAsync(x => x.ID == enterInfoID, x => x.Set(m => m.verifyStatus, verifyStatus).Set(m => m.VSUpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 修改入场流水号核销状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="gsn"></param>
        /// <param name="verifyStatus"></param>
        /// <returns></returns>
        public async Task UpdateGSNStatus(long mallID, long parkID, string plateNo, string gsn, VerifyStatus verifyStatus = VerifyStatus.VerifySuccess)
        {
            await enterInfoRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.GlobalSerialNumber == gsn, 
                x => x.Set(m => m.verifyStatus, verifyStatus).Set(m => m.VSUpdateTime, DateTime.Now));
        }

        #endregion

        #region 获取服务商OpenID

        public const string MCAppid = "wx322404ef0719893d";
        public const string MCAppSecret = "c8959597a10372af98d0cdbf78a6018d";

        public async Task<Tuple<int, string>> GetMCOpenId(string code)
        {
            var url = $"https://api.weixin.qq.com/sns/oauth2/access_token?appid={MCAppid}&secret={MCAppSecret}&code={code}&grant_type=authorization_code";
            int resCode = 1;
            string msg = string.Empty;
            try
            {
                HttpClient _client = new HttpClient();
                _client.Timeout = TimeSpan.FromSeconds(3);
                var response = await _client.GetStringAsync(url);
                var obj = Newtonsoft.Json.Linq.JObject.Parse(response);
                if (response.Contains("errmsg"))
                {
                    resCode = -1;
                    msg = obj["errmsg"]?.ToString();
                }
                else
                {
                    msg = obj["openid"]?.ToString();
                }
            }
            catch (Exception ex)
            {
                resCode = -1;
                msg = ex.Message;
            }

            return new Tuple<int, string>(resCode, msg);
        }

        #endregion
    }
}
