using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Repository.Taikoo;
using Mc.Custom.ClientApp.Repository.XYTGH;
using Mc.Custom.ClientApp.Service.ContractModel.Invite;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGH;
using Mc.Custom.ClientApp.Service.ContractModel.XYTGL;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.XYTGH;
using Mc.Custom.Enum.XYTGH;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.PayCenter.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class XYTGHService
    {
        private static ReceiveCouponRepo receiveCouponRepo => RepositoryContainer.Resolve<ReceiveCouponRepo>();
        private static BirthdayGiftCouponRepo birthdayGiftCouponRepo => RepositoryContainer.Resolve<BirthdayGiftCouponRepo>();
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static CouponGroupRepo couponGroupRepo => RepositoryContainer.Resolve<CouponGroupRepo>();
        private static RecordStatisticsRepo recordStatisticsRepo => RepositoryContainer.Resolve<RecordStatisticsRepo>();
        private static ValetParkingRightsRepo valetParkingRightsRepo => RepositoryContainer.Resolve<ValetParkingRightsRepo>();
        //XYTGHGiftCouponQuotaRepository quotaRepository => RepositoryContainer.Resolve<XYTGHGiftCouponQuotaRepository>();
        private static MLong_CustomRepostory<BirthdayGiftCoupon> quotaRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<BirthdayGiftCoupon>>();

        private static MLong_CustomRepostory<XiaoJuRight> xiaoJuRightRepository=> RepositoryContainer.Resolve<MLong_CustomRepostory<XiaoJuRight>>();

        private static MLong_CustomRepostory<XiaoJuRightConfig> xiaoJuRightConfigRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<XiaoJuRightConfig>>();

        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();
        public static async Task<InvitedUserResponse> GetInvitedUser(InvitedUserRequest request)
        {
            var result = new InvitedUserResponse()
            {

            };
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteUser.Code == 1)
            {
                result.Data = new InvitedUserModel()
                {
                    ID = inviteUser.Data.ID,
                    UserName = inviteUser.Data.UserName,
                    Avatar = inviteUser.Data.Avatar,
                    NickName = inviteUser.Data.NickName
                };
            }
            else
            {
                result.Code = 0;
            }
            return result;
        }

        public static async Task<ResponseModel<List<string>>> GetUserTag(UserTagRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<List<string>>
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            var memberTagRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "MemberTagName",
                Args = new List<string> { cardRes.Data.RefID }
            })).ConfigureAwait(false);
            if (memberTagRes.Code == 1)
            {
                var memberTag = JsonConvert.DeserializeObject<MemberTagModel>(memberTagRes.Data);
                if (memberTag.status == "0000" && memberTag.data != null)
                {
                    var UserTags = memberTag.data.Select(x => x.tagName).ToList();
                    return new ResponseModel<List<string>>
                    {
                        Data = UserTags
                    };
                }
                else
                {
                    return new ResponseModel<List<string>>
                    {
                        Code = ResponseCode.Fail.GetValue(),
                        Message = memberTag.message
                    };

                }
            }
            else
            {
                return new ResponseModel<List<string>>
                {
                    Code = memberTagRes.Code,
                    Message = memberTagRes.Message
                };
            }
        }

        public static async Task<ParkingRightsResponse> ParkingRights(ParkingRightsRequest request)
        {
            var rights = await valetParkingRightsRepo.GetAsync(e=>e.MallID == request.MallID);
            if(rights == null || rights.RightsPolicys == null || rights.RightsPolicys.Count == 0)
            {
                return new ParkingRightsResponse
                {
                    Code = 0,
                    Message = "代客泊车暂无可用的会员权益"
                };
            }
            var card_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if(card_res.Code!=1 || card_res.Data == null || !card_res.Data.CardTypeID.HasValue)
            {
                return new ParkingRightsResponse
                {
                    Code = 0,
                    Message = card_res.Message
                };
            }
            var right = rights.RightsPolicys.FirstOrDefault(e=>e.MallcardType.ID == card_res.Data.CardTypeID.Value);
            if(right == null)
            {
                return new ParkingRightsResponse
                {
                    Code = 0,
                    Message = "暂无可用的会员权益"
                };
            }
            return new ParkingRightsResponse {
                Code = 1,
                Data = new ParkingRightsModel {
                    TypeID = right.MallcardType.ID,
                    TypeName = right.MallcardType.Name,
                    RightsType = (int)right.RightsType,
                    Val = right.RightsVal
                }
            };
        }

        internal static async Task<MQNoResultResponse> MQGradeChange(MQGradeChangeRequest request)
        {
            var result = new MQNoResultResponse();
            #region 记录升降级信息
            var entity = new Entity.MallCard.MallCardGradeChange()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UserID,
                CardNo = request.Data.CardNo,
                EventID = request.Data.EventID,
                Type = (Enum.MallCard.GradeChangeType)request.Data.GradeType,
                Desc = request.Data.Desc,
                GradeChangeTime = request.Data.CreateTime,
                NewMallCardTitle = request.Data.TitleAfter,
                NewMallCardTypeID = request.Data.CardTypeAfterID,
                OldMallCardTitle = request.Data.TitleBefore,
                OldMallCardTypeID = request.Data.CardTypeBeforeID
            };
            await MallCardService.GradeChangeSave(entity);

            #endregion

            #region 邀请
            //获取邀请记录
            var inviteRecord = await InviteService.GetInviteWaitRewardRecordByUID(request.Data.MallID, request.Data.UserID);
            if (inviteRecord == null)
            {
                return result;
            }
            //检查对应的活动是否有效
            var inviteActivity = await InviteService.GetInvitingActivity(request.Data.MallID, inviteRecord.ActivityID);
            if (inviteActivity == null)
            {
                result.Code = 0;
                result.Message = "当前无有效的邀请活动";
                return result;
            }
            //发放奖励
            await InviteService.InviteSendRewardAndSaveToRewardRecord(inviteRecord, inviteActivity);

            #endregion
            return result;
        }
        internal static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            var result = new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { };

            #region 邀请
            //单独发放奖励
            var res = await InviteService.InviteSuccess(new InvitSuccessRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
                InvitedUID = request.Data.InvitedUID,
                Mobile = request.Data.Mobile,
                UserName = request.Data.UserName,
                CardNo = request.Data.CardNo,
                RefID = request.Data.RefID,
                ApplyTime = request.Data.ApplyTime.Value,
                CreateTime = request.Data.CreateTime,
            }, false);
            //处理返回code，当有多个处理时需注意
            if (res.Code != 1)
            {
                result.Code = res.Code;
            }
            result.Message = res.Message;
            //result.Message += (" | " + res.Message);

            #endregion

            return result;
        }


        #region 获取生日礼，升级礼
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CouponGroupResponse> GetGiftCouponGroup(CouponGroupRequest request)
        {
            var result = new CouponGroupResponse();
            //查询该商场 卡等级
            var cardList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
            {
                MallID = request.MallID
            });
            if (cardList.Code != 1)
            {
                result.Code = cardList.Code;
                result.Message = cardList.Message;
                return result;
            }
            // 数据
            var data = await couponGroupRepo.GetCouponGroup(request.MallID, request.CouponChannel, null);
            if (data == null)
            {
                result.Code = 0;
                result.Message = "服务异常,请重试";
                return result;
            }

            var groupList = ObjectMapperManager.DefaultInstance.GetMapper<List<CouponGroup>, List<CouponGroupModel>>().Map(data);

            #region 获取 最新的 券剩余量
            //获取 最新的 券剩余量
            var couponInfoList = new List<ContractModel.XYTGH.CouponInfo>();
            foreach (CouponGroupModel cgmodel in groupList)
            {
                couponInfoList.AddRange(cgmodel.CouponInfoList);
            }
            if (couponInfoList.Count > 0)
            {
                couponInfoList = couponInfoList.Where((x, i) => couponInfoList.FindIndex(n => n.CouponRulesID == x.CouponRulesID) == i).ToList();

                var ciList = ObjectMapperManager.DefaultInstance.GetMapper<List<ContractModel.XYTGH.CouponInfo>, List<Entity.BirthdayGift.CouponInfo>>().Map(couponInfoList);
                var bgCouponList = await birthdayGiftCouponRepo.GetBirthdayGiftCouponByIds(request.MallID, request.CouponChannel, ciList);

                foreach (BirthdayGiftCoupon bgcModel in bgCouponList)
                {
                    foreach (CouponGroupModel gmodel in groupList)
                    {
                        var newcoupon = gmodel.CouponInfoList.FirstOrDefault(e => e.CouponRulesID == bgcModel.ID);
                        if (newcoupon != null)
                        {
                            newcoupon.PutInCount = bgcModel.PutInCount;
                            newcoupon.RemainCount = bgcModel.RemainCount;
                            newcoupon.RewardCount = bgcModel.RewardCount;
                            newcoupon.ReceivedCount = bgcModel.ReceivedCount;
                            newcoupon.Icon = bgcModel.Icon;
                            newcoupon.SubName = bgcModel.SubName;
                        }
                    }
                }
            }

            #endregion

            var cardGroupList = new List<CardGroupModel>();
            foreach (MemberCardConfigModel cardModel in cardList.Data)
            {
                var cardGroup = new CardGroupModel();
                cardGroup.CouponGroupList = new List<CouponGroupModel>();
                foreach (CouponGroupModel cgmodel in groupList)
                {
                    if (cardModel.ID == cgmodel.CardID)
                    {
                        cardGroup.CardPhoto = cardModel.Photo;
                        cardGroup.CardTitle = cardModel.Title;
                        cardGroup.CardID = cardModel.ID;
                        cardGroup.CouponGroupList.Add(cgmodel);
                    }
                }
                if (cardGroup.CouponGroupList.Count > 0)
                {
                    cardGroupList.Add(cardGroup);
                }
            }

            var couponReceive = new Tuple<List<ReceiveCouponRecord>, bool, long>(new List<ReceiveCouponRecord>(), false, 0);

            //用户会员信息
            MallCardGetResponse mallCardData = null;

            //处理，券是否可被领取
            if (request.CouponChannel == 27)//生日礼
            {
                var res = await CheckBirthdayCouponState(new CouponGroupRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    CouponChannel = request.CouponChannel,
                });
                couponReceive = res;
            }
            else if (request.CouponChannel == 28)
            {

                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

                var res = await CheckUpgradeCouponState(new CouponGroupRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    CouponChannel = request.CouponChannel,
                }, mallCardRes);
                couponReceive = res;
                mallCardData = mallCardRes;
            }

            // 处理 分组信息
            if (!couponReceive.Item2)//不可被领取 标记 卡级中的分组 
            {
                foreach (CardGroupModel ccm in cardGroupList)
                {
                    foreach (CouponGroupModel cgm in ccm.CouponGroupList)
                    {
                        cgm.HasBeen = 2;
                    }
                }

            }
            else //可领取 的分组
            {
                foreach (CardGroupModel ccm in cardGroupList)
                {
                    foreach (CouponGroupModel cgm in ccm.CouponGroupList)
                    {
                        foreach (ReceiveCouponRecord rcr in couponReceive.Item1)
                        {
                            if (rcr.CouponGroupID == cgm.ID) //该分组 当月已被领取
                            {
                                cgm.HasBeen = 1;
                            }
                            if (ccm.CardID == rcr.CardID)
                            {//领取记录中，当前卡等级
                                result.ReceiveCardID = rcr.CardID;
                            }
                        }
                    }
                }
            }

            result.Data = cardGroupList;
            return result;
        }


        #endregion

        #region 领取生日礼，升级礼

        /// <summary>
        /// 领取券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> GetCouponByChannel(ReceiveCouponRequest request)
        {
            var result = new ResponseModel();
            #region 参数验证
            if (request.CouponChannel != 27 && request.CouponChannel != 28)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;

            }
            #endregion
            #region 验证 用户是否 可领取

            //查询 券规则
            var couponRule = await birthdayGiftCouponRepo.GetBirthdayGiftCoupon(request.MallID, request.CouponRulesID, request.CouponChannel);
            if (couponRule == null)
            {
                result.Code = 0;
                result.Message = "券投放规则不存在";
                return result;
            }
            if (couponRule.RemainCount <= 0)//剩余量，和限额，
            {
                result.Code = 0;
                result.Message = "券已被领取完";
                return result;
            }
            if (couponRule.RewardCount > 0 && couponRule.ReceivedCount > 0 && couponRule.RewardCount <= couponRule.ReceivedCount)
            {
                result.Code = 0;
                result.Message = "当月券已被领取完";
                return result;
            }

            #region 判断卡等级是否相符

            //用户会员信息
            MallCardGetResponse mallCardData = null;


            if (request.CouponChannel == 27)//生日礼
            {
                var res = await CheckBirthdayCouponState(new CouponGroupRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    CouponChannel = request.CouponChannel,
                });
                // 处理 分组信息
                if (!res.Item2)//不可被领取 标记 卡级中的分组 
                {
                    result.Code = 0;
                    result.Message = "不符合领取条件";
                    return result;
                }

                if (res.Item1.Count > 0)
                {//有领取记录，以领取记录中的卡等级为主
                    foreach (ReceiveCouponRecord rcr in res.Item1)
                    {
                        if (rcr.CardID != request.CardID)
                        {//领取记录中，当前卡等级
                         //当前用户卡等级与券所需卡等级不符
                            result.Code = 0;
                            result.Message = "卡等级不符合";
                            return result;
                        }
                    }
                }else
                {//没有领取记录，以当前卡级为主
                    var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
                    var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                    if (mallCardRes.Code != 1 || mallCardRes.Data == null)
                    {
                        result.Code = mallCardRes.Code;
                        result.Message = mallCardRes.Message;
                        return result;
                    }
                    if (mallCardRes.Data.CardTypeID != request.CardID)
                    {
                        result.Code = 0;
                        result.Message = "卡等级不符合";
                        return result;
                    }
                    mallCardData = mallCardRes;
                }
            }
            else if (request.CouponChannel == 28)
            {

                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

                var res = await CheckUpgradeCouponState(new CouponGroupRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    CouponChannel = request.CouponChannel,
                }, mallCardRes);
                // 处理 分组信息
                if (!res.Item2)//不可被领取 标记 卡级中的分组 
                {
                    result.Code = 0;
                    result.Message = "不符合领取条件";
                    return result;
                }
                if (res.Item3 != request.CardID)
                {
                    //当前用户卡等级与券所需卡等级不符
                    result.Code = 0;
                    result.Message = "卡等级不符合";
                    return result;
                }
                mallCardData = mallCardRes;
            }

            #endregion

            //查询记录表 //同一组只能领一张
            var recordData = await receiveCouponRepo.GetReceiveCouponRecordByGroupID(request.MallID, request.UID, request.CouponChannel, request.CouponGroupID);
            if (recordData != null && recordData.Count() > 0)
            {
                result.Code = 0;
                result.Message = "不可重复领取";
                return result;
            }

            var statics = await recordStatisticsRepo.UpdateExchangedCount(request.CouponGroupID, request.UID, request.CouponChannel);
            if (statics == null)
            {
                result.Code = 0;
                result.Message = "本券领取次数达到上限";
                return result;
            }
            string staticId = statics.ID;
            #region 先减库存
            // 减库存
            if (couponRule.RewardCount > 0)
            {//有限制，记录领取数量

                var query = BirthdayGiftCouponRepo.Filter.Where(e => e.ID == request.CouponRulesID);
                query = BirthdayGiftCouponRepo.Filter.And(query, BirthdayGiftCouponRepo.Filter.Where(e => e.ReceivedCount < couponRule.RewardCount));
                var update = Builders<BirthdayGiftCoupon>.Update.Inc(s => s.RemainCount, -1).Inc(g => g.ReceivedCount, 1);
                var couponUpdate = await birthdayGiftCouponRepo.FindOneAndUpdateAsync(query, update);
                if (couponUpdate == null)
                {
                    result.Code = 0;
                    result.Message = "券已被领取完";
                    return result;
                }

                //await birthdayGiftCouponRepo.FindOneAndUpdateAsync(e => e.ID == request.CouponRulesID, Builders<BirthdayGiftCoupon>.Update.Inc(e => e.RemainCount, -1)
                //       .Inc(e => e.ReceivedCount, 1));
            }
            else
            {//无限制不记录
                await birthdayGiftCouponRepo.FindOneAndUpdateAsync(e => e.ID == request.CouponRulesID, Builders<BirthdayGiftCoupon>.Update.Inc(e => e.RemainCount, -1));
            }
            #endregion


            #endregion

            #region 领券
            //券领取编号
            var recordNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("ReceiveCouponRecord", "RecordNo", request.MallID);

            var userCouponList = new List<SendCoupon_UserInfo> {
                new SendCoupon_UserInfo() {

                    PICMID = couponRule.PutID,
                    UserID = request.UID,
                    TraceID = recordNo,
                }
            };
            //领券
            var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
            {
                MallID = request.MallID,
                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                ChangeChannel = request.CouponChannel == 27 ? CouponCenter.Enum.CouponChangeChannelV2.BirthdayGift : CouponCenter.Enum.CouponChangeChannelV2.UpgradeGift,
                IsAllSuccess = true,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                UserList = userCouponList
            });

            if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (mallCardData == null)
                {
                    var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
                    var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                    mallCardData = mallCardRes;
                }
                var couponModel = sendRes.Data.FirstOrDefault();
                var receive = new ReceiveCouponRecord()
                {
                    RecordNo = recordNo,
                    MallID = request.MallID,
                    UID = request.UID,
                    CouponRulesID = request.CouponRulesID,
                    CouponGroupID = request.CouponGroupID,
                    CardID = request.CardID,
                    CouponChannel = request.CouponChannel,
                    CreateTime = DateTime.Now
                };
                if (couponModel != null)
                {
                    receive.CouponVCode = couponModel.VCode;
                }
                if (mallCardData !=null && mallCardData.Code == 1 && mallCardData.Data != null)
                {
                    receive.CardNo = mallCardData.Data.CardNo;
                    receive.CardTitle = mallCardData.Data.CardTitle;
                    receive.Mobile = mallCardData.Data.Mobile;
                }
                //记录表
                await receiveCouponRepo.InsertAsync(receive);

                result.Code = 1;
                return result;

            }else
            {//领取失败

                // 加库存
                if (couponRule.RewardCount > 0)
                {//有限制，记录领取数量
                    await birthdayGiftCouponRepo.FindOneAndUpdateAsync(e => e.ID == request.CouponRulesID, Builders<BirthdayGiftCoupon>.Update.Inc(e => e.RemainCount, 1)
                           .Inc(e => e.ReceivedCount, -1));
                }
                else
                {//无限制不记录
                    await birthdayGiftCouponRepo.FindOneAndUpdateAsync(e => e.ID == request.CouponRulesID, Builders<BirthdayGiftCoupon>.Update.Inc(e => e.RemainCount, 1));
                }

                if (!string.IsNullOrEmpty(staticId))
                {
                    // 还原高级限购
                    await recordStatisticsRepo.UpdateExchangedCountByID(staticId, -1);
                }

            }
            #endregion

            result.Code = 0;
            result.Message = sendRes.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : sendRes.Message;
            return result;
        }

        #endregion

        #region 是否有待领取生日礼
        public static async Task<ResponseModel<bool>> CheckBirthdayCoupon(CouponGroupRequest request)
        {
            var result = new ResponseModel<bool>();
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                result.Code = user.Code;
                result.Message = user.Message;
                return result;
            };
            if (user.Data.Remark2 == null || user.Data.Remark2 == "")
            {
                result.Code = 0;
                result.Message = "生日信息不存在";
                return result;
            }
            var birthday = user.Data.Remark2;// user.Data.Birthday.Value.ToString("MM");
            var nowdate = DateTime.Now.ToString("MM");
            if (Convert.ToInt16(birthday) != Convert.ToInt16(nowdate))
            {
                result.Code = 1;
                result.Data = false;
                result.Message = "当前不是生日月";
                return result;
            }
            request.CouponChannel = 27;

            //查询记录表
            var recordData = await receiveCouponRepo.GetReceiveCouponRecord(request.MallID, request.UID, request.CouponChannel);
            if (recordData == null || recordData.Count() <= 0)
            {//没有领取记录
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code != 1 || mallCardRes.Data == null)
                {//查询当前卡等级
                    result.Code = 1;
                    result.Data = false;
                    result.Message = mallCardRes.Message;
                    return result;
                }
                var gList = await couponGroupRepo.GetCouponGroup(request.MallID, request.CouponChannel, mallCardRes.Data.CardTypeID);
                if (gList != null && gList.Count() > 0)
                {//该卡级下 有券 可领
                    result.Code = 1;
                    result.Data = true;//没有记录，可领取
                    return result;
                }

                result.Code = 0;
                result.Message = "当前卡级没有券信息";
                return result;

            }

            var oldCardID = recordData[0].CardID;

            //存在记录，判断已领卡级是否领完
            var groupList = await couponGroupRepo.GetCouponGroup(request.MallID, request.CouponChannel, oldCardID);
            if (groupList != null && groupList.Count() > 0)
            {
                //判断 分组权益 是否都领已
                var rlist = new List<object>();
                foreach (ReceiveCouponRecord recordModel in recordData)
                {
                    foreach (CouponGroup groupModel in groupList)
                    {
                        //2022/1/4 奖励组级 校验
                        if (recordModel.CouponGroupID == groupModel.ID)
                        {
                            //当前分组  已领取过了
                            rlist.Add(groupModel);
                        }
                        //var recordList = groupModel.CouponInfoList.Where(t => t.CouponRulesID == recordModel.CouponRulesID && t.CardID == oldCardID).Select(t => new ReceiveCouponRecord { RecordNo = recordModel.RecordNo }).ToList();
                        //if (recordList.Count() > 0)
                        //{
                        //    rlist.Add(recordList);
                        //}
                    }
                }
                if (rlist.Count() >= groupList.Count())
                {
                    result.Code = 1;
                    result.Data = false;//都已领取
                    return result;
                }

                result.Code = 1;
                result.Data = true;//可领取
                return result;

            }

            result.Code = 0;
            result.Message = "当前卡级没有券信息";
            return result;
        }

        #endregion

        #region 是否有待领取升级礼
        public static async Task<ResponseModel<bool>> CheckUpgradeCoupon(CouponGroupRequest request)
        {
            var result = new ResponseModel<bool>();

            var change = await MallCardService.GetLastMallCardGradeChange(new GetMallCardGradeChangeRequest()
            {
                MallID = request.MallID,
                UID = request.UID,
            });

            if (change.Code != 1)//没有升降级记录
            {
                result.Code = 1;
                result.Data = false;
                result.Message = "没有升级记录";
                return result;
            }
            if (change.Data != null && change.Data.Type != 0)//降级，不能领
            {
                result.Code = 1;
                result.Data = false;
                result.Message = "降级，不能领";
                return result;
            }

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1 || mallCardRes.Data == null)
            {
                result.Code = 1;
                result.Data = false;
                result.Message = mallCardRes.Message;
                return result;
            }
            request.CouponChannel = 28;


            //当前卡级所有的券分组
            var groupList = await couponGroupRepo.GetCouponGroup(request.MallID, request.CouponChannel, mallCardRes.Data.CardTypeID);
            if (groupList != null && groupList.Count() > 0)
            {

                //查询记录表 
                //2022/1/4 （同一卡级不可多次领取）查询卡级中券分组 是否有领取记录，有记录则不可领取
                var recordData = await receiveCouponRepo.GetReceiveCouponRecordByCardID(request.MallID, request.UID, request.CouponChannel, mallCardRes.Data.CardTypeID);
                if (recordData == null || recordData.Count() <= 0)
                {//没有领取记录
                    result.Code = 1;
                    result.Data = true;//可领取
                    return result;
                }

                //判断 分组权益 是否都领已
                var rlist = new List<object>();
                foreach (ReceiveCouponRecord recordModel in recordData)
                {

                    foreach (CouponGroup groupModel in groupList)
                    {
                        //2022/1/4 奖励组级 校验
                        if (recordModel.CouponGroupID == groupModel.ID)
                        {
                            //当前分组  已领取过了
                            rlist.Add(groupModel);
                        }
                        //var recordList = groupModel.CouponInfoList.Where(t => t.CouponRulesID == recordModel.CouponRulesID && t.CardID == mallCardRes.Data.CardTypeID).Select(t => new ReceiveCouponRecord { RecordNo = recordModel.RecordNo }).ToList();
                        //if (recordList.Count() > 0)
                        //{
                        //    rlist.Add(recordList);
                        //}
                    }
                }
                if (rlist.Count() >= groupList.Count())
                {
                    result.Code = 1;
                    result.Data = false;//都已领取
                    return result;
                }

                result.Code = 1;
                result.Data = true;//可领取
                return result;

            }

            result.Code = 0;
            result.Message = "当前卡级没有券信息";
            return result;
        }

        #endregion



        #region 生日礼领取情况
        public static async Task<Tuple<List<ReceiveCouponRecord>, bool, long>> CheckBirthdayCouponState(CouponGroupRequest request)
        {
            var result = new List<ReceiveCouponRecord>();
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1 || user.Data == null)
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            };
            if (user.Data.Remark2 == null || user.Data.Remark2 == "") // if (!user.Data.Birthday.HasValue)
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            }
            var birthday = user.Data.Remark2;// user.Data.Birthday.Value.ToString("MM");
            var nowdate = DateTime.Now.ToString("MM");
            if (Convert.ToInt16(birthday) != Convert.ToInt16(nowdate))
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            }

            //查询记录表
            var recordData = await receiveCouponRepo.GetReceiveCouponRecord(request.MallID, request.UID, request.CouponChannel);
            if (recordData == null || recordData.Count() <= 0)
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, true, 0);
            }

            return new Tuple<List<ReceiveCouponRecord>, bool, long>(recordData, true, 0);

        }

        #endregion

        #region 升级礼领取情况
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallCardRes"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<ReceiveCouponRecord>, bool, long>> CheckUpgradeCouponState(CouponGroupRequest request, MallCardGetResponse mallCardRes)
        {
            var result = new List<ReceiveCouponRecord>();

            //升降级
            var change = await MallCardService.GetLastMallCardGradeChange(new GetMallCardGradeChangeRequest()
            {
                MallID = request.MallID,
                UID = request.UID,
            });
            if (change.Code != 1)//没有升降级记录
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            }
            if (change.Data != null && change.Data.Type != 0)//降级，不能领
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            }

            if (mallCardRes == null || mallCardRes.Code != 1 || mallCardRes.Data == null)
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, false, 0);
            }
            request.CouponChannel = 28;
            //查询记录表
            var recordData = await receiveCouponRepo.GetReceiveCouponRecordByCardID(request.MallID, request.UID, request.CouponChannel, mallCardRes.Data.CardTypeID);
            if (recordData == null || recordData.Count() <= 0)
            {
                return new Tuple<List<ReceiveCouponRecord>, bool, long>(result, true, mallCardRes.Data.CardTypeID.HasValue?mallCardRes.Data.CardTypeID.Value:0);
            }

            return new Tuple<List<ReceiveCouponRecord>, bool, long>(recordData, true, mallCardRes.Data.CardTypeID.HasValue ? mallCardRes.Data.CardTypeID.Value : 0);

        }

        #endregion


        #region 月度更新可领取数量服务
        public static async Task XYTGH_QuotaCouponSyncJob()
        {
            new Task(async () =>
            {
                try
                {
                    var tagTime = DateTime.Now.AddMinutes(-15);
                    var orders = await quotaRepository.GetListAsync(o => o.MallID > 0 && o.RewardCount > 0 && !o.IsDel);
                    foreach (var order in orders)
                    {
                        order.ReceivedCount = 0;//每月限额 领取数量 更新
                        await quotaRepository.FindOneAndUpdateAsync(o => o.ID == order.ID, order);
                    }
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError("兴业太古汇月度更新可领取数量服务" + ex.Message, ex);
                }

            }).Start();
        }

        #endregion
        #region 小桔充电桩
        /// <summary>
        /// 添加小桔权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddXiaoJuRight(AddXiaoJuRightRequest request)
        {
            var createTime = DateTime.Now;
            var config = await xiaoJuRightConfigRepository.GetAsync(x => !x.IsDel && x.MallID == request.Mallid);
            if (config == null)
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "需先配置减免金额"
                };
            }
            if (string.IsNullOrEmpty(request.CarNo))
            {
                return new ResponseModel()
                {
                    Code = 2,
                    Message = "参数异常：车牌号不能为空"
                };
            }
            if (string.IsNullOrEmpty(request.RefID))
            {
                return new ResponseModel()
                {
                    Code = 2,
                    Message = "参数异常：业务ID不能为空"
                };
            }
            if (request.Time == null)
            {
                return new ResponseModel()
                {
                    Code = 2,
                    Message = "参数异常：交易时间不能为空"
                };
            }
            if (await xiaoJuRightRepository.ExistsAsync(x => x.RefID == request.RefID && x.MallID == request.Mallid))
            {
                return new ResponseModel()
                {
                    Code = 3,
                    Message = "不能重复写入白名单"
                };
            }
            request.CarNo = System.Web.HttpUtility.UrlDecode(request.CarNo);
            await xiaoJuRightRepository.InsertAsync(new XiaoJuRight()
            {
                RightCode = Guid.NewGuid().ToString("N"),
                CarNo = request.CarNo,
                MallID = request.Mallid,
                CreateTime = createTime,
                UseStatus = UseStatus.WaitUse,
                Price = config.Price,
                TakeEffectTime= request.Time.Value,
                RefID=request.RefID
            });
            return new ResponseModel() { };
        }
        /// <summary>
        /// 获取小桔权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetXiaoJuCoupon(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            var nowTime = DateTime.Now;
            #region 验证车牌号
            var carNo = GetCarNo(request.ExtendFields);//车牌号
            if (string.IsNullOrEmpty(carNo))
            {
                return new Park.DiscountService.ContractModel.GetStandardRightsResponse()
                {
                    Code = 0,
                    Message = "车牌号不能为空"
                };
            }
            #endregion
            #region 判断是否有权益
            var checkResult =await CheckUseRightCount(carNo, request.MallID, nowTime);
            if (checkResult.Item1)
            {
                return new Park.DiscountService.ContractModel.GetStandardRightsResponse()
                {
                    Code = 0,
                    Message = checkResult.Item2
                };
            }
            #endregion 
            Park.DiscountService.ContractModel.GetStandardRightsResponse result = new Park.DiscountService.ContractModel.GetStandardRightsResponse();
            result.Data = new Mc.Park.DiscountService.ContractModel.RightsRuleModel();
            result.Data.RuleName = "充电权益";//必填 优惠规则名称 直接取discountName
            result.Data.ShowType = 0;//必填 优惠展示类型 0=勾选，1=列表单选，2=列表多选
            var right = await xiaoJuRightRepository.GetAsync(Builders<XiaoJuRight>.Filter.Where(x => x.MallID == request.MallID && x.CarNo == carNo && x.UseStatus == UseStatus.WaitUse), sort: Builders<XiaoJuRight>.Sort.Ascending(x => x.TakeEffectTime));
            if (right == null)
            {
                return new Park.DiscountService.ContractModel.GetStandardRightsResponse()
                {
                    Code = 0,
                    Message = "该车牌没有可用权益"
                };
            }
            result.Data.Status = true;
            result.Data.IsShow = true;
            result.Data.RightsList = new List<Park.DiscountService.ContractModel.RightsModel>();
            result.Data.RightsList.Add(new Park.DiscountService.ContractModel.RightsModel()
            {
                OrderRecord = request.OrderRecord,
                RightsID = right.RightCode,//必填 优惠id，核销需要使用（唯一）
                RightsType = 0,//必填 优惠类型 0|金额
                RightsName = $"小桔充电后停车享受{right.Price}元优惠",//必填 优惠项名称 例：5元代金券
                Amount = (int)Math.Round(right.Price * 100),//必填 优惠金额（分）
            });
            return result;
        }
        /// <summary>
        /// 核销小桔权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> DeduXiaoJuCoupon(Park.DiscountService.ContractModel.DeductStandardRightsRequest request)
        {
            var nowTime = DateTime.Now;
            if (string.IsNullOrEmpty(request.RightID))//优惠id
            {
                return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
                {
                    Code = 0,
                    Message = "权益ID不能为空"
                };
            }
            var right = await xiaoJuRightRepository.GetAsync(x => x.RightCode == request.RightID && x.UseStatus == UseStatus.WaitUse && x.MallID == request.MallID);
            if (right == null)//扣除权益失败
            {
                return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
                {
                    Code = 0,
                    Message = "没有可用的权益"
                };
            }
            var checkResult = await CheckExpiry(request.MallID, nowTime, right.CreateTime);
            if (checkResult.Item1) {
                return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
                {
                    Code = 0,
                    Message = checkResult.Item2
                };
            }
            await xiaoJuRightRepository.FindOneAndUpdateAsync(Builders<XiaoJuRight>.Filter.Where(x => x.RightCode == request.RightID), Builders<XiaoJuRight>.Update.Set(x => x.UseStatus, UseStatus.Used).Set(x => x.UseTime, nowTime)); 
            return new Park.DiscountService.ContractModel.DeductStandardRightsResponse()
            {
                Code = 1,
                Data = new Park.DiscountService.ContractModel.DeductRightsModel()
                {
                    IsSuc = true,
                    RightsID = request.RightID,
                }
            };

        }
        /// <summary>
        /// 回滚小桔权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Park.DiscountService.ContractModel.RollbackStandardRightsResponse> RollbackXiaoJuCoupon(Park.DiscountService.ContractModel.RollbackStandardRightsRequest request)
        {
            var nowTime = DateTime.Now;
            if (string.IsNullOrEmpty(request.RightsID))
            {
                return new Park.DiscountService.ContractModel.RollbackStandardRightsResponse()
                {
                    Code = 0,
                    Message = "权益ID不能为空"
                };
            }
            var right = await xiaoJuRightRepository.GetAsync(x => x.RightCode == request.RightsID);
            if (right==null) {
                return new Park.DiscountService.ContractModel.RollbackStandardRightsResponse()
                {
                    Code = 0,
                    Message = "权益不存在"
                };
            }
            var checkResult = await CheckExpiry(request.MallID, nowTime, right.CreateTime);
            if (checkResult.Item1)//表示应该是过期的
            {
                await xiaoJuRightRepository.FindOneAndUpdateAsync(Builders<XiaoJuRight>.Filter.Where(x => x.RightCode == request.RightsID), Builders<XiaoJuRight>.Update.Set(x => x.UseStatus, UseStatus.Expiry).Set(x => x.ExpireTime, nowTime));
            }
            else {
                await xiaoJuRightRepository.FindOneAndUpdateAsync(Builders<XiaoJuRight>.Filter.Where(x => x.RightCode == request.RightsID), Builders<XiaoJuRight>.Update.Set(x => x.UseStatus, UseStatus.WaitUse).Set(x => x.ExpireTime, null).Set(x => x.UseTime, null));
            }
            return new Park.DiscountService.ContractModel.RollbackStandardRightsResponse
            {
                Code = 1,
                Data = new Park.DiscountService.ContractModel.RollbackRightsModel()
                {
                    IsSuc = true,
                    RightsID = request.RightsID,
                }
            };
        }
        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <returns></returns>
        private static string GetCarNo(string ExtendFields)
        {
            try
            {
                if (string.IsNullOrEmpty(ExtendFields))
                {
                    return "";
                }
                JObject obj = Newtonsoft.Json.Linq.JObject.Parse(ExtendFields);
                return obj["PlateNo"].ToString();
            }
            catch (Exception)
            {

                return "";

            }

        }
        /// <summary>
        /// 小桔充电桩权益实时刷新状态
        /// </summary>
        /// <returns></returns>
        public static ResponseModel XiaoJuRightJob(Mc.Custom.ClientApp.Service.ContractModel.BaseRequest request)
        {
            new Task(async () =>
            {
                    var nowTime = DateTime.Now;//当前时间
                    var day = DateTime.Now.ToShortDateString();
                    var configs = await xiaoJuRightConfigRepository.GetListAsync(x => !x.IsDel);
                if (configs != null && configs.Count > 0)
                {
                    foreach (var item in configs)
                    {
                        try
                        {
                            var clearTime = DateTime.Parse($"{day} {item.ClearTime}");//计算今天的清空时间
                            if (clearTime> nowTime) { //今天的清空时间大于当前时间，说明时间没到，应该清空昨天之前的时间
                                clearTime = DateTime.Parse($"{nowTime.AddDays(-1).ToShortDateString()} {item.ClearTime}");
                            }
                            await xiaoJuRightRepository.UpdateManyAsync(Builders<XiaoJuRight>.Filter.Where( x => x.MallID == item.MallID && x.UseStatus == UseStatus.WaitUse && x.CreateTime < clearTime), Builders<XiaoJuRight>.Update.Set(x=>x.UseStatus, UseStatus.Expiry).Set(x=>x.ExpireTime, nowTime));
                        }
                        catch (Exception ex)
                        {
                            await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                            {
                                CreateTime = DateTime.Now,
                                Exception = $"{item.MallID}刷新使用状态失败：{ex.Message}",
                                Type = (Enum.Logs.BusinessLogType)0,
                                TypeName ="小桔权益定时刷新使用状态"
                            });
                        }
                    }
                }
            }).Start();
            return new ResponseModel{};
        }

        /// <summary>
        /// 判断权益是否过期
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="NowTime">当前时间</param>
        /// <param name="CreateRightTime">权益创建时间</param>
        /// <returns>true：表示已过期</returns>
        private static async Task<Tuple<bool, string>> CheckExpiry(long mallid, DateTime NowTime, DateTime CreateRightTime)
        {
            var config = await xiaoJuRightConfigRepository.GetAsync(x => !x.IsDel && x.MallID == mallid);
            if (config == null)
            {
                return new Tuple<bool, string>(true, "该商场没有设置权益配置");
            }
            var ClearTimeSpan = config.ClearTime;
            var clearTime = DateTime.Parse($"{DateTime.Now.ToShortDateString()} {ClearTimeSpan}");//计算今天的清空时间
            if (CreateRightTime< clearTime)//当创建时间小于清空时间
            {
                if (clearTime < NowTime) //当清空时间小于当前时间 ，说明今天清空过了
                {
                    return new Tuple<bool, string>(true, "权益已过期"); 
                }
                
                clearTime = DateTime.Parse($"{NowTime.AddDays(-1).ToShortDateString()} {ClearTimeSpan}");
                //还没清空，则判断创建权益的时间是否小于上一次的清空时间 
                if (CreateRightTime< clearTime)//小于则被清空
                {
                    return new Tuple<bool, string>(true, "权益已过期");
                }
                return new Tuple<bool, string>(false, "");
            }
            return new Tuple<bool, string>(false, "");
        }
        /// <summary>
        /// 判断使用权益的次数是否达上线
        /// </summary>
        /// <param name="CarNo"></param>
        /// <param name="mallid"></param>
        /// <param name="NowTime"></param>
        /// <returns>true表示已达上线</returns>
        private static async Task<Tuple<bool,string>> CheckUseRightCount(string CarNo,long mallid, DateTime NowTime) 
        {
            var config = await xiaoJuRightConfigRepository.GetAsync(x => !x.IsDel&&x.MallID== mallid);
            if (config==null) {
                return new Tuple<bool, string>(true,"该商场没有设置权益配置");
            }
            DateTime beginTime,endTime;
            var clearTime = DateTime.Parse($"{DateTime.Now.ToShortDateString()} {config.ClearTime}");//计算今天的清空时间
            if (clearTime <= NowTime)
            { //清空时间小于等于当前时间，应该计算这一次的清空时间到下一清空时间的之间使用的次数
                endTime = DateTime.Parse($"{DateTime.Now.AddDays(1).ToShortDateString()} {config.ClearTime}"); //计算下一次的清空时间
                beginTime = clearTime;
            }
            else 
            {
                beginTime = DateTime.Parse($"{DateTime.Now.AddDays(-1).ToShortDateString()} {config.ClearTime}");//计算上一次的清空时间

                endTime = clearTime;
            }
            var count = await xiaoJuRightRepository.CountAsync(x => x.MallID == mallid && x.UseStatus == UseStatus.Used && x.UseTime >= beginTime && x.UseTime < endTime&&x.CarNo== CarNo);
            if (count>=3) {
                return new Tuple<bool, string>(true,"已达权益上线");
            }
            return new Tuple<bool, string>(false,"");
        }
        #endregion
    }
}
