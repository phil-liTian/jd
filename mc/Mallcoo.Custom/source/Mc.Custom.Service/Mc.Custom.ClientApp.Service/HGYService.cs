using Mc.Custom.ClientApp.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HGY;
using Mc.Custom.Entity.HGY;
using Mc.Custom.Enum.HGY;
using Newtonsoft.Json;
using Mc.CouponCenter.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.ClientApp.Repository.HGY;

namespace Mc.Custom.ClientApp.Service
{
    public class HGYService
    {
        private static RegisterRewardRepo registerRewardRepo => RepositoryContainer.Resolve<RegisterRewardRepo>();
        private static RegisterTypeRepo registerTypeRepo => RepositoryContainer.Resolve<RegisterTypeRepo>();
        private static RewardRecordRepo rewardRecordRepo => RepositoryContainer.Resolve<RewardRecordRepo>();
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static HGYCustomMemberRightsRepo hGYCustomMemberRightsRepo => RepositoryContainer.Resolve<HGYCustomMemberRightsRepo>();

        public static async Task<ResponseModel<OpenCardTypeModel>> OpenCardType(OpenCardTypeRequest request)
        {
            var registerReward = await registerRewardRepo.GetAsync(e => e.MallID == request.MallID && e.TypeID == request.LID
                && e.Status == Mall.Enum.Status.Normal && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (registerReward != null && registerReward.IsInitCardType)
            {
                return new ResponseModel<OpenCardTypeModel>
                {
                    Data = new OpenCardTypeModel
                    {
                        CardTitle = registerReward.MallcardType.Name,
                        CardTypeID = registerReward.MallcardType.ID
                    }
                };
            }
            return new ResponseModel<OpenCardTypeModel>
            {
                Code = 0
            };
        }

        /// <summary>
        /// 渠道规则校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CheckReward(RewardRuleRequest request)
        {
            var registerReward = await registerRewardRepo.GetAsync(e => e.MallID == request.Mallid && e.TypeID == request.LID
                && e.Status == Mall.Enum.Status.Normal && e.EndTime > DateTime.Now && e.StartTime <= DateTime.Now);
            if (registerReward == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "渠道开卡规则已失效"
                };
            }
            return new ResponseModel { };
        }

