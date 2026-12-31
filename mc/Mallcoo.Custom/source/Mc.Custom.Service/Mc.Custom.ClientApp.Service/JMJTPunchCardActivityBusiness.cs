using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.JMJT;
using Mc.Custom.Entity.JMJT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.Custom.ClientApp.Service
{
    public class JMJTPunchCardActivityBusiness : BaseBusiness
    {
        private MLong_CustomRepostory<ClockInActivity> ClockInActivityRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInActivity>>();
        private MLong_CustomRepostory<ClockInPalce> ClockInPalceRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInPalce>>();
        private MLong_CustomRepostory<ClockInAnnal> ClockInAnnalRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ClockInAnnal>>();


        public async Task<JMJTMemberCheckResponse> MemberCheck(JMJTMemberCheckRequest request)
        {
            JMJTMemberCheckResponse result = new JMJTMemberCheckResponse();
               var listClockInPalce =await ClockInPalceRepostory.GetListAsync(x => x.ClockIn == request.Location);
            if(listClockInPalce!=null&& listClockInPalce.Count > 0)
            {
              var Tusers= await  ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest()
                {
                    GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() {
                                         new ClientUser.Service.ContractModel.GetUserBatchModel(){
                                             MallID=request.MallID,
                                             ParaType=6,
                                            ParaValue=request.OpenID,
                                            RefID=request.OpenID
                                         }
                                   }
                });
                if (Tusers.Code == 1 && Tusers.Data != null&& Tusers.Data.UserBatchDic.ContainsKey(request.OpenID)&& Tusers.Data.UserBatchDic[request.OpenID]!=null)
                {
                    var user = Tusers.Data.UserBatchDic[request.OpenID];

                    foreach(var item in listClockInPalce)
                    {
                        var activity = await ClockInActivityRepostory.GetAsync(x => x.ID == item.ClockInActivityId&&x.MallID==request.MallID&&x.Begin<=DateTime.Now&&x.End>=DateTime.Now);
                        if (activity != null)
                        {
                            var activityClockInPalce = await ClockInPalceRepostory.GetListAsync(x => x.ClockInActivityId == activity.ID && x.IsDel == false);
                            var userClockInAnnal = await ClockInAnnalRepostory.GetAsync(x => x.userId == user.UserID && x.ClockInActivityId == activity.ID);
                            if (userClockInAnnal != null)
                            {
                                if (userClockInAnnal.ClockIns == null)
                                {
                                    userClockInAnnal.ClockIns = new List<ClockIn>();
                                }
                                if (!userClockInAnnal.ClockIns.Any(x => x.ClockInPalceName == item.ClockIn))
                                {
                                    userClockInAnnal.ClockIns.Add(new ClockIn() { ClockInPalceName = item.ClockIn, ClockInTime = DateTime.Now });
                                    userClockInAnnal.Percentage = (userClockInAnnal.ClockIns.Count + 0.0) / activityClockInPalce.Count;
                                    await ClockInAnnalRepostory.UpdateOneAsync(x => x.ID == userClockInAnnal.ID, userClockInAnnal);
                                }
                            }
                            else
                            {
                                await ClockInAnnalRepostory.InsertAsync(new ClockInAnnal()
                                {
                                    ClockInActivityId = activity.ID,
                                    ClockIns = new List<ClockIn>() { new ClockIn() { ClockInPalceName = item.ClockIn, ClockInTime = DateTime.Now } },
                                    MallID = activity.MallID,
                                    CreateTime = DateTime.Now,
                                    Creator = "用户扫码生成",
                                    CreatorID = 0,
                                    IsDel = false,
                                    Percentage = 1.0 / activityClockInPalce.Count,
                                    UpdateTime = DateTime.Now,
                                    Updator = "",
                                    UpdatorID = 0,
                                    userCardNo = user.CardNo,
                                    userId = user.UserID,
                                    userName = user.NickName,
                                    userPhone = user.Mobile,
                                    RewardStatus = 1,
                                    RewardType = 0,
                                    
                                });
                            }
                        }
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = "未找到用户信息或用户未登录";
                }
            }
            else
            {
                result.Code = 0;
                result.Message = "未找到投放点信息";
            }
            return result;
        }

        public async Task<ResponseModel<ActivityResponse>> GetById(JMJTActivityRequest request)
        {
            var clockIN = await ClockInActivityRepostory.GetAsync(x => x.ID == request.ActivityId && x.MallID == request.Mallid);

            if (clockIN == null || clockIN.status != Enum.JMJT.ActivityStatus.进行中)
            {
                return new ResponseModel<ActivityResponse>()
                {
                    Code = 0,
                    Message = "该活动不存在或不在进行中"
                };
            }

            var listClockInPalce = await ClockInPalceRepostory.GetListAsync(x => x.ClockInActivityId == request.ActivityId&&x.IsDel==false);

            var userClockInAnnal = await ClockInAnnalRepostory.GetAsync(x => x.userId == request.UID&&x.ClockInActivityId==request.ActivityId);

            var clockInPalces = listClockInPalce.Select(x =>
              {
                  var item = new ClockInPalceReponse() { Address = x.Address, ClockIn = x.ClockIn, iconImg = x.iconImg };
                  if (userClockInAnnal != null && userClockInAnnal.ClockIns != null)
                  {
                      item.Checked = userClockInAnnal.ClockIns.Any(k => k.ClockInPalceName == x.ClockIn);
                  }
                  return item;
              }).ToList();
            var result= new ResponseModel<ActivityResponse>()
            {
                Data = new ActivityResponse()
                {
                    ActivityDescription = clockIN.ActivityDescription,
                    ActivityName = clockIN.ActivityName,
                    ActivityNo = clockIN.ActivityNo,
                    BackgroundPicture = clockIN.BackgroundPicture,
                    Begin = clockIN.Begin,
                    End = clockIN.End,
                    Islottery = clockIN.Islottery,
                    IsPointsReward = clockIN.IsPointsReward,
                    IsRewardCoupon = clockIN.IsRewardCoupon,
                    Points = clockIN.Points,
                    PunchPointCount = clockIN.PunchPointCount,
                    CouponRuleList = clockIN.CouponRuleList?.Select(x => new PutInCouponReponse() { MallOrShopName = x.MallOrShopName, Name = x.Name, RemainCount = x.RemainCount, RewardCount = x.RewardCount }).ToList(),
                    RewardGameList = clockIN.RewardGameList?.Select(x => new RewardGameReponse() { RewardCount = x.RewardCount, Name = x.Name, Id=x.ID }).ToList(),
                    clockInPalces = clockInPalces,
                    Percentage = Math.Round((clockInPalces.Count(x => x.Checked) / (float)clockInPalces.Count) * 100, 2)+"%",
                    RewardStatus = userClockInAnnal == null ?1:userClockInAnnal.RewardStatus,
                    RewardType= userClockInAnnal?.RewardType
                }
            };
            return result;
        }

        public async Task<ResponseModel> ActivitySuccess(JMJTActivityRequest request)
        {
            ResponseModel result = new ResponseModel();
            var clockIN = await ClockInActivityRepostory.GetAsync(x => x.ID == request.ActivityId && x.MallID == request.Mallid);
            if (clockIN == null && clockIN.status != Enum.JMJT.ActivityStatus.进行中)
            {
                result.Message = "该活动不存在或不在进行中！";
                result.Code = 0;
                return result;
            }
            var listClockInPalce = await ClockInPalceRepostory.GetListAsync(x => x.ClockInActivityId == request.ActivityId && x.IsDel == false);
            if(listClockInPalce==null|| listClockInPalce.Count == 0)
            {
                result.Message = "当前活动未配置打卡点信息！";
                result.Code = 0;
                return result;
            }
            var userClockInAnnal = await ClockInAnnalRepostory.GetAsync(x => x.userId == request.UID && x.ClockInActivityId == request.ActivityId);
            if (userClockInAnnal == null)
            {
                result.Message = "未找到您的签到信息哦！";
                result.Code = 0;
                return result;
            }
            if (userClockInAnnal.RewardStatus == 2)
            {
                result.Message = $"您的选择的奖励【{userClockInAnnal.RewardName}】已于{userClockInAnnal.RewardTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}下发";
                result.Code = 0;
                return result;
            }

            bool IsSuccess = true;
            string ClockInPalceName = string.Empty;
            listClockInPalce.ForEach(item =>
            {
                if(!userClockInAnnal.ClockIns.Any(x=>x.ClockInPalceName== item.ClockIn))
                {
                    ClockInPalceName = item.ClockIn;
                       IsSuccess = false;
                }
            });
            if (!IsSuccess)
            {
                result.Message = $"打卡点{ClockInPalceName}还未签到！";
                result.Code = 0;
                return result;
            }
            int RewardStatus = 1, RewardType=0;
            string errmsg = string.Empty;
            if (clockIN.IsPointsReward)
            {
                var MBonusResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    Bonus = clockIN.Points,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    BonusTime = DateTime.Now,
                    MallID = request.Mallid,
                    UserID = request.UID,
                    PayType = ClientUser.Enum.PayType.Other,
                    RefID = userClockInAnnal.ID.ToString(),
                    Reason = "打卡签到完成获取积分",
                    CreatorID = request.UID
                });
                if (MBonusResponse.Code == 1)
                {
                    RewardStatus = 2;
                    RewardType = 1;
                    userClockInAnnal.RewardName = clockIN.Points+"积分";
                }
                else
                {
                    errmsg = MBonusResponse.Message;
                }
            }
            else if (clockIN.IsRewardCoupon)
            {
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = request.Mallid, UID = request.UID });
                foreach (var item in clockIN.CouponRuleList)
                {
                    var ruleIndex = clockIN.CouponRuleList.IndexOf(item);
                    var MSendCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                    {
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.CheckIn,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                        IsAllSuccess = true,
                        MallID = request.Mallid,
                        ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                        UserList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>()
                             {
                                  new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo(){
                                    CardNo = user.Data.ThirdCardNo,
                                    Mobile = user.Data.Mobile,
                                    PICMID = item.PutID,
                                    UserID = user.Data.ID,
                                    UserName = user.Data.UserName,
                                    TraceID = user.Data.ID.ToString() + "-n" + "-" + ruleIndex ,
                                    BussinessID =clockIN.ActivityNo
                                  }
                            }
                    });
                    if (MSendCoupon.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        //扣除库存
                        await ClockInActivityRepostory.FindOneAndUpdateAsync(k => k.ID == request.ActivityId, Builders<ClockInActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -item.RewardCount));
                        RewardStatus = 2;
                    }
                    else
                    {
                        errmsg = MSendCoupon.Message;
                        RewardStatus = 1;
                        break;
                    }
                }
                userClockInAnnal.RewardName = string.Join( "、", clockIN.CouponRuleList.Select(x => x.Name+"x"+x.RewardCount).ToList());
                RewardType = 2;
            }
            else if (clockIN.Islottery)
            {
                foreach (var game in clockIN.RewardGameList)
                {
                    var rewardedGame = new Entity.RewardedGame
                    {
                        ID = game.ID,
                        Name = game.Name,
                        Count = game.RewardCount,
                        EnableTime = game.EStartTime,
                        ExpiredTime = game.EEndTime
                    };
                    var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                    {
                        BiID = game.ID,
                        ChanceType = Lottery.Enum.ChanceType.Largess,
                        Count = game.RewardCount,
                        MallID = request.Mallid,
                        UserID = request.UID
                    });
                    if (lotteryRes.Code == Lottery.Enum.Code.Success)
                    {
                        RewardType = 3;
                        RewardStatus = 2;
                    }
                    else
                    {
                        errmsg = lotteryRes.Message;
                        RewardStatus = 1;
                        break;
                    }
                    userClockInAnnal.RewardName = string.Join("、", clockIN.RewardGameList.Select(x => x.Name+"X"+x.RewardCount).ToList());
                }
            }
            if (RewardStatus == 2)
            {
                userClockInAnnal.RewardStatus = RewardStatus;
                userClockInAnnal.RewardTime = DateTime.Now;
                userClockInAnnal.RewardType = RewardType;
                await ClockInAnnalRepostory.UpdateOneAsync(x=>x.ID==userClockInAnnal.ID, userClockInAnnal);
                return new ResponseModel()
                {
                    Code = 1
                };
            }
            else
            {
                result.Message = errmsg;
                result.Code = 0;
                return result;
            }
        }

        public async Task<ResponseModel<CheckUserResponse>> UserISSubscribe(BaseMallIdUIDRequest request)
        {
            var result =await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxUserInfoAsync(new ClientUser.Service.ContractModel.GetWxUserInfoRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (result.Code == 1 && result.Data != null)
            {
                return new ResponseModel<CheckUserResponse>()
                {
                     Data=new CheckUserResponse()
                     {
                         CancleSubscribe_time = result.Data.CancleSubscribe_time,
                         ISSubscribe = result.Data.ISSubscribe,
                         MallID = result.Data.MallID,
                         NickName = result.Data.NickName,
                         Openid = result.Data.Openid,
                         Sex = result.Data.Sex,
                         Subscribe_time = result.Data.Subscribe_time
                     }
                };
            }
            else
            {
                return new ResponseModel<CheckUserResponse>()
                {
                    Code = 0,
                    Message = result.Message
                };
            }
        }
    }
}
