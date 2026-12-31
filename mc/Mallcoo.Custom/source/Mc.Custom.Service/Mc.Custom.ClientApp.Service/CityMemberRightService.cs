using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository.CityMemberRight;
using Mc.Custom.ClientApp.Service.ContractModel.CityMemberRight;
using Mc.Custom.Entity.CityMembership;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 七宝城市会员
    /// </summary>
    public class CityMemberRightService
    {
        private static CityMemberRightRepo cityMemberRightRepo => RepositoryContainer.Resolve<CityMemberRightRepo>();
        private static CityMedalRepo cityMedalRepo => RepositoryContainer.Resolve<CityMedalRepo>();
        private static AcquireLogRepo acquireLogRepo => RepositoryContainer.Resolve<AcquireLogRepo>();

        public async Task<CityMedalResponse> GetCityMedalList(CityMemberRightRequest request)
        {
            var result = new CityMedalResponse();
            var rightData = await cityMedalRepo.GetListAsync(request.MallID);
            if (rightData != null)
            {
                var rList = ObjectMapperManager.DefaultInstance.GetMapper<List<Mc.Custom.Entity.CityMembership.CityMedal>, List<CityMedalInfo>>().Map(rightData);
                result.Data = rList;
                result.Code = 1;
            }
            return result;
        }


        public async Task<CityMemberRightResponse> GetMemberRightList(CityMemberRightRequest request)
        {
            var result = new CityMemberRightResponse();
            var rightData = await cityMemberRightRepo.GetListAsync(request.MallID, request.CityMedalID);
            if (rightData != null)
            {
                var rList = ObjectMapperManager.DefaultInstance.GetMapper<List<Mc.Custom.Entity.CityMembership.CityMembershipRights>, List<CityMemberRightInfo>>().Map(rightData);
                result.Data = rList;
                result.Code = 1;
            }
            return result;
        }
        /// <summary>
        /// 领取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CityMemberRightResponse> AcquireMemberRight(CityMemberRightRequest request)
        {
            var result = new CityMemberRightResponse();
            var rightData = await cityMemberRightRepo.GetListByIsScanQRCode(request.MallID, request.CityMedalID, request.isScanQRCode);
            if (rightData != null)
            {
                var rList = ObjectMapperManager.DefaultInstance.GetMapper<List<Mc.Custom.Entity.CityMembership.CityMembershipRights>, List<CityMemberRightInfo>>().Map(rightData);

                foreach (CityMemberRightInfo rightInfo in rList)
                {
                    var aLog = await acquireLogRepo.GetAcquireLogAsync(request.MallID, request.UID, rightInfo.MembershipRightNo);
                    if (aLog == null)
                    {
                        var acquireLog = new CityMemberRightAcquireLog();
                        var rewardLogList = new List<RewardLog>();

                        //循环 领取权益
                        if (rightInfo.IsRewardBonus)
                        {//积分
                            rewardLogList.Add(await RewardBonus(rightInfo, request));
                            acquireLog.Type = Enum.RewardType.Bonus;

                        }
                        if (rightInfo.IsRewardCoupon)
                        {//券
                            rewardLogList.AddRange(await RewardCoupon(rightInfo, request));
                            acquireLog.Type = Enum.RewardType.Coupon;

                        }
                        if (rightInfo.IsRewardGame)
                        {//游戏机会
                            rewardLogList.AddRange(await RewardGames(rightInfo, request));
                            acquireLog.Type = Enum.RewardType.Game;

                        }
                        if (rewardLogList.All(e => e.IsSuccess))
                        {
                            acquireLog.RewardStatus = Enum.RewardStatus.Success;
                        }
                        else if (rewardLogList.All(e => !e.IsSuccess))
                        {
                            acquireLog.RewardStatus = Enum.RewardStatus.Fail;
                        }
                        else
                        {
                            acquireLog.RewardStatus = Enum.RewardStatus.PartialSuccess;
                        }

                        acquireLog.RewardLogList = rewardLogList;
                        acquireLog.AcquireUID = request.UID;
                        acquireLog.MallID = request.MallID;
                        acquireLog.MembershipRightNo = rightInfo.MembershipRightNo;
                        acquireLog.CreateTime = DateTime.Now;

                        await acquireLogRepo.InsertAsync(acquireLog);
                    }
                    else
                    {
                        var rewardLog = new RewardLog
                        {
                            Count = rightInfo.RewardBonus,
                            ErrorMsg = "当前权益重复领取",
                            IsSuccess = false
                        };
                        //循环 领取权益
                        if (rightInfo.IsRewardBonus)
                        {//积分
                            rewardLog.RewardType = Enum.RewardType.Bonus;
                            rewardLog.Count = rightInfo.RewardBonus;
                            rewardLog.Name = rightInfo.Title;
                        }
                        if (rightInfo.IsRewardCoupon)
                        {//券
                            rewardLog.RewardType = Enum.RewardType.Coupon;
                            rewardLog.Count = rightInfo.CouponRuleList.Count;
                            rewardLog.Name = rightInfo.Title;
                        }
                        if (rightInfo.IsRewardGame)
                        {//游戏机会
                            rewardLog.RewardType = Enum.RewardType.Game;
                            rewardLog.Count = rightInfo.RewardGameList.Count;
                            rewardLog.Name = rightInfo.Title;
                        }

                        var rewardLogList = aLog.RewardLogList;
                        rewardLogList.Add(rewardLog);
                        aLog.RewardLogList = rewardLogList;
                        await acquireLogRepo.FindOneAndUpdateAsync(e => e.ID == aLog.ID, aLog);

                    }


                }

                result.Code = 1;
                result.Message = "领取成功";
                return result;

            }
            result.Message = "未查询到相关权益";
            return result;
        }

        #region 送积分
        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<RewardLog> RewardBonus(CityMemberRightInfo rightInfo, CityMemberRightRequest request)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = rightInfo.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "城市会员权益送积分",
                BonusTime = DateTime.Now,
                CreatorID = request.UID,
                MallID = request.MallID,
                UserID = request.UID,
                RefID = $"{rightInfo.MembershipRightNo}"
            });
            var rewardLog = new RewardLog
            {
                Count = rightInfo.RewardBonus,
                Name = "城市会员权益送积分",
                RewardType = Enum.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                //rightInfo.IsRewardBonus = true;
                //rightInfo.RewardBonus = rightInfo.RewardBonus;
            }
            return rewardLog;
        }

        #endregion

        #region 送券
        public static async Task<List<RewardLog>> RewardCoupon(CityMemberRightInfo rightInfo, CityMemberRightRequest request)
        {
            var rewardLogList = new List<RewardLog>();
            //var rewardedCouponList = new List<Entity.RewardedCoupon>();
            foreach (var couponRule in rightInfo.CouponRuleList)
            {
                var ruleIndex = rightInfo.CouponRuleList.IndexOf(couponRule);
                var rewardedCoupon = new Entity.RewardedCoupon
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    PutID = couponRule.PutID,
                    RuleID = couponRule.RuleID,
                };

                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < couponRule.RewardCount; i++)
                {
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        //CardNo = rightInfo.InviteCardNo,
                        //Mobile = rightInfo.InviteMobile,
                        PICMID = couponRule.PutID,
                        UserID = request.UID,
                        //UserName = rightInfo.InviteName,
                        TraceID = rightInfo.MembershipRightNo + "-n-" + couponRule.PutID + "-n-" + i,
                        BussinessID = rightInfo.MembershipRightNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = request.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MovementOfCloudMedal,//七宝运动云勋章
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                var rewardLog = new RewardLog
                {
                    Count = couponRule.RewardCount,
                    Name = couponRule.Name,
                    RewardType = Enum.RewardType.Coupon,
                    IsSuccess = false,
                    ErrorMsg = sendRes.Message
                };
                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardLog.IsSuccess = true;
                    rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Coupon
                    {
                        ID = e.CVIID,
                        VCode = e.VCode,
                        EnableTime = e.EnableTime,
                        ExpiredTime = e.OverdueTime
                    }).ToList();

                    // 减库存
                    await cityMemberRightRepo.FindOneAndUpdateAsync(e => e.ID == rightInfo.ID, Builders<CityMembershipRights>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                rewardLogList.Add(rewardLog);
            }
            //record.RewardCouponList = rewardedCouponList;
            return rewardLogList;
        }

        #endregion

        #region 送游戏机会
        public static async Task<List<RewardLog>> RewardGames(CityMemberRightInfo rightInfo, CityMemberRightRequest request)
        {
            var rewardLogList = new List<RewardLog>();

            //var rewardedGameList = new List<Entity.RewardedGame>();
            foreach (var game in rightInfo.RewardGameList)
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
                    MallID = request.MallID,
                    UserID = request.UID
                });
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    IsSuccess = false,
                    ErrorMsg = lotteryRes.Message
                };
                if (lotteryRes.Code == Lottery.Enum.Code.Success)
                {
                    rewardLog.IsSuccess = true;
                }
                rewardLogList.Add(rewardLog);
                //rewardedGameList.Add(rewardedGame);
            }
            //record.IsRewardGame = true;
            //record.RewardGameList = rewardedGameList;
            return rewardLogList;
        }
        #endregion


        #region 获取线下会员城市勋章信息
        public async Task<ResponseModel<List<CustomizeTagVo>>> GetMemberByMobile(CityMemberRightRequest request)
        {

            //手机号获取会员卡号
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, Mobile = request.Mobile };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != 1)
            {
                return new ResponseModel<List<CustomizeTagVo>>
                {
                    Code = mallCardRes.Code,
                    Message = mallCardRes.Message
                };
            }

            var memberTagRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberTags",
                Args = new List<string> { mallCardRes.Data.RefID }
            })).ConfigureAwait(false);

            if (memberTagRes.Code != 1)
            {
                return new ResponseModel<List<CustomizeTagVo>>
                {
                    Code = memberTagRes.Code,
                    Message = memberTagRes.Message
                };
            }
            if (memberTagRes != null && memberTagRes.Data != null)
            {
                var memberInfoModel = Newtonsoft.Json.JsonConvert.DeserializeObject<CityMemberInfoModel>(memberTagRes.Data);
                if (memberInfoModel.status != 200)
                {
                    return new ResponseModel<List<CustomizeTagVo>>
                    {
                        Code = memberInfoModel.status,
                        Message = memberInfoModel.message
                    };
                }
                return new ResponseModel<List<CustomizeTagVo>>
                {
                    Code = 1,
                    Data = memberInfoModel.data
                };
            }

            return new ResponseModel<List<CustomizeTagVo>>
            {
                Code = 0,
                Message = "未查询到相关信息"
            };
            
        }
        #endregion

        #region 获取指定勋章配置
        public async Task<ResponseModel<CityMedalInfo>> GetCityMedalConfig(CityMemberRightRequest request)
        {

            var info = await cityMedalRepo.GetCityMedalByID(request.CityMedalID);

            if (info == null)
            {
                return new ResponseModel<CityMedalInfo>
                {
                    Code = 0,
                    Message = "未查询到相关信息"
                };
            }

            var data = Mc.Util.ModelConverter.ConvertObject<CityMedal, CityMedalInfo>(info);

            return new ResponseModel<CityMedalInfo>
            {
                Code = 1,
                Data = data
            };
        }
        #endregion

        #region 点亮线下勋章
        public async Task<ResponseModel> AddCityMemberTag(CityMemberRightRequest request)
        {

            //手机号获取会员卡号
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, Mobile = request.Mobile };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = mallCardRes.Code,
                    Message = mallCardRes.Message
                };
            }

            var memberTagRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "CreateMemberTags",
                Args = new List<string> { mallCardRes.Data.RefID, request.tagName }
            })).ConfigureAwait(false);

            if (memberTagRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = memberTagRes.Code,
                    Message = memberTagRes.Message
                };
            }
            if (memberTagRes != null && memberTagRes.Data != null)
            {
                var memberInfoModel = Newtonsoft.Json.JsonConvert.DeserializeObject<CityMemberInfoModel>(memberTagRes.Data);
                if (memberInfoModel.status != 200)
                {
                    return new ResponseModel
                    {
                        Code = memberInfoModel.status,
                        Message = memberInfoModel.message
                    };
                }
                
                //领取会员权益
                var acquireMemberRight = await AcquireMemberRight(request);
                if (acquireMemberRight.Code == 1)
                {
                    return new ResponseModel
                    {
                        Code = 1,
                        Message = "点亮成功，领取权益成功"
                    };
                }
                //领取权益失败，删除城市勋章
                var deleteCityMemberTag = await DeleteCityMemberTag(request, mallCardRes.Data.RefID);
                if (deleteCityMemberTag.Code == 1)
                {
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = "领取权益失败，点亮勋章失败"
                    };
                }
                else
                {// 领取权益失败，删除城市勋章失败
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = "点亮成功，领取权益失败 " + deleteCityMemberTag.Message
                    };
                }
            }
            //点亮失败
            return new ResponseModel
            {
                Code = 0,
                Message = "点亮城市勋章失败"
            };
        }
        #endregion

        #region 删除线下勋章
        public async Task<ResponseModel> DeleteCityMemberTag(CityMemberRightRequest request, string memberID)
        {

            //手机号获取会员卡号
            //var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, Mobile = request.Mobile };
            //var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            //if (mallCardRes.Code != 1)
            //{
            //    return new ResponseModel
            //    {
            //        Code = mallCardRes.Code,
            //        Message = mallCardRes.Message
            //    };
            //}

            var memberTagRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "DeleteMemberTags",
                Args = new List<string> { memberID, request.tagName }
            })).ConfigureAwait(false);

            if (memberTagRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = memberTagRes.Code,
                    Message = memberTagRes.Message
                };
            }
            if (memberTagRes != null && memberTagRes.Data != null)
            {
                var memberInfoModel = Newtonsoft.Json.JsonConvert.DeserializeObject<CityMemberInfoModel>(memberTagRes.Data);
                if (memberInfoModel.status != 200)
                {
                    return new ResponseModel
                    {
                        Code = memberInfoModel.status,
                        Message = memberInfoModel.message
                    };
                }
                return new ResponseModel
                {
                    Code = 1,
                    Message = memberInfoModel.message
                };
            }
            return new ResponseModel
            {
                Code = 0,
                Message = "取消点亮城市勋章失败"
            };
        }
        #endregion

    }
}