        public static async Task<ResponseModel> RegSendReward(SendRewardRequest request)
        {
            // 1.查询对应用户的奖励信息
            var reward = await rewardRecordRepo.GetAsync(e => e.UID == request.UID && e.RewardResult != Enum.HGY.RewardResult.Fail, readPreference: ReadPreference.Primary);
            if (reward == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "非本渠道注册开卡,无奖励信息"
                };
            }

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest {
                UserID = request.UID,
                MallID = request.MallID,
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }
            // 2.判断是否已获取奖励
            if (reward.RewardResult == RewardResult.Success)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "已奖励过,不能重复奖励"
                };
            }
            if (reward.RewardList != null)
            {
                foreach (var rewardItem in reward.RewardList)
                {
                    if (rewardItem.Result == RewardResult.Success)
                    {
                        continue;
                    }

                    // 3.奖励积分
                    if (rewardItem.RewardType == RewardType.Bonus)
                    {
                        var addResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                        {
                            Bonus = Convert.ToInt32(rewardItem.RewardValue),
                            BonusAction = ClientUser.Enum.BonusAction.NewUser,
                            Reason = "开卡成功",
                            BonusTime = DateTime.Now,
                            CreatorID = request.UID,
                            MallID = request.MallID,
                            UserID = request.UID,
                            RefID = $"{request.UID}_{reward.ID}"
                        });

                        rewardItem.Result = RewardResult.Success;
                        if (addResult.Code != 1)
                        {
                            rewardItem.Result = RewardResult.Fail;
                            rewardItem.Message = addResult.Message;
                        }
                    }
                    // 4.奖励券
                    if (rewardItem.RewardType == RewardType.Coupon)
                    {
                        var coupon = JsonConvert.DeserializeObject<VoucherCoupon>(rewardItem.RewardValue);
                        // 发券
                        var userCouponList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                        for (var i = 0; i < coupon.CountPerPerson; i++)
                        {
                            userCouponList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo {
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                PICMID = long.Parse(coupon.VoucherRealID),
                                UserID = request.UID,
                                UserName = reward.UserName,
                                TraceID = $"{reward.ID.ToString()}-n-{i}",
                                BussinessID = reward.No
                            });
                        }
                        var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam {
                            MallID = request.MallID,
                            ReceiveState = ReceiveState.Receive,
                            ChangeChannel = CouponChangeChannelV2.OpenCard,
                            IsAllSuccess = true,
                            ChangePlatform = CouponChangePlatformV2.Web,
                            UserList = userCouponList
                        });
                        rewardItem.Result = RewardResult.Success;
                        if (sendRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            rewardItem.Result = RewardResult.Fail;
                            rewardItem.Message = sendRes.Message;
                        }
                    }
                    // 5.奖励游戏机会
                    if (rewardItem.RewardType == RewardType.Game)
                    {
                        var game = JsonConvert.DeserializeObject<GameTimes>(rewardItem.RewardValue);
                        var lotteryRes = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam
                        {
                            BiID = long.Parse(game.GameID),
                            ChanceType = Lottery.Enum.ChanceType.Largess,
                            Count = Convert.ToInt32(game.Times),
                            MallID = request.MallID,
                            UserID = request.UID
                        });

                        rewardItem.Result = RewardResult.Success;
                        if (lotteryRes.Code != Lottery.Enum.Code.Success)
                        {
                            rewardItem.Result = RewardResult.Fail;
                            rewardItem.Message = lotteryRes.Message;
                        }
                    }
                    // 6.用户打标签
                    if (rewardItem.RewardType == RewardType.Tags)
                    {
                        var tags = JsonConvert.DeserializeObject<List<ComItem>>(rewardItem.RewardValue);
                        var memberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                        {
                            MallID = request.MallID,
                            Mobile = cardRes.Data.Mobile,
                            MemberTagIDList = tags.Select(e => e.ID).ToList()
                        });
                        rewardItem.Result = RewardResult.Success;
                        if (memberRes.Code != 1)
                        {
                            rewardItem.Result = RewardResult.Fail;
                            rewardItem.Message = memberRes.Message;
                        }
                    }
                }
                reward.RewardResult = RewardResult.Fail;
                var dealCount = reward.RewardList.Count(e => e.Result == RewardResult.Success);
                if (reward.RewardList.Count == dealCount)
                {
                    reward.RewardResult = RewardResult.Success;
                }
                else if (dealCount > 0)
                {
                    reward.RewardResult = RewardResult.PartSuccess;
                }
            }
            // 更新
            var filter = RewardRecordRepo.Filter.Where(e => e.ID == reward.ID);
            var updator = RewardRecordRepo.Update.Set(e => e.RewardList, reward.RewardList).Set(e => e.RewardResult, reward.RewardResult)
                            .Set(e => e.RewardTime, DateTime.Now);
            await rewardRecordRepo.FindOneAndUpdateAsync(filter, updator);
            return new ResponseModel { };
        }

        /// <summary>
        /// 记录record
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> RegSuccess(RegSuccessRequest request)
        {
            var registerReward = await registerRewardRepo.GetAsync(e => e.MallID == request.MallID && e.TypeID == request.LID
                && e.Status == Mall.Enum.Status.Normal && e.EndTime > DateTime.Now && e.StartTime <= DateTime.Now);
            if (registerReward == null)
            {
                return new ResponseModel {
                    Code = 0,
                    Message = "开卡奖励规则不存在"
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = userRes.Message
                };
            }
            if (await rewardRecordRepo.ExistsAsync(e => e.UID == request.UID && e.RewardResult != Enum.HGY.RewardResult.Fail))
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = $"用户{userRes.Data.UserName}（{userRes.Data.Mobile}）已享开卡奖励"
                };
            }
            var rewardRecord = new RewardRecord {
                MallID = request.MallID,
                Mobile = userRes.Data.Mobile,
                No = (DateTime.Now.ToString("yyyyMMdd") + await autoIncrementedRepo.GetSerialNoByMallID("RewardRecord", "No", request.MallID)),
                UserName = userRes.Data.UserName,
                CreateTime = DateTime.Now,
                RID = registerReward.ID,
                RName = registerReward.Name,
                TypeID = registerReward.TypeID,
                TypeName = registerReward.TypeName,
                UID = request.UID,
                RewardResult = Enum.HGY.RewardResult.NotReward,
            };
            // 奖励列表
            var rewardList = new List<RewardItem>();
            if (registerReward.IsInitCardType)
            {
                rewardList.Add(new RewardItem {
                    Result = RewardResult.Success,
                    Message = "",
                    RewardName = registerReward.MallcardType.Name,
                    RewardType = RewardType.CardLevel,
                    RewardValue = registerReward.MallcardType.Name
                });
            }
            if (registerReward.IsSendBonus)
            {
                rewardList.Add(new RewardItem
                {
                    Result = RewardResult.NotReward,
                    Message = "",
                    RewardName = "送积分",
                    RewardType = RewardType.Bonus,
                    RewardValue = registerReward.SendBonus.ToString()
                });
            }
            if (registerReward.IsSendCoupon)
            {

                rewardList.Add(new RewardItem
                {
                    Result = RewardResult.NotReward,
                    Message = "",
                    RewardName = "送券",
                    RewardType = RewardType.Coupon,
                    RewardValue = JsonConvert.SerializeObject(registerReward.SendCoupon)
                });
            }
            if (registerReward.IsSendGames)
            {

                rewardList.Add(new RewardItem
                {
                    Result = RewardResult.NotReward,
                    Message = "",
                    RewardName = "送游戏机会",
                    RewardType = RewardType.Game,
                    RewardValue = JsonConvert.SerializeObject(registerReward.SendGames)
                });
            }
            if (registerReward.IsHasTags)
            {

                rewardList.Add(new RewardItem
                {
                    Result = RewardResult.NotReward,
                    Message = "",
                    RewardName = "开卡打标签",
                    RewardType = RewardType.Tags,
                    RewardValue = JsonConvert.SerializeObject(registerReward.Tags)
                });
            }
            rewardRecord.RewardList = rewardList;
            rewardRecord = await rewardRecordRepo.FindOneAndUpdateAsync(e => e.UID == request.UID && e.RewardResult != Enum.HGY.RewardResult.Fail, rewardRecord, true);
            return new ResponseModel { };
        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel>> Register(RegisterRequest request)
        {
            // 渠道开卡规则已失效
            var ruleCk = await CheckReward(new RewardRuleRequest { 
                Mallid = request.MallID,
                LID = request.LID
            });
            if(ruleCk.Code != 1)
            {
                return new ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel> {
                    Code= 0,
                   Message = "渠道开卡规则已失效"
                };
            }
            long? MemberCardConfigID = null;
            var Data = new ClientUser.Service.ContractModel.UserLoginCModel();
            //验证短信验证码
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(new ClientUser.Service.ContractModel.VerSMSCodeRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                VCode = request.VCode,
                SMSType = SMSType.Register,
                OauthID = request.OauthID,
                SNSType = request.SNSType,
                Keyword = request.Keyword,
                Scene = Mall.Enum.MobileType.Register,
                GraphicType = 2,
                GraphicVCode = request.GraphicVCode,
            });
            if (verSMSCodeRes.Code != 1)
            {
                return new ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel>
                {
                    Code = 0,
                    Message = verSMSCodeRes.Message
                };
            }
            //查询卡等级
            var openCardTypeRes = await OpenCardType(new OpenCardTypeRequest
            {
                MallID = request.MallID,
                LID = request.LID
            });
            //
            if (openCardTypeRes.Code == 1)
            {
                MemberCardConfigID = openCardTypeRes.Data?.CardTypeID;
            }


            if (!string.IsNullOrEmpty(request.mcSetting))
            {
                request.mcSetting = request.mcSetting.Replace("IDNum", "Credentials");
            }
            //开卡
            ClientUser.Service.ContractModel.MallCardPostRequestV2 reqPMC = new ClientUser.Service.ContractModel.MallCardPostRequestV2()
            {
                //UserInfo = request.mcSetting,
                UserInfo = Mc.Web.Util.XSSHelper.XSSFilter(request.mcSetting),//Credentials
                MallCardPostCModel = new ClientUser.Service.ContractModel.MallCardPostCModel()
                {
                    ID = 0,
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID),
                    UnionID = request.UnionID,
                    Access_Token = request.Access_Token,
                    SNSType = request.SNSType,
                    Pwd = request.Pwd,
                    RefID = request.RefID,
                    DataSource = request.DataSource,
                    UID = request.UID,
                    IsChangeCard = request.IsChangeCard,
                    InvitedUID = request.InvitedUID,
                    IP = "",
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                    CardTypeID = MemberCardConfigID
                }
            };

            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);
            if (resUser.Code != 1)
            {
                return new ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel>
                {
                    Code = 0,
                    Message = resUser.Message
                };
            }
            Data.Token = resUser.Data.Token;
            Data.ProjectType = resUser.Data.ProjectType;
            Data.UID = resUser.Data.UID;
            Data.MallID = resUser.Data.MallID;
            Data.Mobile = resUser.Data.Mobile;
            //记录

            var RegRes = await RegSuccess(new RegSuccessRequest()
            {
                MallID = request.MallID,
                LID = request.LID,
                UID = resUser.Data.UID
            });
            return new ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel> {
                Data = Data,
                Message = RegRes.Message
            };
        }
        /// <summary>
        /// 人到场给客服经理发送通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SendMessageForVIPcustomerService(SendMessageRequest request)
        {
            try
            {
                #region 查询客户经理
                var res = await CMX.Service.Client.APIClient.GetInstance.GetCMManager(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.CMManagerRequest()
                {
                    UserID = request.UID,
                    MallID = request.MallID
                });
                if (res.Code != CMX.Service.Code.APICode.Success)
                {
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = res.Message
                    };
                }
                #endregion
                #region 获取会员信息
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    UserID = request.UID,
                    MallID = request.MallID,
                });
                if (cardRes.Code != 1)
                {
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = cardRes.Message
                    };
                }
                #endregion
                #region 获取用户信息
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    UID = request.UID,
                    MallID = request.MallID,
                });
                if (userRes.Code != 1)
                {
                    return new ResponseModel
                    {
                        Code = 0,
                        Message = userRes.Message
                    };
                }
                #endregion
                #region 发送通知
                Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                {
                    MallId = (int)request.MallID,
                    UserId = request.UID,
                    Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                    // 业务模块编号
                    BusinessModuleId = "CustomSMS",
                    // 节点编号
                    BusinessNodeId = "HumanPresenceSendMessage",
                    Parameters = new Dictionary<string, string>
                {
                    { "PresenceTime",request.Time.ToString("HH:mm")},
                    { "PresenceCardName",userRes.Data.UserName},
                    { "PresenceCardMobile",cardRes.Data.Mobile},
                    { "PresenceCardBonus",cardRes.Data.Bonus.ToString()}
                },
                });
                #endregion
                return new ResponseModel()
                {
                    Code = 1,
                    Message = JsonConvert.SerializeObject(res.Data)
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 花果园会员卡类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<HGYCardList>> HGYCrads(HGYCardLIstRequest request)
        {
            ResponseModel<HGYCardList> result = new ResponseModel<HGYCardList>()
            {
                Data = new HGYCardList()
            };
            var rspCards = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = request.mallId
            });
            var HGYCardName_en = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "HGYCardName_en",
                MallID = request.mallId
            });
            Dictionary<string, string> CardName_en = new Dictionary<string, string>();
            if (HGYCardName_en.Code == 1&& HGYCardName_en.Data!=null)
            {
                CardName_en = JsonConvert.DeserializeObject<Dictionary<string, string>>(HGYCardName_en.Data.ConfigValue);
            }

            if (rspCards.Code == 1 && rspCards.Data != null)
            {
                result.Data.list = rspCards.Data.Select(x => new HGYCardModel()
                {
                    CardImg = x.Photo,
                    CardName_cn = x.Title,
                    CardLevel = x.CardLevel,
                    id = x.ID,
                    Code = x.Code,
                    IsDefault = x.IsDefault,
                    CardName_en = CardName_en.ContainsKey(((int)x.CardLevel) + "") ? CardName_en[((int)x.CardLevel) + ""] : ""
                }).ToList();
            }
            else
            {
                result.Code = 0;
                result.Message = $"获取商场会员卡列表异常{rspCards?.Message}";
                return result;
            }
            return result;
        }

        public static async Task<ResponseModel<List<CardDetail>>> HGYCardDetail(HGYCradDetail hGYCradDetail)
        {
            try
            {
                var list = await hGYCustomMemberRightsRepo.GetListAsync(x => x.MallID == hGYCradDetail.MallId  && x.Status == Mall.Enum.Status.Normal);
                list = list.OrderByDescending(x=>x.Rank).Where(x => x.SubCategoryIDs.Values.Contains(hGYCradDetail.CardId)).ToList();
                ResponseModel<List<CardDetail>> result = new ResponseModel<List<CardDetail>>()
                {
                    Data = list.Select(x => new CardDetail()
                    {
                        Content = x.Content,
                        IsOuterLink = x.IsOuterLink,
                        OuterLinkUrl = x.OuterLinkUrl,
                        Title = x.Title,
                        TitleImage = x.TitleImage
                    }).ToList()
                };
                return result;
            }
            catch (Exception ex)
            {
                return new ResponseModel<List<CardDetail>>()
                {
                    Code = 0,
                    Message = $"获取卡权益异常{ex.Message}"
                };
            }
        } 

    }
}
