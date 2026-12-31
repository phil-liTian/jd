using Mc.Custom.ClientApp.Repository.GHHL;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.ClientUser.Service.ContractModel;
using Mc.MallCardHelper;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.Entity;
using MongoDB.Driver;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.Repository.XTD;
using Mc.Mall.Code;
using Mc.Custom.Code;
using Mallcoo.Core.Util;
using Mc.Custom.Entity.XTD;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Gift.ClientApp.Service.ContractModel;
using Newtonsoft.Json.Serialization;
using Mc.Custom.Util;
using System.Runtime.InteropServices;
using System.Diagnostics;
using MongoDB.Bson.Serialization.Conventions;
using System.Web.UI.WebControls;
using MongoDB.Driver.Linq;
using Mc.Custom.Enum.XTD;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.LD;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.Parking;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Enum.Parking;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.Client;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.MVip.Contract.Param;
using System.Web;

namespace Mc.Custom.ClientApp.Service
{
    public class XTDService
    {

        private static InvitingActivityRepo invitingActivityRepo => RepositoryContainer.Resolve<InvitingActivityRepo>();

        private static CeAirBonusRecordRepo ceAirBonusRecordRepo => RepositoryContainer.Resolve<CeAirBonusRecordRepo>();

        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static InvitingRecordRepo invitingRecordRepo => RepositoryContainer.Resolve<InvitingRecordRepo>();
        private static InvitingRewardLogRepo invitingRewardLogRepo => RepositoryContainer.Resolve<InvitingRewardLogRepo>();
        private static InvitingLogRepo invitingLogRepo => RepositoryContainer.Resolve<InvitingLogRepo>();

        private static OwnerCertificationRepo ownerCertificationRepo => RepositoryContainer.Resolve<OwnerCertificationRepo>();

        private static MallExtentionConfigRepo mallExtentionConfigRepo => RepositoryContainer.Resolve<MallExtentionConfigRepo>();

        private static BigScreenKeyRepo bigScreenKeyRepo => RepositoryContainer.Resolve<BigScreenKeyRepo>();

        private static WeixinMiniUserRepo weixinMiniUserRepo => RepositoryContainer.Resolve<WeixinMiniUserRepo>();

        private static XTDComponentsRepo xtdComponentsRepo => RepositoryContainer.Resolve<XTDComponentsRepo>();

        private static XTDGrouponConfigRepo xtdGrouponConfigRepo => RepositoryContainer.Resolve<XTDGrouponConfigRepo>();

        private static XTDMemberDayRepo xtdMemberDayRepo => RepositoryContainer.Resolve<XTDMemberDayRepo>();

        private static XTDAncillaryInfoSettingRepo xtdAncillaryInfoSettingRepo => RepositoryContainer.Resolve<XTDAncillaryInfoSettingRepo>();
        private static XTDAncillaryInfoRepo xtdAncillaryInfoRepo => RepositoryContainer.Resolve<XTDAncillaryInfoRepo>();

        #region 商户同步
        private static MLong_CustomRepostory<XTDShopSyncRecord> xtdShopSyncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDShopSyncRecord>>();
        private static MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();
        private static MLong_CustomRepostory<MallRelationShip> mallRelationShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<MallRelationShip>>();
        private static MLong_CustomRepostory<CommercialTypeShip> commercialTypeShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CommercialTypeShip>>();
        private static MLong_CustomRepostory<ShopFloorShip> shopFloorShipRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopFloorShip>>();
        private static MLong_CustomRepostory<CrmDataSyncLog> crmShopSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CrmDataSyncLog>>();
        private static MLong_CustomRepostory<XTDDevShopInfo> xtdDevShopInfoRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDDevShopInfo>>();

        #endregion
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        private static MLong_CustomRepostory<XTDParkExtend> xtdParkExtendRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDParkExtend>>();

        private static MLong_CustomRepostory<XTDGiftConfig> xtdGiftConfigRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDGiftConfig>>();

        /// <summary>
        /// 标准车位预约
        /// </summary>
        private static readonly Lazy<ParkingReservationService> parkingReservationService = new Lazy<ParkingReservationService>();

        #region 廿享卡会员
        private static MLong_CustomRepostory<XTDBankMember> xtdBankMemberRepositpry => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDBankMember>>();
        #endregion

        #region VIP预约车位
        private static MLong_CustomRepostory<XTDVIPParkingArea> xtdVIPParkingAreaRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDVIPParkingArea>>();

        private static MLong_CustomRepostory<XTDParkingReservationOrder> xtdParkingReservationOrderRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDParkingReservationOrder>>();
        #endregion

        #region 常量
        /// <summary>
        /// 大屏登录的Redis缓存Key开头
        /// </summary>
        const string BigScreenLoginKeyHead = "XTDBigScreen";
        #endregion

        #region 业主认证

        /// <summary>
        /// 业主是否认证
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> IsOwnerCertification(OwnerCertificationRequest request, long uid)
        {
            // 查询是否已认证
            if (await ownerCertificationRepo.ExistsAsync(e => e.MallID == request.MallID && e.UID == uid))
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 1,
                    Data = true
                };
            }
            return new ContractModel.ResponseModel<bool>
            {
                Code = 0,
            };
        }

        /// <summary>
        /// 业主认证
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> OwnerCertification(OwnerCertificationRequest request, long uid)
        {
            // 查询是否已认证
            if (await ownerCertificationRepo.ExistsAsync(e => e.MallID == request.MallID && e.UID == uid))
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "您已完成认证,无需重复认证"
                };
            }

            // 查询用户信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "未开通会员卡,请先开卡"
                };
            }
            if (cardRes.Data.Mobile != request.Mobile)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "手机号与登陆用户手机号不匹配!"
                };
            }

            var certifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any((request.MallID == 10232 ? 10764 : request.MallID), "OwnerCertification", new List<string> { request.Mobile })).ConfigureAwait(false);

            // 升级卡级别
            var flag = false;
            if (certifyRes.d.IsSuccess)
            {
                var configRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
                {
                    MallID = request.MallID
                });
                if (configRes.Code == 1)
                {
                    var maxLevel = configRes.Data.OrderByDescending(e => e.CardLevel).FirstOrDefault();
                    if (maxLevel != null)
                    {
                        var updator = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest
                        {
                            MallID = request.MallID,
                            UID = uid,
                            UpdateDic = new Dictionary<string, string> { { "MemberCardConfigID", maxLevel.ID.ToString() } }
                        });
                        if (updator.Code == 1)
                        {
                            flag = true;
                            await ownerCertificationRepo.InsertAsync(new Entity.OwnerCertification
                            {
                                MallID = request.MallID,
                                CreateTime = DateTime.Now,
                                Mobile = request.Mobile,
                                UID = uid
                            });
                        }
                    }
                }
                if (!flag)
                {
                    return new ContractModel.ResponseModel<bool>
                    {
                        Code = 0,
                        Message = "认证成功,升级会员卡失败!"
                    };
                }
            }

            return new ContractModel.ResponseModel<bool>
            {
                Code = 1,
                Data = certifyRes.d.IsSuccess
            };
        }


        public static async Task<ContractModel.ResponseModel<bool>> OwnerCertificationForImport(OwnerCertificationRequest request)
        {
            // 查询是否已认证
            if (await ownerCertificationRepo.ExistsAsync(e => e.MallID == request.MallID && e.Mobile == request.Mobile))
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "您已完成认证,无需重复认证"
                };
            }

            // 查询用户信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "未开通会员卡,请先开卡"
                };
            }

            //var certifyRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any((request.MallID == 10069 ? 10500 : request.MallID), "OwnerCertification", new List<string> { request.Mobile })).ConfigureAwait(false);

            // 升级卡级别
            var flag = false;
            var configRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var maxLevel = configRes.Data.OrderByDescending(e => e.CardLevel).FirstOrDefault();
                if (maxLevel != null)
                {
                    var updator = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest
                    {
                        MallID = request.MallID,
                        UID = cardRes.Data.UID,
                        UpdateDic = new Dictionary<string, string> { { "MemberCardConfigID", maxLevel.ID.ToString() } }
                    });
                    if (updator.Code == 1)
                    {
                        flag = true;
                        await ownerCertificationRepo.InsertAsync(new Entity.OwnerCertification
                        {
                            MallID = request.MallID,
                            CreateTime = DateTime.Now,
                            Mobile = request.Mobile,
                            UID = cardRes.Data.UID
                        });
                    }
                }
            }
            if (!flag)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "认证成功,升级会员卡失败!"
                };
            }

            return new ContractModel.ResponseModel<bool>
            {
                Code = 1,
                Data = flag
            };
        }

        #endregion

        #region 东航积分兑换
        /// <summary>
        /// 兑换东航积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> CeAirBonusExchange(CeAirBonusExchangeRequest request, long uid)
        {
            // 积分数校验
            if (request.Bonus % 12 != 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "积分数不正确,积分数必须为12的倍数"
                };
            }
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid,
                ISRealBonus = true
            });
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = uid
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "会员信息不存在或已冻结"
                };
            }
            if (user.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "用户信息不存在或已冻结"
                };
            }
            if (cardRes.Data.Bonus < request.Bonus)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "积分不能大于当前用户的总积分" + cardRes.Data.Bonus
                };
            }
            // 东航卡号校验
            if (string.IsNullOrEmpty(request.CeCardNo) || request.CeCardNo.Length != 12 || request.CeCardNo.Substring(0, 1) != "6" || "789".Contains(request.CeCardNo.Substring(1, 1)))
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "卡号不正确,请输入正确的卡号"
                };
            }

            // 生成东航万里行兑换码
            var exchangeNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("CeAirBonusRecord", "ExchangeNo", request.MallID);

            // 扣减积分
            var deRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = -request.Bonus,
                BonusAction = ClientUser.Enum.BonusAction.Gift_Redu,
                BonusTime = DateTime.Now,
                CreatorID = cardRes.Data.UID,
                Creator = user.Data.UserName,
                MallID = request.MallID,
                Reason = "兑换东航积分",
                UserID = uid,
                Cost = 0,
                Pwd = "",
                Other = "",
                RefID = exchangeNo
            });
            if (deRes.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = deRes.Message
                };
            }

            var ceAir = new CeAirBonusRecord
            {
                ExchangeNo = exchangeNo,
                MallID = request.MallID,
                CardID = cardRes.Data.RefID,
                CardNo = cardRes.Data.CardNo,
                Bonus = request.Bonus,
                UserName = user.Data.UserName,
                Mobile = cardRes.Data.Mobile,
                Status = Enum.CeAirBonusStatus.BonusReduced,
                ExchangeTime = DateTime.Now,
                CeAirBonus = request.Bonus / 12,
                UID = uid,
                CeCardNo = request.CeCardNo,
                Gender = "U"
            };
            if (user.Data.Gender_New.HasValue)
            {
                ceAir.Gender = (user.Data.Gender_New.Value == Mall.Enum.GenderType.Male ? "M" : "F");
            }
            await ceAirBonusRecordRepo.InsertAsync(ceAir);
            return new ContractModel.ResponseModel<string> { Data = exchangeNo };
        }

        /// <summary>
        /// 中国银行授权地址
        /// </summary>
        /// <param name="request"></param>
        /// <param name="env"></param>
        /// <returns></returns>
        public async static Task<ContractModel.ResponseModel<string>> GetBocAuthUrl(CommonRequest request, string env)
        {
            // 查询邀请人信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }

            // 获取token
            var authRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any((env != "2" ? 10500 : request.MallID), "BOCAuth", new List<string> { })).ConfigureAwait(false);
            if (authRes.d.IsSuccess)
            {
                var authArr = authRes.d.Response.Split(',');
                if (authArr.Length == 3)
                {
                    var auth_id = authArr[0];
                    var auth_x = authArr[1];
                    var auth_y = authArr[2];
                    var configList = await mallExtentionConfigRepo.GetListByMallID(request.MallID);
                    // 码表
                    var codeTb = configList.FirstOrDefault(e => e.ConfigKey == "XTD_BOC_Code_Table");
                    // 回调地址
                    var authUrl = configList.FirstOrDefault(e => e.ConfigKey == "XTD_BOC_Comm_Auth_Url");
                    if (cardRes.Data.CardTitle.Contains("白金卡"))
                    {
                        authUrl = configList.FirstOrDefault(e => e.ConfigKey == "XTD_BOC_Vip_Auth_Url");
                    }
                    if (codeTb != null && authUrl != null)
                    {
                        var token = new StringBuilder();
                        var codeTbVals = codeTb.ConfigValue.Trim(' ').Split(',');
                        for (var i = 0; i < auth_x.Length; i++)
                        {
                            var x = int.Parse(auth_x.Substring(i, 1));
                            var y = int.Parse(auth_y.Substring(i, 1));
                            var index = (x - 1) * 9 + y - 1;
                            token.Append(codeTbVals[index]);
                        }
                        var url = string.Format(authUrl.ConfigValue, auth_id, token.ToString());
                        return new ContractModel.ResponseModel<string>
                        {
                            Data = url
                        };
                    }
                }
            }
            return new ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = "参数有误，中国银行授权失败"
            };
        }
        #endregion

        #region 邀请 送奖励

        public static async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            var activity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (activity == null)
            {
                return new InvitingActivityResponse
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }
            if (request.InviteID.HasValue && activity.ID != request.InviteID.Value)
            {
                return new InvitingActivityResponse
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }
            return new InvitingActivityResponse
            {
                Data = Mc.Util.ModelConverter.ConvertObject<InvitingActivity, InvitingActivityModel>(activity)
            };
        }

        public static async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            var response = new InvitedHistoryResponse() { Data = new InvitedHistoryModel() };
            var activity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (activity == null)
            {
                return response;
            }
            response.Data.RewardCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == activity.ID && e.InviteUID == request.UID && e.IsReward);
            response.Data.InviteCount = activity.InvitingCount;
            response.Data.LimitCount = activity.RewardUpperLimit;
            var list = await invitingRecordRepo.ListAsync(request.MallID, request.UID, activity.ID, request.PageIndex, request.PageSize);
            if (list != null)
            {
                response.Data.List = list.Select(o => new InvitedHistoryItemModel()
                {
                    InviteNo = o.InviteNo,
                    Name = o.BeInviteName,
                    Mobile = $"{o.BeInviteMobile.Substring(0, 3)}****{o.BeInviteMobile.Substring(7)}",
                    DateTime = o.InviteTime.ToString("yyyy.MM.dd HH:mm:ss"),
                    RewardStatus = o.RewardStatus
                }).ToList();
            }
            return response;
        }

        public static async Task<InviteRewardResponse> GetInvitedReward(InvitingRecordRequest request)
        {
            var response = new InviteRewardResponse();
            var item = await invitingRecordRepo.GetAsync(request.MallID, request.UID, request.InviteNo);
            if (item != null)
            {
                response.Data = new InviteRewardModel()
                {
                    IsRewardBonus = item.IsRewardBonus,
                    IsRewardCoupon = item.IsRewardCoupon,
                    IsRewardGame = item.IsRewardGame,
                    RewardBonus = item.RewardBonus,
                };
                if (item.RewardCouponList != null)
                {
                    response.Data.RewardCouponList = item.RewardCouponList.Select(o => new ContractModel.XTD.RewardedCoupon()
                    {
                        Name = o.Name,
                        Count = o.Count,
                        CouponList = o.CouponList != null ? o.CouponList.Select(p => new ContractModel.XTD.Coupon()
                        {
                            ID = p.ID,
                            EnableTime = p.EnableTime.ToString("yyyy.MM.dd"),
                            ExpiredTime = p.ExpiredTime.ToString("yyyy.MM.dd")
                        }).ToList() : new List<ContractModel.XTD.Coupon>()
                    }).ToList();
                }
                if (item.RewardGameList != null)
                {
                    response.Data.RewardGameList = item.RewardGameList.Select(o => new ContractModel.XTD.RewardedGame()
                    {
                        ID = o.ID,
                        Name = o.Name,
                        Count = o.Count,
                        EnableTime = o.EnableTime.ToString("yyyy.MM.dd"),
                        ExpiredTime = o.ExpiredTime.ToString("yyyy.MM.dd")
                    }).ToList();
                }
            }
            return response;
        }


        /// <summary>  
        /// 邀请成功逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> InviteSuccess(InvitSuccessRequest request)
        {
            if (request.InvitedUID == 0)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "无邀请"
                };
            }
            // 邀请的用户已被邀请
            var inInvited = await invitingRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.BeInviteUID == request.UID);
            if (inInvited)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"用户{request.UID}手机号{request.Mobile}已存在邀请记录"
                };
            }

            // 当前的邀请活动
            var invitingActivity = await invitingActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
            if (invitingActivity == null)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "当前无有效的邀请活动",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "当前无有效的邀请活动"
                };
            }



            // 查询邀请人信息
            var inviteCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.InvitedUID
            });
            // 查询邀请人信息
            var inviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.InvitedUID
            });
            if (inviteCardRes.Code != 1 || inviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "邀请会员不存在," + inviteCardRes.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "邀请会员不存在," + inviteCardRes.Message
                };
            }

            //查询被邀请人信息
            var beInviteUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (beInviteUser.Code != 1)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = "被邀请用户不存在," + beInviteUser.Message,
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "被邀请用户不存在," + beInviteUser.Message
                };
            }

            // 新增或更新邀请记录
            var inviteRecord = new InvitingRecord
            {
                MallID = request.MallID,
                ActivityID = invitingActivity.ID,
                ActivityNo = invitingActivity.ActivityNo,
                ActivityName = invitingActivity.Name,
                BeInviteCardNo = request.CardNo,
                BeInviteMobile = request.Mobile,
                BeInviteName = beInviteUser.Data.NickName,//新天地使用昵称
                //BeInviteName = request.UserName, 用户名
                BeInviteUID = request.UID,
                InviteCardNo = inviteCardRes.Data.CardNo,
                InviteMobile = inviteCardRes.Data.Mobile,
                InviteName = inviteUser.Data.NickName,//新天地使用昵称
                //InviteName = inviteUser.Data.UserName,
                InviteTime = request.CreateTime,
                InviteUID = request.InvitedUID,
                RewardStatus = Enum.RewardStatus.NotReward,
                InviteNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("InvitingRecord", "InviteNo", request.MallID)
            };
            var filter = InvitingRecordRepo.Filter.Where(e => e.MallID == request.MallID && e.BeInviteUID == request.UID && e.InviteUID == request.InvitedUID);
            inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(filter, inviteRecord, true);

            // 已奖励次数
            var rewardedCount = await invitingRewardLogRepo.CountAsync(e => e.MallID == request.MallID && e.ActivityID == invitingActivity.ID && e.InviteUID == request.InvitedUID && e.IsReward);
            if (rewardedCount >= invitingActivity.RewardUpperLimit)
            {
                await invitingLogRepo.InsertAsync(new InvitingLog
                {
                    ActivityID = invitingActivity.ID,
                    ActivityName = invitingActivity.Name,
                    BeInviteUID = request.UID,
                    BeInviteMobile = request.Mobile,
                    CreateTime = DateTime.Now,
                    InviteUID = request.InvitedUID,
                    InviteTime = request.ApplyTime,
                    MallID = request.MallID,
                    Msg = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                });
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = $"已超过当前活动{invitingActivity.Name}奖励次数上线{invitingActivity.RewardUpperLimit}",
                };
            }


            // 当前未奖励记录
            var logfilter = InvitingRewardLogRepo.Filter.Where(e => e.MallID == request.MallID && e.InviteUID == request.InvitedUID && e.ActivityID == invitingActivity.ID && !e.IsReward && e.InviteCount < invitingActivity.InvitingCount);
            var logUpdator = Builders<InvitingRewardLog>.Update.Set(e => e.MallID, request.MallID).Set(e => e.ActivityID, invitingActivity.ID).Set(e => e.ActivityName, invitingActivity.Name)
                .Set(e => e.InviteUID, request.InvitedUID).Set(e => e.InviteMobile, inviteCardRes.Data.Mobile).Inc(e => e.InviteCount, 1)
                .Set(e => e.UpdateTime, DateTime.Now).Push(e => e.RecordIDList, inviteRecord.ID);
            var rewardLog = await invitingRewardLogRepo.FindOneAndUpdateAsync(logfilter, logUpdator, true);
            if (rewardLog.InviteCount == invitingActivity.InvitingCount)
            {
                // 派发奖励
                await SendReward(inviteRecord, invitingActivity, rewardLog);
            }
            return new ContractModel.ResponseModel<string> { };
        }

        public static async Task SendReward(InvitingRecord record, InvitingActivity activity, InvitingRewardLog irewardLog)
        {
            var rewardLogList = new List<RewardLog>();
            if (activity.IsRewardBonus)
            {
                rewardLogList.Add(await RewardBonus(record, activity));
            }
            if (activity.IsRewardCoupon)
            {
                rewardLogList.AddRange(await RewardCoupon(record, activity));
            }
            if (activity.IsRewardGame)
            {
                rewardLogList.AddRange(await RewardGames(record, activity));
            }
            if (rewardLogList.All(e => e.IsSuccess))
            {
                record.RewardStatus = Enum.RewardStatus.Success;
            }
            else if (rewardLogList.All(e => !e.IsSuccess))
            {
                record.RewardStatus = Enum.RewardStatus.Fail;
            }
            else
            {
                record.RewardStatus = Enum.RewardStatus.PartialSuccess;
            }
            irewardLog.IsReward = true;
            irewardLog.RewardLogList = rewardLogList;
            await invitingRewardLogRepo.UpdateOneAsync(e => e.ID == irewardLog.ID, irewardLog);
            await invitingRecordRepo.UpdateOneAsync(e => e.ID == record.ID, record);
        }

        /// <summary>
        /// 送积分
        /// </summary>
        /// <param name="record"></param>
        /// <param name="bonus"></param>
        /// <returns></returns>
        public static async Task<RewardLog> RewardBonus(InvitingRecord record, InvitingActivity activity)
        {
            var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
            {
                Bonus = activity.RewardBonus,
                BonusAction = ClientUser.Enum.BonusAction.Others,
                Reason = "邀请送积分",
                BonusTime = DateTime.Now,
                CreatorID = record.BeInviteUID,
                MallID = record.MallID,
                UserID = record.InviteUID,
                RefID = $"{record.ID}"
            });
            var rewardLog = new RewardLog
            {
                Count = activity.RewardBonus,
                Name = "积分",
                RewardType = Enum.RewardType.Bonus,
                IsSuccess = false
            };
            rewardLog.ErrorMsg = modifyRes.Message;
            if (modifyRes.Code == 1)
            {
                rewardLog.IsSuccess = true;
                record.IsRewardBonus = true;
                record.RewardBonus = activity.RewardBonus;
            }
            return rewardLog;
        }

        public static async Task<List<RewardLog>> RewardCoupon(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();
            var rewardedCouponList = new List<Entity.RewardedCoupon>();
            foreach (var couponRule in activity.CouponRuleList)
            {
                var ruleIndex = activity.CouponRuleList.IndexOf(couponRule);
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
                        CardNo = record.InviteCardNo,
                        Mobile = record.InviteMobile,
                        PICMID = couponRule.PutID,
                        UserID = record.InviteUID,
                        UserName = record.InviteName,
                        TraceID = record.ID.ToString() + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = record.InviteNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = record.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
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
                    await invitingActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<InvitingActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                rewardLogList.Add(rewardLog);
                rewardedCouponList.Add(rewardedCoupon);
            }
            record.IsRewardCoupon = true;
            record.RewardCouponList = rewardedCouponList;
            return rewardLogList;
        }

        public static async Task<List<RewardLog>> RewardGames(InvitingRecord record, InvitingActivity activity)
        {
            var rewardLogList = new List<RewardLog>();

            var rewardedGameList = new List<Entity.RewardedGame>();
            foreach (var game in activity.RewardGameList)
            {
                var rewardedGame = new Entity.RewardedGame
                {
                    ID = game.ID,
                    Name = game.Name,
                    Count = game.RewardCount,
                    EnableTime = game.EStartTime,
                    ExpiredTime = game.EEndTime
                };

                //抽奖服务(lottery.service.mallcoo.cn)已下线，该业务无 Fun 渠道号，加机会暂不可用
                var rewardLog = new RewardLog
                {
                    Count = game.RewardCount,
                    Name = game.Name,
                    RewardType = Enum.RewardType.Game,
                    IsSuccess = false,
                    ErrorMsg = "抽奖服务已下线"
                };
                rewardLogList.Add(rewardLog);
                rewardedGameList.Add(rewardedGame);
            }
            record.IsRewardGame = true;
            record.RewardGameList = rewardedGameList;
            return rewardLogList;
        }

        public static async Task<ContractModel.ResponseModel<string>> GetInvitedUserName(InvitedUserNameRequest request)
        {
            var result = new ContractModel.ResponseModel<string>()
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
                result.Data = inviteUser.Data.UserName;
            }
            else
            {
                result.Code = 0;
            }
            return result;
        }

        #endregion

        #region 获取会员标签
        /// <summary>
        /// 获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<XTDUserTagResponse> GetUserTags(CommonRequest request)
        {

            //var isgroup = request.ISRealBonus ? "1" : "0";
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetUserTags", new List<string> { request.MallID.ToString(), request.UID.ToString(), request.ISRealBonus.ToString() })).ConfigureAwait(false);

            if (member.m != 1 || !member.d.IsSuccess)
            {
                var message = member._e;
                if (member.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(member._e) ? member._e : member.d.ExceptionMessage;
                }
                return new XTDUserTagResponse { Code = (int)CodeEnum.Error, Message = message };

            }

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<XTDUserTag>(member.d.Response);

            if (bindResObj.status == 1)
            {
                return new XTDUserTagResponse { Code = 1, Data = bindResObj.tags, Message = bindResObj.msg };
            }

            return new XTDUserTagResponse { Code = bindResObj.status, Data = bindResObj.tags, Message = bindResObj.msg };


            //var response = new XTDUserTagResponse();

            //// 查询会员标签信息
            //var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new GetMemberTagByUserIDRequest
            //{
            //    MallID = request.MallID,
            //    UserID = request.UID
            //});

            //if (userRes.Code != 1)
            //{
            //    response.Code = userRes.Code;
            //    response.Message = userRes.Message;
            //    return response;
            //}

            //var Data = Mc.Util.ModelConverter.ConvertObject<List<Mc.ClientUser.Service.ContractModel.MemberTagCModel>, List<XTDUserTagModel>>(userRes.Data.MemberTagList);
            //response.Data = Data;

            //return response;


        }
        #endregion

        #region 消息订阅 - 开绑卡
        /// <summary>
        /// 消息订阅 - 开绑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MallCard.MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(ContractModel.MallCard.MQOpenOrBindingMallCardRequest request)
        {
            var result = new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { };

            #region 邀请
            var res = await InviteSuccess(new InvitSuccessRequest()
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
            });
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
        #endregion

        #region 大屏接口
        /// <summary>
        /// C端用户登录接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> XTDBigScreenLogin(XTDBigScreenLoginRequest request, long uid)
        {
            //使用Redis
            string redisCacheKey = $"XTDBigScreenLogin_{request.MallID}_{request.DeviceNo}";
            var cache = new BigScreenKey
            {
                UID = uid,
                MallID = request.MallID,
                DeviceNo = request.DeviceNo,
                CreateTime = DateTime.Now
            };
            await RedisServiceClient.CacheInstance.SetAsync(redisCacheKey, cache, new TimeSpan(0, 5, 0));
            return new ContractModel.ResponseModel
            {
                Code = 1,
                Message = "登陆成功"
            };

        }
        /// <summary>
        /// 大屏登录查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<XTDBigScreenLoginResponse> XTDBigScreenLoginQuery(XTDBigScreenLoginRequest request)
        {
            string redisCacheKey = $"XTDBigScreenLogin_{request.MallID}_{request.DeviceNo}";
            var BigScreenLogin = await RedisServiceClient.CacheInstance.GetAsync<BigScreenKey>(redisCacheKey);
            //var BigScreenLogin = await bigScreenKeyRepo.GetBigScreenKey(request.MallID, request.DeviceNo);
            XTDBigScreenUserModel xTDBigScreenUserModel = new XTDBigScreenUserModel();
            if (BigScreenLogin != null)
            {
                await RedisServiceClient.CacheInstance.RemoveAsync(redisCacheKey);
                var bigScreeUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                {
                    MallID = request.MallID,
                    UID = BigScreenLogin.UID
                });
                var openidRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(new GetUserSNSInfoRequest()
                {
                    MallID = request.MallID,
                    UserID = BigScreenLogin.UID,
                    SNSType = Mall.Enum.SNSType.WeiXin,
                });
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = BigScreenLogin.UID
                });
                if (bigScreeUser.Code == 1 && cardRes.Code == 1)
                {
                    xTDBigScreenUserModel.DeviceNo = request.DeviceNo;
                    xTDBigScreenUserModel.Avatar = bigScreeUser.Data.Avatar;
                    xTDBigScreenUserModel.CardNo = bigScreeUser.Data.ThirdCardNo;
                    xTDBigScreenUserModel.NickName = bigScreeUser.Data.NickName;
                    xTDBigScreenUserModel.CardLevel = cardRes.Data.CardLevel;
                    xTDBigScreenUserModel.MallCardName = cardRes.Data.CardTitle;
                    xTDBigScreenUserModel.MallCardTypeID = cardRes.Data.CardTypeID.Value;
                    xTDBigScreenUserModel.Mobile = bigScreeUser.Data.Mobile;
                    xTDBigScreenUserModel.OpenId = openidRes.Data.OpenID;
                    return new XTDBigScreenLoginResponse
                    {
                        Data = xTDBigScreenUserModel,
                        Code = 1,
                        //Message = "调用成功"
                    };
                }

            }
            return new XTDBigScreenLoginResponse
            {
                //Data = xTDBigScreenUserModel,
                Code = 0,
                Message = "无登录信息"
            };
        }




        #endregion

        #region 小程序和用户的对应关系
        /// <summary>
        /// 获取小程序用户的状态
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<long>> GetWeixinMiniUserState(XTDWeixinMiniUserStateRequest request)
        {
            ///获取user
            var user = await weixinMiniUserRepo.GetUser(request.AppId, request.OpenId);
            if (user == null)//没有授权过
            {
                return new ContractModel.ResponseModel<long>()
                {
                    Code = 1,
                    Data = 1//没有
                };
            }
            else if (user.UID > 0)//授权过
            {
                return new ContractModel.ResponseModel<long>()
                {
                    Code = 1,
                    Data = 2
                };
            }
            else
            {
                return new ContractModel.ResponseModel<long>()
                {
                    Code = -1,
                    Message = "数据错误"
                };
            }

        }
        /// <summary>
        /// 保存小程序用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> SetWeixinMiniUser(XTDWeixinMiniUserStateRequest request)
        {
            ///获取user
            var user = await weixinMiniUserRepo.GetUser(request.AppId, request.OpenId);
            if (user == null)//没有授权过
            {
                await weixinMiniUserRepo.Insert(new WeixinMiniUser()
                {
                    UID = request.UID,
                    AppId = request.AppId,
                    OpenId = request.OpenId,
                    CreateTime = DateTime.Now
                });
            }
            else
            {
                user.UID = request.UID;
                await weixinMiniUserRepo.UpdateUID(user);
            }
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 获取多个组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<XTDComponentsResponse> GetXTDComponentsList(XTDComponentsRequest request)
        {
            var setting = new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
            };
            var components = await xtdComponentsRepo.GetComponentsList(request.MallID, request.ComponentCodes);
            var result = new List<XTDComponentsModel>();
            foreach (var item in components)
            {
                if (item.ComponentCode == "新天地-小程序-首页-商户组件")
                {
                    if (!string.IsNullOrEmpty(item.ComponentContent))
                    {
                        var obj = JsonConvert.DeserializeObject<ShopComponent>(item.ComponentContent, setting);
                        var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>($"XTDShopData:{request.MallID}");

                        if (redisModel != null)
                        {
                            obj.ContentList = JsonConvert.DeserializeObject<object>(redisModel, setting);
                        }
                        item.ComponentContent = JsonConvert.SerializeObject(obj, setting);
                    }
                }
                else if (item.ComponentCode == "新天地-小程序-首页-秒杀组件")
                {
                    if (!string.IsNullOrEmpty(item.ComponentContent))
                    {

                        JObject jObj = JObject.Parse(item.ComponentContent);
                        jObj.Add(new JProperty("CurrentTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                        item.ComponentContent = JsonConvert.SerializeObject(JsonConvert.DeserializeObject<object>(jObj.ToString()));
                    }
                }
                result.Add(new XTDComponentsModel()
                {
                    ComponentCode = item.ComponentCode,
                    ComponentContent = item.ComponentContent
                });
            }
            return new XTDComponentsResponse()
            {

                Data = result,
            };
        }
        /// <summary>
        /// 获取单个组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<XTDComponentItemResponse> GetXTDComponents(XTDComponentsItemRequest request)
        {
            var setting = new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
            };
            var components = await xtdComponentsRepo.GetComponents(request.MallID, request.ComponentCode);
            if (components == null)
            {
                return new XTDComponentItemResponse()
                {
                    Code = 0,
                    Message = "没有配置该组件的内容"
                };
            }
            if (components.ComponentCode == "新天地-小程序-首页-商户组件")
            {
                if (!string.IsNullOrEmpty(components.ComponentContent))
                {
                    var obj = JsonConvert.DeserializeObject<ShopComponent>(components.ComponentContent, setting);
                    var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>($"XTDShopData:{request.MallID}");

                    if (redisModel != null)
                    {
                        obj.ContentList = JsonConvert.DeserializeObject<object>(redisModel, setting);
                    }
                    components.ComponentContent = JsonConvert.SerializeObject(obj, setting);
                }
            }
            else if (components.ComponentCode == "新天地-小程序-首页-秒杀组件")
            {
                if (!string.IsNullOrEmpty(components.ComponentContent))
                {
                    JObject jObj = JObject.Parse(components.ComponentContent);
                    jObj.Add(new JProperty("CurrentTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                    components.ComponentContent = JsonConvert.SerializeObject(JsonConvert.DeserializeObject<object>(jObj.ToString()));
                }

            }
            return new XTDComponentItemResponse()
            {
                Data = new XTDComponentsModel()
                {
                    ComponentCode = components.ComponentCode,
                    ComponentContent = components.ComponentContent,
                },
            };
        }
        /// <summary>
        /// 获取头组件的用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<HeaderComponentUserModel>> GetHeaderComponentUser(HeaderComponentUserRequest request)
        {
            var resutltData = new HeaderComponentUserModel();
            #region 获取用户信息
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });

            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                resutltData.Avatar = data.Avatar;
                resutltData.UserName = data.UserName;
                resutltData.NickName = data.NickName;
            }
            else
            {
                return new ContractModel.ResponseModel<HeaderComponentUserModel>()
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };
            }
            #endregion
            #region 获取会员信息
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus });
            if (mallCardRes.Code == 1)
            {
                var data = mallCardRes.Data;
                resutltData.CardTitle = data.CardTitle;
                resutltData.Bonus = data.Bonus;
            }
            else
            {
                return new ContractModel.ResponseModel<HeaderComponentUserModel>()
                {
                    Code = mallCardRes.Code,
                    Message = mallCardRes.Message
                };
            }
            #endregion
            #region 获取优惠券数量
            var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponCountAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListBaseParam() { MallID = request.MallID, UserID = request.UID, SearchType = 1 });
            if (couponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                resutltData.CouponCount = couponResult.Data;
            }
            #endregion

            return new ContractModel.ResponseModel<HeaderComponentUserModel>()
            {
                Data = resutltData
            };
        }


        #endregion

        #region 团购配置
        /// <summary>
        /// 获取团购配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GrouponConfigResponse> GetGrouponConfig(GrouponConfigRequest request)
        {
            var tuans = new List<TuanResultModel>();
            var config = await xtdGrouponConfigRepo.GetConfig(request.MallID);
            if (config == null)
            {
                return new GrouponConfigResponse()
                {
                    Code = 0,
                    Message = "没有可用的配置"

                };
            }
            if (config.FlashSale == null)
            {
                config.FlashSale = new FlashSale() { };
            }
            if (config.FlashSale.TuanIDs != null && config.FlashSale.TuanIDs.Count > 0)
            {
                var res = await Tuan.Service.Client.APIClient.GetInstance.GetTuanListByIdsAsync(new Tuan.API.ContractModel.TuanList.GetTuanListByIdsRequest()
                {
                    TuanIDList = config.FlashSale.TuanIDs,
                    ShowLimit = true,
                    Status = Mc.Mall.Enum.Status.Normal,
                    ShelfStatusType = Mc.Tuan.Enum.ShelfStatusType.ShelfOn
                });
                if (res.Code == 1 && res.Data.Tuans != null && res.Data.Tuans.Count > 0)
                {
                    tuans = res.Data.Tuans;
                    tuans = tuans.OrderBy(e =>
                    {
                        var index = 0;
                        index = Array.IndexOf(config.FlashSale.TuanIDs.ToArray(), e.ID);
                        if (index != -1) { return index; }
                        else
                        {
                            return int.MaxValue;
                        }

                    }).ToList();
                }
            }
            var data = new GrouponConfig()
            {
                Title = config.Title,
                CommonTuanShowType = config.CommonTuanShowType,
                GroupTuanShowType = config.GroupTuanShowType,
                FlashSale = new FlashSaleModel()
                {
                    FlashTuanShowType = config.FlashSale.FlashTuanShowType,
                    Tuans = tuans
                },
                IsOpenDaySeckill = config.IsOpenDaySeckill

            };


            return new GrouponConfigResponse()
            {
                Data = data
            };
        }
        #endregion

        #region 新天地会员日配置
        /// <summary>
        /// 获取新天地VIP会员日前端数据接口初版
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetXTDMemberDayResponse> GetGetXTDMemberDayByMallID(GetXTDMemberDayRequest request)
        {
            GetXTDMemberDayResponse response = new GetXTDMemberDayResponse();
            if (request == null || request.MallID <= 0)
            {
                return new GetXTDMemberDayResponse() { Code = 0, Message = "请求参数不能为空" };
            }
            XTDMemberDay xtdMemberDay = await xtdMemberDayRepo.GetXTDMemberDay(request.MallID);
            if (xtdMemberDay == null) { return new GetXTDMemberDayResponse() { Code = 0, Message = "未查询到数据" }; }
            //if (xtdMemberDay.StartTime > DateTime.Now) { return new GetXTDMemberDayResponse() { Code = 0, Message = "活动未开始" }; }
            //if (xtdMemberDay.EndTime< DateTime.Now ) { return new GetXTDMemberDayResponse() { Code = 0, Message = "活动已结束" }; }
            response.Data = Mc.Util.ModelConverter.ConvertObject<XTDMemberDay, XTDMemberDayModel>(xtdMemberDay);
            response.Data.CurrentTime = DateTime.Now;
            List<long> giftidAllLst = new List<long>();
            List<long> seckillGiftIdList = new List<long>();
            List<long> superBrandGiftIdList = new List<long>();
            List<long> excellentValueIdList = new List<long>();
            //获取所有礼品ID集合
            GetAllGiftIDList(xtdMemberDay, giftidAllLst, ref seckillGiftIdList, ref superBrandGiftIdList, ref excellentValueIdList);
            GiftInfoListByGiftInfoIdLstResponse giftInfoListByGiftInfoIdLstResponse = await Mc.Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(new GiftInfoListByGiftInfoIdLstRequest()
            {
                MallID = request.MallID,
                GiftInfoIdLst = giftidAllLst.Distinct().ToList()
            });
            //匹配对应礼品信息
            if (giftInfoListByGiftInfoIdLstResponse != null && giftInfoListByGiftInfoIdLstResponse.Data != null)
            {
                if (seckillGiftIdList.Count > 0) { ConvertGifts(giftInfoListByGiftInfoIdLstResponse, response, seckillGiftIdList, "seckillGift", xtdMemberDay); }
                if (superBrandGiftIdList.Count > 0) { ConvertGifts(giftInfoListByGiftInfoIdLstResponse, response, superBrandGiftIdList, "superBrandGift", xtdMemberDay); }
                if (excellentValueIdList.Count > 0) { ConvertGifts(giftInfoListByGiftInfoIdLstResponse, response, excellentValueIdList, "excellentValue", xtdMemberDay); }
            }
            return response;
        }

        private static void GetAllGiftIDList(XTDMemberDay xtdMemberDay, List<long> giftidAllLst, ref List<long> seckillGiftIdList, ref List<long> superBrandGiftIdList, ref List<long> excellentValueIdList)
        {
            //查询积分秒杀商品信息
            if (xtdMemberDay.SeckillGift != null)
            {
                if (xtdMemberDay.SeckillGift.Gifts != null && xtdMemberDay.SeckillGift.Gifts.Count > 0)
                {
                    seckillGiftIdList = xtdMemberDay.SeckillGift.Gifts.Select(o => o.ID).ToList();
                    giftidAllLst.AddRange(seckillGiftIdList);
                }
            }
            //查询超级品牌商品信息
            if (xtdMemberDay.SuperBrand != null)
            {
                if (xtdMemberDay.SuperBrand.Brands != null && xtdMemberDay.SuperBrand.Brands.Count >= 0)
                {
                    foreach (var item in xtdMemberDay.SuperBrand.Brands)
                    {
                        if (item.Gifts != null && item.Gifts.Count > 0)
                        {
                            superBrandGiftIdList.AddRange(item.Gifts.Select(o => o.ID).ToList());
                            giftidAllLst.AddRange(superBrandGiftIdList);
                        }
                    }
                }
            }
            //查询兑换日商品信息
            if (xtdMemberDay.ExcellentValue != null)
            {
                if (xtdMemberDay.ExcellentValue.Gifts != null && xtdMemberDay.ExcellentValue.Gifts.Count > 0)
                {
                    excellentValueIdList = xtdMemberDay.ExcellentValue.Gifts.Select(o => o.ID).ToList();
                    giftidAllLst.AddRange(excellentValueIdList);
                }
            }
        }

        private static void ConvertGifts(GiftInfoListByGiftInfoIdLstResponse giftInfoListByGiftInfoIdLstResponse, GetXTDMemberDayResponse response, List<long> list, string type, XTDMemberDay xtdMemberDay)
        {
            if (list.Count <= 0) { return; }
            var lst = giftInfoListByGiftInfoIdLstResponse.Data.Where(o => list.Contains(o.ID));
            if (lst != null && lst.Count() > 0)
            {
                if (type == "seckillGift")
                {
                    if (response.Data.SeckillGift == null) { return; }
                    if (response.Data.SeckillGift.Gifts == null || response.Data.SeckillGift.Gifts.Count <= 0) { return; }
                    foreach (var seckillgift in response.Data.SeckillGift.Gifts)
                    {
                        var gift = lst.FirstOrDefault(o => o.ID == seckillgift.ID);
                        if (gift == null) { continue; }
                        seckillgift.MarketPrice = gift.MarketPrice;
                        seckillgift.Bonus = gift.Bonus;
                        seckillgift.ExchangeStartTime = gift.ExchangeStartTime;
                        seckillgift.ExchangeEndTime = gift.ExchangeEndTime;
                        seckillgift.Name = gift.Name;
                        seckillgift.StockCount = gift.StockCount;
                        seckillgift.Photo = gift.IsHaveThumbnail ? gift.Thumbnail : gift.Photo;
                    }
                }
                if (type == "superBrandGift")
                {
                    if (response.Data.SuperBrand == null) { return; }
                    if (response.Data.SuperBrand.Brands == null || response.Data.SuperBrand.Brands.Count <= 0) { return; }
                    foreach (var item in response.Data.SuperBrand.Brands)
                    {
                        if (item == null) { continue; }
                        foreach (var giftInfo in lst)
                        {
                            var gift = item.Gifts.FirstOrDefault(o => o.ID == giftInfo.ID);
                            if (gift == null) { continue; }
                            gift.MarketPrice = giftInfo.MarketPrice;
                            gift.Bonus = giftInfo.Bonus;
                            gift.ExchangeStartTime = giftInfo.ExchangeStartTime;
                            gift.ExchangeEndTime = giftInfo.ExchangeEndTime;
                            gift.Name = giftInfo.Name;
                            gift.StockCount = giftInfo.StockCount;
                            gift.Photo = giftInfo.IsHaveThumbnail ? giftInfo.Thumbnail : giftInfo.Photo;
                        }
                    }
                }
                if (type == "excellentValue")
                {
                    if (response.Data.ExcellentValue == null) { return; }
                    if (response.Data.ExcellentValue.Gifts == null || response.Data.ExcellentValue.Gifts.Count <= 0) { return; }
                    foreach (var excellentValuegift in response.Data.ExcellentValue.Gifts)
                    {
                        var gift = lst.FirstOrDefault(o => o.ID == excellentValuegift.ID);
                        if (gift == null) { continue; }
                        excellentValuegift.MarketPrice = gift.MarketPrice;
                        excellentValuegift.Bonus = gift.Bonus;
                        excellentValuegift.ExchangeStartTime = gift.ExchangeStartTime;
                        excellentValuegift.ExchangeEndTime = gift.ExchangeEndTime;
                        excellentValuegift.Name = gift.Name;
                        excellentValuegift.StockCount = gift.StockCount;
                        excellentValuegift.Photo = gift.IsHaveThumbnail ? gift.Thumbnail : gift.Photo;
                    }
                }
            }
        }
        /// <summary>
        ///  获取新天地VIP会员日的页面配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<XTDMemberDayResponse> GetMemberDayPage(XTDMemberDayRequest request)
        {
            if (request == null || request.MallID <= 0)
            {
                return new XTDMemberDayResponse() { Code = 0, Message = "参数错误" };
            }
            var xtdMemberDay = await xtdMemberDayRepo.GetXTDMemberDay(request.MallID);
            if (xtdMemberDay == null) { return new XTDMemberDayResponse() { Code = 0, Message = "未查询到数据" }; }
            var pageContentList = xtdMemberDay.PageContent;
            var pageContentStr = string.Empty;
            #region  查询礼品
            var IdList = new List<long>();
            pageContentStr = "[";
            foreach (var item in pageContentList)
            {
                pageContentStr = $"{pageContentStr}{{\"key\":\"{item.Key.GetValue()}\",\"Content\":{item.Content}}},";
                IdList.AddRange(GetGiftIDList(item.Key, item.Content));
            }
            pageContentStr = pageContentStr.TrimEnd(',');
            pageContentStr = $"{pageContentStr}]";
            if (IdList.Count > 0)
            {
                var giftRes = await Mc.Gift.Client.APIClient.GetInstance.GetGiftInfosByGiftInfoIdLst(new GiftInfoListByGiftInfoIdLstRequest()
                {
                    MallID = request.MallID,
                    GiftInfoIdLst = IdList
                });
                if (giftRes.Code == 1 && giftRes.Data != null && giftRes.Data.Count > 0)
                {
                    pageContentStr = "[";
                    foreach (var item in pageContentList)
                    {
                        pageContentStr = $"{pageContentStr}{{\"key\":\"{item.Key.GetValue()}\",\"Content\":{HandleGifts(item.Key, item.Content, giftRes.Data)}}},";
                    };
                    pageContentStr = pageContentStr.TrimEnd(',');
                    pageContentStr = $"{pageContentStr}]";
                }
            }
            var result = new XTDMemberDayPageModel()
            {
                Name = xtdMemberDay.Name,
                Status = xtdMemberDay.Status,
                Title = xtdMemberDay.Title,
                HeadPicture = xtdMemberDay.HeadPicture,
                StartTime = xtdMemberDay.StartTime,
                EndTime = xtdMemberDay.EndTime,
                TemplateCode = xtdMemberDay.TemplateCode,
                PageContent = pageContentStr
            };
            return new XTDMemberDayResponse() { Data = result };
            #endregion
        }
        /// <summary>
        /// 获取IDList
        /// </summary>
        /// <returns></returns>
        private static List<long> GetGiftIDList(MemberDayModule Key, string obj)
        {
            var idList = new List<long>();
            if (string.IsNullOrEmpty(obj))
            {
                return idList;
            }
            switch (Key)
            {
                case MemberDayModule.SeckillGift:
                    var seckillGift = JsonConvert.DeserializeObject<ContractModel.XTD.SeckillGift>(obj);
                    if (seckillGift.Gifts != null)
                    {
                        foreach (var giftItem in seckillGift.Gifts)
                        {
                            idList.Add(giftItem.ID);
                        }
                    }
                    break;
                case MemberDayModule.SuperBrand:
                    var superBrand = JsonConvert.DeserializeObject<ContractModel.XTD.SuperBrand>(obj);
                    if (superBrand.Brands != null)
                    {
                        foreach (var brandItem in superBrand.Brands)
                        {
                            if (brandItem.Gifts != null)
                            {
                                foreach (var giftItem in brandItem.Gifts)
                                {
                                    idList.Add(giftItem.ID);
                                }
                            }
                        }
                    }
                    break;
                case MemberDayModule.ExcellentValue:
                    var excellentValue = JsonConvert.DeserializeObject<ContractModel.XTD.ExcellentValue>(obj);
                    if (excellentValue.Gifts != null)
                    {
                        foreach (var giftItem in excellentValue.Gifts)
                        {
                            idList.Add(giftItem.ID);
                        }
                    }
                    break;
                case MemberDayModule.GraphicTemplate:
                    break;
                default:
                    break;
            }
            return idList;
        }
        /// <summary>
        /// 处理礼品数据
        /// </summary>
        private static string HandleGifts(MemberDayModule Key, string obj, List<GiftInfoModel> gifts)
        {
            var content = "";
            if (string.IsNullOrEmpty(obj))
            {
                return content;
            }
            switch (Key)
            {
                case MemberDayModule.SeckillGift:
                    var seckillGift = JsonConvert.DeserializeObject<ContractModel.XTD.SeckillGift>(obj);
                    if (seckillGift.Gifts != null)
                    {
                        foreach (var giftItem in seckillGift.Gifts)
                        {
                            ConvertGift(giftItem, gifts);
                        }
                    }
                    content = JsonConvert.SerializeObject(seckillGift);
                    break;
                case MemberDayModule.SuperBrand:
                    var superBrand = JsonConvert.DeserializeObject<ContractModel.XTD.SuperBrand>(obj);
                    if (superBrand.Brands != null)
                    {
                        foreach (var brandItem in superBrand.Brands)
                        {
                            if (brandItem.Gifts != null)
                            {
                                foreach (var giftItem in brandItem.Gifts)
                                {
                                    ConvertGift(giftItem, gifts);
                                }
                            }
                        }
                    }
                    content = JsonConvert.SerializeObject(superBrand);
                    break;
                case MemberDayModule.ExcellentValue:
                    var excellentValue = JsonConvert.DeserializeObject<ContractModel.XTD.ExcellentValue>(obj);
                    if (excellentValue.Gifts != null)
                    {
                        foreach (var giftItem in excellentValue.Gifts)
                        {
                            ConvertGift(giftItem, gifts);
                        }
                    }
                    content = JsonConvert.SerializeObject(excellentValue);
                    break;
                case MemberDayModule.GraphicTemplate:
                    content = obj;
                    break;
                default:
                    content = obj;
                    break;
            }
            return content;
        }
        /// <summary>
        ///处理礼品
        /// </summary>
        private static void ConvertGift(ContractModel.XTD.GiftItem giftItem, List<GiftInfoModel> gifts)
        {
            var gift = gifts.FirstOrDefault(o => o.ID == giftItem.ID);
            if (gift == null) { return; }
            giftItem.MarketPrice = gift.MarketPrice;
            giftItem.Bonus = gift.Bonus;
            giftItem.ExchangeStartTime = gift.ExchangeStartTime;
            giftItem.ExchangeEndTime = gift.ExchangeEndTime;
            giftItem.Name = gift.Name;
            giftItem.StockCount = gift.StockCount;
            giftItem.Photo = gift.IsHaveThumbnail ? gift.Thumbnail : gift.Photo;
            giftItem.PayType = gift.PayType == 0 ? gift.PayType : (gift.Bonus == 0 ? 2 : 1);
            giftItem.PayMoney = gift.PayMoney;
        }
        /// <summary>
        /// 调整旧的会员日配置
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> UpdateMemberDayConfig()
        {
            ///获取所有的list
            var list = await xtdMemberDayRepo.GetListAsync();
            foreach (var item in list)
            {
                var pageContentList = new List<PageContentItem>();
                if (item.SeckillGift != null) //精选秒杀
                {
                    pageContentList.Add(new PageContentItem()
                    {
                        Key = MemberDayModule.SeckillGift,
                        Content = JsonConvert.SerializeObject(item.SeckillGift)
                    });
                }
                if (item.SuperBrand != null)
                {//超级品牌日
                    pageContentList.Add(new PageContentItem()
                    {
                        Key = MemberDayModule.SuperBrand,
                        Content = JsonConvert.SerializeObject(item.SuperBrand)
                    });
                }
                if (item.ExcellentValue != null)//超值兑换
                {
                    pageContentList.Add(new PageContentItem()
                    {
                        Key = MemberDayModule.ExcellentValue,
                        Content = JsonConvert.SerializeObject(item.ExcellentValue)
                    });
                }
                if (item.Recommendeds != null)
                {//单图文模板
                    foreach (var recommendedItem in item.Recommendeds)
                    {
                        pageContentList.Add(new PageContentItem()
                        {
                            Key = MemberDayModule.GraphicTemplate,
                            Content = JsonConvert.SerializeObject(recommendedItem)
                        });
                    }
                }
                if (pageContentList.Count > 0 && item.PageContent != null)
                {
                    await xtdMemberDayRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, Builders<XTDMemberDay>.Update.Set(x => x.PageContent, pageContentList));
                }
            }
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 添加会员日的模板
        /// 此接口内部使用
        /// 有就更新，没有就添加
        /// </summary>
        public static async Task<ContractModel.ResponseModel> AddVIPConfigTemplate(AddVIPConfigTemplateRequest request)
        {
            var config = await xtdComponentsRepo.GetAsync(x => x.MallID == request.MallID && x.ComponentCode == request.Code);
            if (config == null)
            {
                await xtdComponentsRepo.InsertAsync(new XTDComponents()
                {
                    ComponentCode = request.Code,
                    ComponentContent = request.Value,
                    MallID = request.MallID,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                });
            }
            else
            {

                await xtdComponentsRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.ComponentCode == request.Code, update: XTDComponentsRepo.Update.Set(x => x.ComponentContent, request.Value).Set(x => x.UpdateTime, DateTime.Now));
            }
            return new ContractModel.ResponseModel() { };
        }
        #endregion

        #region 新天地信息收集
        /// <summary>
        /// 获取资料信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<AncillaryInfoListResponse> GetAncillaryInfoList(AncillaryInfoListRequest request)
        {
            if (request.SID <= 0)
            {
                return new AncillaryInfoListResponse
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }

            var settting = await xtdAncillaryInfoSettingRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.SID);
            if (settting == null)
            {
                return new AncillaryInfoListResponse
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            var sidList = new List<long>() {
                request.SID,
            };
            var settingList = new List<XTDAncillaryInfoSetting>() {
                settting
            };
            if (settting.Type == AncillaryInfoType.Pets) //宠物管理   应该加载所有的宠物
            {
                settingList = await xtdAncillaryInfoSettingRepo.GetListAsync(x => x.MallID == request.MallID && x.Type == AncillaryInfoType.Pets);
                sidList = settingList.Select(x => x.ID).ToList();
            }
            var infos = await xtdAncillaryInfoRepo.GetListAsync(x => x.MallID == request.MallID && sidList.Contains(x.SettingID) && x.UID == request.UID && x.IsDel == false);
            long limitCount = settingList.Sum(x => x.LimitCount);
            if (infos == null || infos.Count <= 0)
            {
                return new AncillaryInfoListResponse
                {
                    Code = 1,
                    Data = new AncillaryInfoModel()
                    {
                        AncillaryInfos = new List<AncillaryInfoItemModel>(),
                        IsWrite = false,
                        Title = settting.Title,
                        LimitCount = limitCount
                    }
                };
            }
            var result = new AncillaryInfoModel()
            {
                AncillaryInfos = new List<AncillaryInfoItemModel>(),
                IsWrite = true,
                Title = settting.Title,
                LimitCount = limitCount
            };
            foreach (var item in infos)
            {
                var infoFields = new AncillaryInfoItemModel()
                {
                    ID = item.ID,
                    SID = item.SettingID,
                    AncillaryFields = new List<InfoFieldsItem>(),
                };
                var selectSetting = settingList.FirstOrDefault(x => x.ID == item.SettingID);
                if (selectSetting.InfoFieldsSetting != null)
                {
                    foreach (var settingItem in selectSetting.InfoFieldsSetting)
                    {
                        var infoFieldsItem = new InfoFieldsItem()
                        {
                            Name = settingItem.Name,
                            ShowName = settingItem.ShowName,
                            Type = settingItem.Type,
                        };
                        switch (settingItem.Type)
                        {
                            case Enum.XTD.InfoFieldsType.Text:
                                infoFieldsItem.Value = GetModelValue(settingItem.Name, item);
                                break;
                            case Enum.XTD.InfoFieldsType.Dropdownbox:
                                var options = GetOptions(settingItem.Options);
                                var value = GetModelValue(settingItem.Name, item);
                                foreach (var select in options)
                                {
                                    if (value == select.ID)
                                    {
                                        infoFieldsItem.Value = select.Name;
                                    }
                                }
                                break;
                            case Enum.XTD.InfoFieldsType.Datepicker:
                                infoFieldsItem.Value = GetModelValue(settingItem.Name, item);
                                break;
                            case Enum.XTD.InfoFieldsType.Image:
                                infoFieldsItem.Value = GetModelValue(settingItem.Name, item);
                                break;
                            case Enum.XTD.InfoFieldsType.Number:
                                infoFieldsItem.Value = GetModelValue(settingItem.Name, item);
                                break;
                            default:
                                break;
                        }
                        infoFields.AncillaryFields.Add(infoFieldsItem);
                    }
                }
                result.AncillaryInfos.Add(infoFields);
            }
            return new AncillaryInfoListResponse()
            {

                Code = 1,
                Data = result
            };
        }
        /// <summary>
        /// 编辑资料信息
        /// </summary>
        /// <returns></returns>
        public static async Task<EditAncillaryInfoResponse> EditAncillaryInfo(EditAncillaryInfoRequest request)
        {

            if (request.SID <= 0)
            {
                return new EditAncillaryInfoResponse
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }
            XTDAncillaryInfo info = null;
            var settting = await xtdAncillaryInfoSettingRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.SID);
            if (settting == null)
            {
                return new EditAncillaryInfoResponse
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            if (request.InfoID > 0)
            {
                info = await xtdAncillaryInfoRepo.GetAsync(x => x.MallID == request.MallID && x.SettingID == request.SID && x.ID == request.InfoID && x.UID == request.UID && x.IsDel == false);

                if (info == null)
                {
                    return new EditAncillaryInfoResponse
                    {
                        Code = 0,
                        Message = "信息不存在"
                    };
                }
            }
            var PetType = new List<PetTypeModel>();

            if (settting.Type == AncillaryInfoType.Pets) //宠物管理   应该加载所有的宠物
            {
                var settingList = await xtdAncillaryInfoSettingRepo.GetListAsync(XTDAncillaryInfoSettingRepo.Filter.Where(x => x.MallID == request.MallID && x.Type == AncillaryInfoType.Pets), null, XTDAncillaryInfoSettingRepo.Sort.Descending(x => x.CreateTime));
                var sidList = settingList.Select(x => x.ID).ToList();
                var infos = await xtdAncillaryInfoRepo.GetListAsync(x => x.MallID == request.MallID && sidList.Contains(x.SettingID) && x.UID == request.UID && x.IsDel == false);
                List<Tuple<long, long>> group = infos.GroupBy(x => x.SettingID).Select(x => new Tuple<long, long>(x.Key, x.Count())).ToList();
                foreach (var item in settingList)
                {
                    var groupItem = group.FirstOrDefault(x => x.Item1 == item.ID);
                    if (groupItem == null || groupItem.Item2 < item.LimitCount || item.LimitCount == 0 || request.InfoID > 0)
                    {
                        PetType.Add(new PetTypeModel()
                        {
                            ID = item.ID,
                            Name = item.PetType
                        });
                    }
                }
                if (request.InfoID <= 0)
                {
                    var isDefaultSettting = settingList.FirstOrDefault(x => x.IsDefault);
                    if (isDefaultSettting != null)
                    {
                        settting = isDefaultSettting;
                    }
                }
            }
            //返回配置
            var result = new EditAncillaryInfoModel()
            {
                Title = settting.Title,
                MainTitle = settting.MainTitle,
                SubTitle = settting.SubTitle,
                InfoID = request.InfoID,
                SID = settting.ID,
                PetType = PetType,
                Type = settting.Type,
                InfoFieldsSettings = new List<ContractModel.XTD.InfoFieldsSettingItem>() { }
            };
            if (settting.InfoFieldsSetting != null)
            {
                foreach (var settingItem in settting.InfoFieldsSetting)
                {
                    var infoFieldsItem = new InfoFieldsSettingItem()
                    {
                        Name = settingItem.Name,
                        Type = settingItem.Type,
                        ShowName = settingItem.ShowName,
                        PlaceHolder = settingItem.PlaceHolder,
                        IsModify = settingItem.IsModify,
                        IsMust = settingItem.IsMust,
                        Options = GetOptions(settingItem.Options),
                        IsDefaultValue = settingItem.IsDefaultValue,
                        DefaultValue = settingItem.DefaultValue,
                        MinLength = settingItem.MinLength,
                        MaxLength = settingItem.MaxLength,
                        Value = GetModelValue(settingItem.Name, info)
                    };
                    result.InfoFieldsSettings.Add(infoFieldsItem);

                }
            }
            return new EditAncillaryInfoResponse()
            {

                Code = 1,
                Data = result
            };
        }
        /// <summary>
        /// 提交信息
        /// </summary>
        /// <typeparam name="RequestModel"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<long>> SubmitAncillaryInfo(SubmitInfoRequest request)
        {
            if (request.SID <= 0)
            {
                return new ContractModel.ResponseModel<long>
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (userResponse.Code != 1)
            {
                return new ContractModel.ResponseModel<long>
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };
            }
            var settting = await xtdAncillaryInfoSettingRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.SID);
            if (settting == null)
            {
                return new ContractModel.ResponseModel<long>
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            //编辑
            if (request.ID > 0)
            {
                var info = await xtdAncillaryInfoRepo.GetAsync(x => x.MallID == request.MallID && x.SettingID == request.SID && x.ID == request.ID && x.UID == request.UID && x.IsDel == false);

                if (info == null)
                {
                    return new ContractModel.ResponseModel<long>
                    {
                        Code = 0,
                        Message = "信息不存在"
                    };
                }
                var update = Builders<XTDAncillaryInfo>.Update.Set(x => x.UpdateTime, DateTime.Now);
                foreach (var item in settting.InfoFieldsSetting)
                {
                    update = update.Set(item.Name, GetModelValue(item.Name, request));
                }
                await xtdAncillaryInfoRepo.FindOneAndUpdateAsync(x => x.ID == request.ID, update);
                return new ContractModel.ResponseModel<long>() { Data = info.ID };
            }
            else
            {
                var infoData = new XTDAncillaryInfo()
                {
                    SettingID = request.SID,
                    UID = request.UID,
                    MallID = request.MallID,
                    CardNo = userResponse.Data.CardNo,
                    Mobile = userResponse.Data.Mobile,
                    IsDel = false,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    SettingTitle = settting.Title,
                    MemberTagID = settting.MemberTagID,
                    MemberTagName = settting.MemberTagName
                };
                foreach (var item in settting.InfoFieldsSetting)
                {
                    SetModelValue(item.Name, GetModelValue(item.Name, request), infoData);
                }
                await xtdAncillaryInfoRepo.InsertAsync(infoData);
                #region 打标签
                if (settting.IsAddTag && settting.MemberTagID.HasValue)
                {
                    await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest
                    {
                        MallID = request.MallID,
                        Mobile = userResponse.Data.Mobile,
                        MemberTagIDList = new List<long>() { settting.MemberTagID.Value }
                    });
                }
                #endregion
                return new ContractModel.ResponseModel<long>() { Data = infoData.ID };
            }
        }
        /// <summary>
        /// 根据ID获获取收集信息配置
        /// </summary>
        /// <returns></returns>
        public static async Task<EditAncillaryInfoResponse> GetAncillaryInfoSetting(AncillaryInfoSettingRequest request)
        {
            if (request.SID <= 0)
            {
                return new EditAncillaryInfoResponse
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }
            var settting = await xtdAncillaryInfoSettingRepo.GetAsync(x => x.MallID == request.Mallid && x.ID == request.SID);
            if (settting == null)
            {
                return new EditAncillaryInfoResponse
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            //返回配置
            var result = new EditAncillaryInfoModel()
            {
                Title = settting.Title,
                MainTitle = settting.MainTitle,
                SubTitle = settting.SubTitle,
                InfoID = 0,
                SID = settting.ID,
                PetType = new List<PetTypeModel>(),
                Type = settting.Type,
                InfoFieldsSettings = new List<ContractModel.XTD.InfoFieldsSettingItem>() { }
            };
            if (settting.Type == AncillaryInfoType.Pets) //宠物管理   应该加载所有的宠物
            {
                var settingList = await xtdAncillaryInfoSettingRepo.GetListAsync(XTDAncillaryInfoSettingRepo.Filter.Where(x => x.MallID == settting.MallID && x.Type == AncillaryInfoType.Pets), null, XTDAncillaryInfoSettingRepo.Sort.Descending(x => x.CreateTime));
                result.PetType = settingList.Select(item => new PetTypeModel()
                {
                    ID = item.ID,
                    Name = item.PetType
                }).ToList();
            }

            foreach (var settingItem in settting.InfoFieldsSetting)
            {
                var infoFieldsItem = new InfoFieldsSettingItem()
                {
                    Name = settingItem.Name,
                    Type = settingItem.Type,
                    ShowName = settingItem.ShowName,
                    PlaceHolder = settingItem.PlaceHolder,
                    IsModify = settingItem.IsModify,
                    IsMust = settingItem.IsMust,
                    Options = GetOptions(settingItem.Options),
                    IsDefaultValue = settingItem.IsDefaultValue,
                    DefaultValue = settingItem.DefaultValue,
                    MinLength = settingItem.MinLength,
                    MaxLength = settingItem.MaxLength,
                    Value = ""
                };
                result.InfoFieldsSettings.Add(infoFieldsItem);

            }
            return new EditAncillaryInfoResponse()
            {

                Code = 1,
                Data = result
            };
        }
        /// <summary>
        /// 删除收集的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> DelAncillaryInfo(DelAncillaryInfoRequest request)
        {
            var info = await xtdAncillaryInfoRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.UID == request.UID && x.IsDel == false);
            if (info == null)
            {
                return new EditAncillaryInfoResponse
                {
                    Code = 0,
                    Message = "信息不存在"
                };
            }
            info = await xtdAncillaryInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.UID == request.UID && x.IsDel == false, Builders<XTDAncillaryInfo>.Update.Set(x => x.IsDel, true));
            #region  标签
            var config = await xtdAncillaryInfoSettingRepo.GetAsync(x => x.MallID == request.MallID && x.ID == info.SettingID);
            if (config.IsAddTag && config.MemberTagID.HasValue && config.MemberTagID > 0) //确定打标签
            {
                if (!await xtdAncillaryInfoRepo.ExistsAsync(x => x.MallID == request.MallID && x.SettingID == config.ID && x.UID == request.UID && !x.IsDel, readPreference: ReadPreference.Primary))
                {
                    await Mc.ClientUser.Service.Client.APIClient.GetInstance.DeleteMemberTagAsync(new DeleteMemberTagRequest()
                    {
                        MallID = request.MallID,
                        Mobile = info.Mobile,
                        MemberTagIDList = new List<long>()
                        {
                           config.MemberTagID.Value
                        }
                    });
                }
            }
            #endregion
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 添加值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <param name="RsultModel"></param>
        /// <returns></returns>
        private static void SetModelValue(string FieldName, string FieldValue, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                Ts.GetProperty(FieldName).SetValue(obj, FieldValue, null);
            }
            catch
            {


            }
        }
        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                if (obj == null)
                {
                    return "";
                }
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return "";
            }
        }
        /// <summary>
        /// 获取选项
        /// </summary>
        /// <param name="optionStr"></param>
        /// <returns></returns>
        private static List<OptionsModel> GetOptions(string optionStr)
        {
            var result = new List<OptionsModel>();
            try
            {
                if (string.IsNullOrEmpty(optionStr))
                {
                    return result;
                }
                else
                {
                    var options = optionStr.Split(',');
                    for (int i = 0; i < options.Count(); i++)
                    {
                        var itemStr = options[i];
                        if (string.IsNullOrEmpty(itemStr))
                        {
                            continue;
                        }
                        var items = itemStr.Split(':');
                        if (items.Length == 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = i.ToString(),
                                Name = items[0]
                            });
                        }
                        else if (items.Length > 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = items[0],
                                Name = items[1]
                            });
                        }
                    }
                    return result;
                }
            }
            catch
            {

                return result;
            }
        }
        /// <summary>
        /// 刷新数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> RefreshAncillaryInfo(ContractModel.BaseMallIdRequest request)
        {
            #region 刷新setting 配置
            var settings = await xtdAncillaryInfoSettingRepo.GetListAsync(x => x.MallID == request.Mallid);
            foreach (var item in settings)
            {
                await xtdAncillaryInfoRepo.UpdateManyAsync(x => x.SettingID == item.ID, Builders<XTDAncillaryInfo>.Update.Set(x => x.SettingTitle, item.Title).Set(x => x.MemberTagID, item.MemberTagID).Set(x => x.MemberTagName, item.MemberTagName));
            }
            #endregion

            #region 刷新用户信息
            //之前的旧数据没有存储发布人的手机号和会员卡号
            var contentList = await xtdAncillaryInfoRepo.GetListAsync(Builders<XTDAncillaryInfo>.Filter.Where(x => x.MallID == request.Mallid), Builders<XTDAncillaryInfo>.Projection.Include(x => x.UID));
            var idList = contentList.Select(x => x.UID).Distinct().ToList();
            var resList = GetGroupList(idList, request.Mallid, 3);
            foreach (var item in resList)
            {
                #region 获取更新数据
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = item });
                if (userRes.Code == 1 && userRes.Data != null && userRes.Data != null)
                {
                    foreach (var userItem in userRes.Data.UserBatchDic)
                    {

                        try
                        {
                            var uid = Int64.Parse(userItem.Key);
                            var userInfo = userItem.Value;
                            if (userInfo != null)
                            {
                                await xtdAncillaryInfoRepo.UpdateManyAsync(x => x.UID == uid && x.MallID == request.Mallid, Builders<XTDAncillaryInfo>.Update.Set(x => x.Mobile, userInfo.Mobile).Set(x => x.CardNo, userInfo.CardNo));
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }
                #endregion
            }
            #endregion
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 转化list
        /// </summary>
        /// <param name="list"></param>
        /// <param name="blockSize"></param>
        /// <returns></returns>
        private static List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>> GetGroupList(List<long> list, long mallid, int blockSize = 10)
        {
            List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>> result = new List<List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>>();
            var temp = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>();
            for (int i = 0; i < list.Count; i++)
            {
                temp.Add(new ClientUser.Service.ContractModel.GetUserBatchModel()
                {
                    ParaType = 1,
                    ParaValue = list[i].ToString(),
                    MallID = mallid,
                    RefID = list[i].ToString(),

                });
                if ((i + 1) % blockSize == 0 && i > 0)
                {
                    result.Add(temp);
                    temp = new List<Mc.ClientUser.Service.ContractModel.GetUserBatchModel>();
                }
                if (i == list.Count - 1)
                {
                    result.Add(temp);
                }
            }
            return result;
        }
        #endregion

        #region 定时服务
        /// <summary>
        /// 定时查询商户数据，用于小程序首页定制组件显示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task XTD_ShopDataJob(BaseRequest request)
        {
            // 获取配置的商场
            var config_mallids = new List<long>() { };
            var config_mallid_res = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = 10008,
                ConfigKey = "CustomService_XTDShopDataMallIDS"
            });
            if (config_mallid_res.Code != 0)
            {
                config_mallid_res.Data.ConfigValue.Split(',').ToList().ForEach(e =>
                {
                    config_mallids.Add(Convert.ToInt64(e));
                });
            }
            foreach (var item in config_mallids)
            {
                var pageIndex = 1;
                var iswhile = true;
                var shopList = new List<object>();
                do
                {
                    var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopPageListAsync(new Mall.Service.ContractModel.GetShopPageListRequest()
                    {
                        MallID = item,
                        PageIndex = pageIndex,
                        PageSize = 20
                    });
                    if (shopListRes.Code != 0)
                    {
                        var list = shopListRes.Data;
                        foreach (var shopItem in list)
                        {
                            var ActListRes = await ShopService.GetActList(new ContractModel.Shop.GetActListRequest()
                            {
                                ShopID = shopItem.ShopID,
                                MallID = shopItem.MallID
                            });
                            if (ActListRes.Code == 1)
                            {
                                #region 
                                var floorNameExt = shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0 ? string.Join(",", shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray()) : "";
                                var doorNoExt = shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0 ? string.Join(",", shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray()) : "";
                                var address = (!string.IsNullOrWhiteSpace(shopItem.BlockName) ? shopItem.BlockName + "/" : "");
                                if (shopItem.ShopFloorList != null && shopItem.ShopFloorList.Count > 0)
                                {
                                    if (shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.FloorName).Distinct().ToArray().Length == 1 || shopItem.ShopFloorList.OrderBy(o => o.FloorID).Select(t => t.DoorNo).Distinct().ToArray().Length == 1)
                                    {
                                        address += (!string.IsNullOrWhiteSpace(floorNameExt) ? floorNameExt + " " : "") + " " + (!string.IsNullOrWhiteSpace(doorNoExt) ? doorNoExt + "/" : "");
                                    }
                                    else
                                    {
                                        foreach (var f in shopItem.ShopFloorList)
                                        {
                                            address += (!string.IsNullOrWhiteSpace(f.FloorName) ? f.FloorName + " " : "") + " " + (!string.IsNullOrWhiteSpace(f.DoorNo) ? f.DoorNo + "/" : "");
                                        }
                                    }
                                }

                                //以/结尾时，则去掉/
                                address = address.Trim();
                                if (address.Length > 0 && address[address.Length - 1] == '/')
                                {
                                    address = address.Substring(0, address.Length - 1);
                                }
                                #endregion
                                var ActList = new List<object>();
                                if (ActListRes.Data.SGModelList != null && ActListRes.Data.SGModelList.Count > 0)
                                {
                                    foreach (var sGItem in ActListRes.Data.SGModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sGItem.Name,
                                            photo = sGItem.Photo,
                                            id = sGItem.GrouponID,
                                            type = 1,//团购
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count < 2 && ActListRes.Data.SAModelList != null && ActListRes.Data.SAModelList.Count > 0)
                                {
                                    foreach (var sAItem in ActListRes.Data.SAModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sAItem.Name,
                                            photo = sAItem.Photo,
                                            id = sAItem.ActivityID,
                                            type = 2,//活动
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count < 2 && ActListRes.Data.SPModelList != null && ActListRes.Data.SPModelList.Count > 0)
                                {
                                    foreach (var sPItem in ActListRes.Data.SPModelList)
                                    {
                                        ActList.Add(new
                                        {
                                            name = sPItem.Name,
                                            photo = sPItem.Photo,
                                            id = sPItem.PromotionID,
                                            type = 3,//优惠
                                        });
                                        if (ActList.Count >= 2)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (ActList.Count >= 2)
                                {

                                    shopList.Add(new
                                    {
                                        name = shopItem.ShopName,
                                        addressExt = address,
                                        logo = shopItem.Logo,
                                        id = shopItem.ShopID,
                                        actList = ActList,
                                    });
                                }
                            }
                            else
                            {
                                iswhile = false;
                            }
                            if (shopList.Count >= 6)
                            {
                                break;
                            }
                        }
                        if (shopList.Count >= 6)
                        {
                            iswhile = false;
                        }
                        if (list.Count < 20)
                        {
                            iswhile = false;
                        }
                    }
                    else//如果失败就终止循环
                    {
                        iswhile = false;
                    }
                    pageIndex = pageIndex + 1;
                } while (iswhile);
                if (shopList.Count >= 2)
                {
                    await RedisServiceClient.CacheInstance.SetAsync<string>($"XTDShopData:{item}", JsonConvert.SerializeObject(shopList), TimeSpan.FromMinutes(60 * 4 + 5));
                }
            }
        }
        #endregion

        #region  降级&积分清零组件
        /// <summary>
        ///获取降级和积分清零的提示
        /// </summary>
        /// <returns></returns>
        public static async Task<MemberTipsResponse> GetMemberTips(MemberTipsRequest request)
        {
            var tips = new List<MemberTipsModel>();
            var components = await xtdComponentsRepo.GetComponents(request.Mallid, "新天地-降级&积分清零组件");
            if (components != null && !string.IsNullOrEmpty(components.ComponentContent))
            {
                try
                {
                    var obj = JsonConvert.DeserializeObject<TipsConfigModel>(components.ComponentContent);
                    if (request.Source == 1 || request.Source == 2)
                    {
                        if (!string.IsNullOrEmpty(obj.downGradeTitle))
                        {
                            tips.Add(new MemberTipsModel()
                            {
                                Type = 1,
                                Title = obj.downGradeTitle,
                                LinkUrl = obj.downGradeLink
                            });
                        }
                    }
                    if (request.Source == 1 && request.UID > 0 && obj.isShowIndex)
                    {
                        var expiredBonusRes = await GetUserExpiredBonus(request.Mallid, request.UID);
                        if (!string.IsNullOrEmpty(expiredBonusRes.Item2))
                        {
                            tips.Add(new MemberTipsModel()
                            {
                                Type = 2,
                                Title = expiredBonusRes.Item2,
                                LinkUrl = obj.expiredBounsLink
                            });
                        }
                    }
                }
                catch (Exception)
                {

                }
            }
            return new MemberTipsResponse() { Data = tips };
        }
        /// <summary>
        /// 获取降级和积分清零的提示
        /// </summary>
        /// <returns></returns>
        public static async Task<UserExpiredBounsTipsResponse> GetUserExpiredBonus(MemberTipsRequest request)
        {
            var components = await xtdComponentsRepo.GetComponents(request.Mallid, "新天地-降级&积分清零组件");
            var resultData = new UserExpiredBounsCModel();
            if (components != null && !string.IsNullOrEmpty(components.ComponentContent))
            {
                try
                {
                    var obj = JsonConvert.DeserializeObject<TipsConfigModel>(components.ComponentContent);
                    if ((request.Source == 3 && obj.isShowGiftIndex) || (request.Source == 4 && obj.isShowPointList))
                    {
                        var bonusResult = await GetUserExpiredBonus(request.Mallid, request.UID);
                        if (bonusResult.Item1 && !string.IsNullOrEmpty(bonusResult.Item2))
                        {
                            resultData.ExpiredBounsTips = bonusResult.Item2;
                        }
                        if (request.Source == 3)
                        {
                            resultData.ExpiredBounsTipsUrl = obj.expiredBounsLinkByGiftIndex;
                        }
                        else if (request.Source == 4)
                        {
                            resultData.ExpiredBounsTipsUrl = obj.expiredBounsLinkByPointList;
                        }
                    }
                }
                catch (Exception)
                {

                }
            }
            return new UserExpiredBounsTipsResponse()
            {
                Data = resultData
            };
        }
        /// <summary>
        /// 获取积分清零的提示
        /// </summary>
        private static async Task<Tuple<bool, string>> GetUserExpiredBonus(long MallID, long UID)
        {
            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new ClientUser.Service.ContractModel.UserExpiredBounsRequest() { MallID = MallID, UserID = UID });
            if (result.Code == 1)
            {
                if (result.Data != null)
                {
                    if (result.Data.Bonus > 0 && result.Data.ClearTime != null && result.Data.ClearTime > DateTime.MinValue)
                    {
                        return new Tuple<bool, string>(true,
                           $"您有{result.Data.Bonus}积分将于{string.Format("{0:D}", result.Data.ClearTime)}到期，请尽快使用");
                    }
                }
            }
            return new Tuple<bool, string>(false, "");
        }
        #endregion

        #region 商户数据同步
        /// <summary>
        /// 商户数据同步
        /// </summary>
        /// <returns></returns>
        public static ContractModel.ResponseModel SyncShop()
        {
            new Task(async () =>
            {
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope == Enum.MallScopeName.XTD);
                if (mallships.Count == 0)
                {
                    return;
                }

                foreach (var mallship in mallships)
                {
                    var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop
                        && e.MallID == mallship.MallID);

                    var startTime = DateTime.Now;
                    var endTime = DateTime.Now;
                    #region 同步起始时间
                    // 默认一个月
                    if (lastRecord == null)
                    {
                        // 首次同步时间
                        startTime = DateTime.Now.AddMonths(-mallship.Month);
                    }
                    else
                    {
                        // 下次运行
                        startTime = lastRecord.LastSyncTime;
                    }

                    if (endTime.Subtract(startTime).TotalDays > 16)
                    {
                        endTime = startTime.AddDays(15);
                    }
                    #endregion

                    // 默认业态
                    var thirdMallCategoryID = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(mallship.MallID, "Default_CRM_ThirdMallCategoryID");
                    var default_thirdMallCategoryID = thirdMallCategoryID?.ConfigValue ?? "";
                    var mpMallCategoryID = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(mallship.MallID, "Default_MP_MallCategoryID");


                    try
                    {
                        #region 商户信息同步
                        var pageIndex = 1;
                        var pageSize = 50;
                        var pageCount = 0;
                        do
                        {
                            var shoplist_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallship.MallID,
                                Method = "XTDShopList",
                                Args = new List<string>
                                {
                                    "2e555c4b-8e6f-408c-b156-c9cc59969a94",
                                    pageIndex.ToString(),
                                    pageSize.ToString(),
                                    startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                    endTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                    mallship.CrmMallID
                                }
                            });

                            if (shoplist_res.Code != 1)
                            {
                                continue;
                            }
                            var allCount = Convert.ToInt32(shoplist_res.Data.Response.GetJsonString("Data").GetJsonString("PageCount"));
                            if (allCount == 0)
                            {
                                continue;
                            }
                            if (pageIndex == 1)
                            {
                                pageCount = allCount;
                            }
                            var shopList = shoplist_res.Data.Response.GetJsonString("Data").GetJsonString("ShopList").ToJsonObject<List<XTDCrmShopModel>>();
                            pageIndex++;
                            pageCount--;
                            foreach (var shop in shopList)
                            {
                                CommercialTypeShip commercialTypeShip = null;
                                if (string.IsNullOrEmpty(shop.ShopType) && !string.IsNullOrEmpty(shop.ShopCategory))
                                {
                                    commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory);
                                    if (commercialTypeShip != null)
                                        shop.ShopType = commercialTypeShip.Crm_Second_Code;
                                }
                                else
                                {
                                    commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory && e.Crm_Second_Code == shop.ShopType);
                                    if (commercialTypeShip == null)
                                    {
                                        commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory);
                                        if (commercialTypeShip != null)
                                            shop.ShopType = commercialTypeShip.Crm_Second_Code;
                                    }
                                }
                                if (string.IsNullOrEmpty(shop.ShopType))
                                {
                                    shop.ShopType = "娱乐";
                                }
                                var crmShop = new CrmShopModel
                                {
                                    active = "1",
                                    address = shop.MallAddress,
                                    floor = shop.Location,
                                    IsHaveCommercialType = true,
                                    IsHaveFloor = true,
                                    mallId = mallship.MallID.ToString(),
                                    name = shop.ShopName,
                                    operationType1 = shop.ShopCategory,
                                    operationType2 = shop.ShopType,
                                    storeArea = shop.Area.ToString("F2"),
                                    storeCode = shop.ShopCode,
                                    storeid = shop.ShopID,
                                    telephone = shop.ContactPhone,
                                    mallCode = shop.MallLotCode
                                };
                                #region 一级业态或者二级业态不存在的数据不同步 暂时取默认业态
                                if (commercialTypeShip == null && string.IsNullOrEmpty(mpMallCategoryID?.ConfigValue))
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        CrmShop = crmShop,
                                        CrmShopCode = shop.ShopCode,
                                        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                        MallID = mallship.MallID,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        Name = shop.ShopName,
                                        SyncResult = false,
                                        IsHaveFloor = string.IsNullOrEmpty(shop.Location) ? false : true,
                                        IsHaveCommercialType = true,
                                        ErrLog = $"erp商户业态不存在,一级业态:{shop.ShopCategory}，二级业态:{shop.ShopType}",
                                        SyncTime = DateTime.Now,
                                        MallScope = Enum.MallScopeName.XTD
                                    });
                                    continue;

                                }

                                if (commercialTypeShip == null)
                                {
                                    var defaultMallCategorys = mpMallCategoryID.ConfigValue.Split('#');
                                    commercialTypeShip = new CommercialTypeShip
                                    {
                                        MallID = mallship.MallID,
                                        Mallcoo_First_Code = defaultMallCategorys[0],
                                        Mallcoo_Second_Code = defaultMallCategorys[1]
                                    };
                                }


                                //if (commercialTypeShip == null || (string.IsNullOrEmpty(shop.ShopType) && string.IsNullOrEmpty(shop.ShopCategory)))
                                //{
                                //    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                //    {
                                //        CrmShop = crmShop,
                                //        CrmShopCode = shop.ShopCode,
                                //        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                //        MallID = mallship.MallID,
                                //        SyncStatus = Enum.LD.SyncStatus.Fail,
                                //        Name = shop.ShopName,
                                //        SyncResult = false,
                                //        IsHaveFloor = string.IsNullOrEmpty(shop.Location) ? false : true,
                                //        IsHaveCommercialType = true,
                                //        ErrLog = $"erp商户业态不存在,一级业态:{shop.ShopCategory}，二级业态:{shop.ShopType}",
                                //        SyncTime = DateTime.Now,
                                //        MallScope = Enum.MallScopeName.XTD
                                //    });
                                //    continue;
                                //}
                                #endregion

                                #region 私有crm数据同步
                                long private_sid = 0;
                                var private_mid = mallship.OfflineMallID;
                                if (private_mid != 0)
                                {
                                    var update_private_shop = new
                                    {
                                        MallID = private_mid,
                                        Name = crmShop.name,
                                        ShopType = 1,
                                        ThirdShopID = crmShop.storeCode,
                                        Status = crmShop.active,
                                        ThirdMallCategoryID = crmShop.operationType2,
                                    };
                                    var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                    {
                                        MallID = mallship.MallID,
                                        Method = "ShopAddModify",
                                        Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                    });
                                    if (update_private_shop_res.Code != 1)
                                    {
                                        if (update_private_shop_res.Code == 211 || update_private_shop_res.Code == 210)//业态不存在,取默认业态
                                        {
                                            update_private_shop = new
                                            {
                                                MallID = private_mid,
                                                Name = crmShop.name,
                                                ShopType = 1,
                                                ThirdShopID = crmShop.storeCode,
                                                Status = crmShop.active,
                                                ThirdMallCategoryID = default_thirdMallCategoryID,
                                            };
                                            crmShop.operationType2 = default_thirdMallCategoryID;
                                            update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                            {
                                                MallID = mallship.MallID,
                                                Method = "ShopAddModify",
                                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                            });
                                        }
                                        if (update_private_shop_res.Code != 1)
                                        {
                                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                            {
                                                CrmShop = crmShop,
                                                CrmShopCode = crmShop.storeCode,
                                                PrivateMid = private_mid,
                                                SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                MallID = mallship.MallID,
                                                IsHaveFloor = crmShop.IsHaveFloor,
                                                IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                                SyncStatus = Enum.LD.SyncStatus.Fail,
                                                Name = crmShop.name,
                                                SyncResult = false,
                                                ErrLog = $"私有crm同步失败,原因:{update_private_shop_res.Message}",
                                                SyncTime = DateTime.Now,
                                                MallScope = Enum.MallScopeName.XTD
                                            });
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            PrivateMid = private_mid,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                            Name = crmShop.name,
                                            SyncResult = true,
                                            ErrLog = $"{update_private_shop_res.Message}",
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.XTD
                                        });
                                    }
                                    private_sid = Convert.ToInt64(update_private_shop_res.Data);
                                }
                                #endregion

                                // 业态查询
                                var mc_comms = new List<Mall.Service.ContractModel.MallCategoryV2Model>();
                                var comms = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request
                                {
                                    MallID = mallship.MallID,
                                    PageSize = 500
                                });
                                if (comms.Code == 1 && comms.Data != null)
                                {
                                    mc_comms = comms.Data.Where(e => e.ID ==
                                            int.Parse(commercialTypeShip.Mallcoo_Second_Code) || e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code)).ToList();
                                }

                                if (mc_comms == null || mc_comms.Count == 0)
                                {
                                    var defaultMallCategorys = mpMallCategoryID.ConfigValue.Split('#');
                                    commercialTypeShip = new CommercialTypeShip
                                    {
                                        MallID = mallship.MallID,
                                        Mallcoo_First_Code = defaultMallCategorys[0],
                                        Mallcoo_Second_Code = defaultMallCategorys[1]
                                    };
                                    mc_comms = comms.Data.Where(e => e.ID ==
                                            int.Parse(commercialTypeShip.Mallcoo_Second_Code) || e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code)).ToList();
                                }

                                // 楼层处理
                                if (!string.IsNullOrEmpty(crmShop.floor))
                                {
                                    var floorShip = await shopFloorShipRepository.GetAsync(e => e.MallID == mallship.MallID && e.Crm_Floor_Name == crmShop.floor);
                                    shop.McFloor = floorShip?.Mallcoo_Floor_Name;
                                    if (floorShip != null)
                                    {
                                        shop.McFloorID = int.Parse(floorShip.Mallcoo_Floor_ID);
                                    }
                                }
                                // 街区
                                var mc_block = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == crmShop.mallCode);
                                if (mc_block != null)
                                {
                                    shop.McBlockID = int.Parse(mc_block.MallBlockID);
                                    shop.McBlockName = mc_block.MallBlockName;
                                }


                                //  判断商户是否审核
                                var syncRecord = await xtdShopSyncRecordRepository.GetAsync(e => e.MallID == mallship.MallID && e.OLShopInfo.ShopID == private_sid
                                    && e.CrmShopInfo.ShopCode == shop.ShopCode && !e.IsDel);
                                if (syncRecord == null)
                                {
                                    syncRecord = new XTDShopSyncRecord
                                    {
                                        Creator = "商户同步",
                                        ApprovalStatus = ShopSyncApprovalStatus.WaitApprove,
                                        CreateTime = DateTime.Now,
                                        UpdateTime = DateTime.Now,
                                        Updator = "商户数据同步",
                                        IsDel = false,
                                        MallID = mallship.MallID,
                                        OLShopInfo = new OLShopInfo
                                        {
                                            MallID = mallship.OfflineMallID,
                                            ShopID = private_sid,
                                            ThirdMallCategoryID = crmShop.operationType2
                                        },
                                    };
                                    syncRecord.CrmShopInfo = Mc.Util.ModelConverter.ConvertObject<XTDCrmShopModel, CrmShopInfo>(shop);
                                    syncRecord.CrmShopInfo.MallCode = crmShop.mallCode;
                                    syncRecord.CrmShopInfo.ShopCategory = crmShop.operationType1;
                                    syncRecord.CrmShopInfo.ShopType = crmShop.operationType2;
                                    syncRecord.CrmShopInfo.CommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_First_Code ?? "0");
                                    syncRecord.CrmShopInfo.SubCommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_Second_Code ?? "0");
                                    syncRecord.CrmShopInfo.CommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code))?.Name;
                                    syncRecord.CrmShopInfo.SubCommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_Second_Code))?.Name;

                                    await xtdShopSyncRecordRepository.InsertAsync(syncRecord);
                                    continue;
                                }
                                /******** 2024-04-18 已同步的数据无需记录直接丢弃 *******/
                                //else/* if (syncRecord.ApprovalStatus == ShopSyncApprovalStatus.WaitApprove || syncRecord.ApprovalStatus == ShopSyncApprovalStatus.Reject)*/
                                //{
                                //    syncRecord.ApprovalStatus = ShopSyncApprovalStatus.WaitApprove;
                                //    syncRecord.UpdateTime = DateTime.Now;
                                //    syncRecord.Updator = "商户数据同步";
                                //    syncRecord.CrmShopInfo = Mc.Util.ModelConverter.ConvertObject<XTDCrmShopModel, CrmShopInfo>(shop);
                                //    syncRecord.CrmShopInfo.MallCode = crmShop.mallCode;
                                //    syncRecord.CrmShopInfo.ShopCategory = crmShop.operationType1;
                                //    syncRecord.CrmShopInfo.ShopType = crmShop.operationType2;
                                //    syncRecord.CrmShopInfo.CommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_First_Code ?? "0");
                                //    syncRecord.CrmShopInfo.SubCommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_Second_Code ?? "0");
                                //    syncRecord.CrmShopInfo.CommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code))?.Name;
                                //    syncRecord.CrmShopInfo.SubCommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_Second_Code))?.Name;

                                //    await xtdShopSyncRecordRepository.UpdateOneAsync(e => e.ID == syncRecord.ID, syncRecord);
                                //    continue;
                                //}
                                ////else
                                ////{
                                ////    await OnlineShopSync(syncRecord);
                                ////}
                                /******** 2024-04-18 已同步的数据无需记录直接丢弃 *******/
                            }
                        }
                        while (pageCount > 0);

                        if (lastRecord == null)
                        {
                            lastRecord = new SyncRecord
                            {
                                Module = Enum.LD.SyncModule.Shop,
                                LastSyncTime = endTime,
                                MallID = mallship.MallID
                            };
                        }
                        else
                        {
                            lastRecord.LastSyncTime = endTime;
                        }
                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == mallship.MallID && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.StackTrace,
                            Type = Enum.Logs.BusinessLogType.XTDShopSync,
                            TypeName = Enum.Logs.BusinessLogType.XTDShopSync.GetDesc()
                        });
                    }
                }
            }).Start();
            return new ContractModel.ResponseModel();
        }

        /// <summary>
        /// 商户数据同步
        /// </summary>
        /// <returns></returns>
        public static ContractModel.ResponseModel SyncShopV2()
        {
            new Task(async () =>
            {
                var mallships = await mallRelationShipRepository.GetListAsync(e => !e.IsDel && e.MallScope == Enum.MallScopeName.XTD_V2);
                if (mallships.Count == 0)
                {
                    return;
                }

                foreach (var mallship in mallships)
                {
                    var lastRecord = await syncRecordRepository.GetAsync(e => e.Module == Enum.LD.SyncModule.Shop
                        && e.MallID == mallship.MallID);

                    var startTime = DateTime.Now;
                    var endTime = DateTime.Now;
                    #region 同步起始时间
                    // 默认一个月
                    if (lastRecord == null)
                    {
                        // 首次同步时间
                        startTime = DateTime.Now.AddMonths(-mallship.Month);
                    }
                    else
                    {
                        // 下次运行
                        startTime = lastRecord.LastSyncTime;
                    }

                    if (endTime.Subtract(startTime).TotalDays > 16)
                    {
                        endTime = startTime.AddDays(15);
                    }
                    #endregion

                    // 默认业态
                    var thirdMallCategoryID = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(mallship.MallID, "Default_CRM_ThirdMallCategoryID");
                    var default_thirdMallCategoryID = thirdMallCategoryID?.ConfigValue ?? "";
                    var mpMallCategoryID = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(mallship.MallID, "Default_MP_MallCategoryID");


                    try
                    {
                        #region 商户信息同步
                        // CrmMallID 可能是多个以逗号分隔的 ID，拆分后逐一调用接口
                        var crmMallIDs = (mallship.CrmMallID ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var crmMallID in crmMallIDs)
                        {
                        var pageIndex = 1;
                        var pageSize = 50;
                        var pageCount = 0;
                        do
                        {
                            var shoplist_res = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                            {
                                MallID = mallship.MallID,
                                Method = "XTDShopList",
                                Args = new List<string>
                                {
                                    "2e555c4b-8e6f-408c-b156-c9cc59969a94",
                                    pageIndex.ToString(),
                                    pageSize.ToString(),
                                    startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                    endTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                    crmMallID.Trim()
                                }
                            });

                            if (shoplist_res.Code != 1)
                            {
                                continue;
                            }
                            var allCount = Convert.ToInt32(shoplist_res.Data.Response.GetJsonString("Data").GetJsonString("PageCount"));
                            if (allCount == 0)
                            {
                                continue;
                            }
                            if (pageIndex == 1)
                            {
                                pageCount = allCount;
                            }
                            var shopList = shoplist_res.Data.Response.GetJsonString("Data").GetJsonString("ShopList").ToJsonObject<List<XTDCrmShopModel>>();
                            pageIndex++;
                            pageCount--;
                            foreach (var shop in shopList)
                            {
                                CommercialTypeShip commercialTypeShip = null;
                                if (string.IsNullOrEmpty(shop.ShopType) && !string.IsNullOrEmpty(shop.ShopCategory))
                                {
                                    commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory);
                                    if (commercialTypeShip != null)
                                        shop.ShopType = commercialTypeShip.Crm_Second_Code;
                                }
                                else
                                {
                                    commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory && e.Crm_Second_Code == shop.ShopType);
                                    if (commercialTypeShip == null)
                                    {
                                        commercialTypeShip = await commercialTypeShipRepository.GetAsync(e => e.MallID == mallship.MallID
                                        && e.Crm_First_Code == shop.ShopCategory);
                                        if (commercialTypeShip != null)
                                            shop.ShopType = commercialTypeShip.Crm_Second_Code;
                                    }
                                }
                                if (string.IsNullOrEmpty(shop.ShopType))
                                {
                                    shop.ShopType = "娱乐";
                                }
                                var crmShop = new CrmShopModel
                                {
                                    active = "1",
                                    address = shop.MallAddress,
                                    floor = shop.Location,
                                    IsHaveCommercialType = true,
                                    IsHaveFloor = true,
                                    mallId = mallship.MallID.ToString(),
                                    name = shop.ShopName,
                                    operationType1 = shop.ShopCategory,
                                    operationType2 = shop.ShopType,
                                    storeArea = shop.Area.ToString("F2"),
                                    storeCode = shop.ShopCode,
                                    storeid = shop.ShopID,
                                    telephone = shop.ContactPhone,
                                    mallCode = shop.MallLotCode
                                };
                                #region 一级业态或者二级业态不存在的数据不同步 暂时取默认业态
                                if (commercialTypeShip == null && string.IsNullOrEmpty(mpMallCategoryID?.ConfigValue))
                                {
                                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                    {
                                        CrmShop = crmShop,
                                        CrmShopCode = shop.ShopCode,
                                        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                        MallID = mallship.MallID,
                                        SyncStatus = Enum.LD.SyncStatus.Fail,
                                        Name = shop.ShopName,
                                        SyncResult = false,
                                        IsHaveFloor = string.IsNullOrEmpty(shop.Location) ? false : true,
                                        IsHaveCommercialType = true,
                                        ErrLog = $"erp商户业态不存在,一级业态:{shop.ShopCategory}，二级业态:{shop.ShopType}",
                                        SyncTime = DateTime.Now,
                                        MallScope = Enum.MallScopeName.XTD_V2
                                    });
                                    continue;

                                }

                                if (commercialTypeShip == null)
                                {
                                    var defaultMallCategorys = mpMallCategoryID.ConfigValue.Split('#');
                                    commercialTypeShip = new CommercialTypeShip
                                    {
                                        MallID = mallship.MallID,
                                        Mallcoo_First_Code = defaultMallCategorys[0],
                                        Mallcoo_Second_Code = defaultMallCategorys[1]
                                    };
                                }


                                //if (commercialTypeShip == null || (string.IsNullOrEmpty(shop.ShopType) && string.IsNullOrEmpty(shop.ShopCategory)))
                                //{
                                //    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                //    {
                                //        CrmShop = crmShop,
                                //        CrmShopCode = shop.ShopCode,
                                //        SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                //        MallID = mallship.MallID,
                                //        SyncStatus = Enum.LD.SyncStatus.Fail,
                                //        Name = shop.ShopName,
                                //        SyncResult = false,
                                //        IsHaveFloor = string.IsNullOrEmpty(shop.Location) ? false : true,
                                //        IsHaveCommercialType = true,
                                //        ErrLog = $"erp商户业态不存在,一级业态:{shop.ShopCategory}，二级业态:{shop.ShopType}",
                                //        SyncTime = DateTime.Now,
                                //        MallScope = Enum.MallScopeName.XTD
                                //    });
                                //    continue;
                                //}
                                #endregion

                                #region 私有crm数据同步
                                long private_sid = 0;
                                var private_mid = mallship.OfflineMallID;
                                if (private_mid != 0)
                                {
                                    var update_private_shop = new
                                    {
                                        MallID = private_mid,
                                        Name = crmShop.name,
                                        ShopType = 1,
                                        ThirdShopID = crmShop.storeCode,
                                        Status = crmShop.active,
                                        ThirdMallCategoryID = crmShop.operationType2,
                                    };
                                    var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                    {
                                        MallID = mallship.MallID,
                                        Method = "ShopAddModify",
                                        Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                    });
                                    if (update_private_shop_res.Code != 1)
                                    {
                                        if (update_private_shop_res.Code == 211 || update_private_shop_res.Code == 210)//业态不存在,取默认业态
                                        {
                                            update_private_shop = new
                                            {
                                                MallID = private_mid,
                                                Name = crmShop.name,
                                                ShopType = 1,
                                                ThirdShopID = crmShop.storeCode,
                                                Status = crmShop.active,
                                                ThirdMallCategoryID = default_thirdMallCategoryID,
                                            };
                                            crmShop.operationType2 = default_thirdMallCategoryID;
                                            update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                            {
                                                MallID = mallship.MallID,
                                                Method = "ShopAddModify",
                                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                                            });
                                        }
                                        if (update_private_shop_res.Code != 1)
                                        {
                                            await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                            {
                                                CrmShop = crmShop,
                                                CrmShopCode = crmShop.storeCode,
                                                PrivateMid = private_mid,
                                                SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                                MallID = mallship.MallID,
                                                IsHaveFloor = crmShop.IsHaveFloor,
                                                IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                                SyncStatus = Enum.LD.SyncStatus.Fail,
                                                Name = crmShop.name,
                                                SyncResult = false,
                                                ErrLog = $"私有crm同步失败,原因:{update_private_shop_res.Message}",
                                                SyncTime = DateTime.Now,
                                                MallScope = Enum.MallScopeName.XTD_V2
                                            });
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                                        {
                                            CrmShop = crmShop,
                                            CrmShopCode = crmShop.storeCode,
                                            SyncDest = Enum.LD.SyncDest.PrivateCRM,
                                            MallID = mallship.MallID,
                                            PrivateMid = private_mid,
                                            IsHaveFloor = crmShop.IsHaveFloor,
                                            IsHaveCommercialType = crmShop.IsHaveCommercialType,
                                            SyncStatus = Enum.LD.SyncStatus.Success,
                                            Name = crmShop.name,
                                            SyncResult = true,
                                            ErrLog = $"{update_private_shop_res.Message}",
                                            SyncTime = DateTime.Now,
                                            MallScope = Enum.MallScopeName.XTD_V2
                                        });
                                    }
                                    private_sid = Convert.ToInt64(update_private_shop_res.Data);
                                }
                                #endregion

                                // 业态查询
                                var mc_comms = new List<Mall.Service.ContractModel.MallCategoryV2Model>();
                                var comms = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request
                                {
                                    MallID = mallship.MallID,
                                    PageSize = 500
                                });
                                if (comms.Code == 1 && comms.Data != null)
                                {
                                    mc_comms = comms.Data.Where(e => e.ID ==
                                            int.Parse(commercialTypeShip.Mallcoo_Second_Code) || e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code)).ToList();
                                }

                                if (mc_comms == null || mc_comms.Count == 0)
                                {
                                    var defaultMallCategorys = mpMallCategoryID.ConfigValue.Split('#');
                                    commercialTypeShip = new CommercialTypeShip
                                    {
                                        MallID = mallship.MallID,
                                        Mallcoo_First_Code = defaultMallCategorys[0],
                                        Mallcoo_Second_Code = defaultMallCategorys[1]
                                    };
                                    mc_comms = comms.Data.Where(e => e.ID ==
                                            int.Parse(commercialTypeShip.Mallcoo_Second_Code) || e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code)).ToList();
                                }

                                // 楼层处理
                                if (!string.IsNullOrEmpty(crmShop.floor))
                                {
                                    var floorShip = await shopFloorShipRepository.GetAsync(e => e.MallID == mallship.MallID && e.Crm_Floor_Name == crmShop.floor);
                                    shop.McFloor = floorShip?.Mallcoo_Floor_Name;
                                    if (floorShip != null)
                                    {
                                        shop.McFloorID = int.Parse(floorShip.Mallcoo_Floor_ID);
                                    }
                                }
                                // 街区
                                var mc_block = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == crmShop.mallCode);
                                if (mc_block != null)
                                {
                                    shop.McBlockID = int.Parse(mc_block.MallBlockID);
                                    shop.McBlockName = mc_block.MallBlockName;
                                }


                                //  判断商户是否审核
                                var syncRecord = await xtdShopSyncRecordRepository.GetAsync(e => e.MallID == mallship.MallID && e.OLShopInfo.ShopID == private_sid
                                    && e.CrmShopInfo.ShopCode == shop.ShopCode && !e.IsDel);
                                if (syncRecord == null)
                                {
                                    syncRecord = new XTDShopSyncRecord
                                    {
                                        Creator = "商户同步",
                                        ApprovalStatus = ShopSyncApprovalStatus.WaitApprove,
                                        CreateTime = DateTime.Now,
                                        UpdateTime = DateTime.Now,
                                        Updator = "商户数据同步",
                                        IsDel = false,
                                        MallID = mallship.MallID,
                                        OLShopInfo = new OLShopInfo
                                        {
                                            MallID = mallship.OfflineMallID,
                                            ShopID = private_sid,
                                            ThirdMallCategoryID = crmShop.operationType2
                                        },
                                    };
                                    syncRecord.CrmShopInfo = Mc.Util.ModelConverter.ConvertObject<XTDCrmShopModel, CrmShopInfo>(shop);
                                    syncRecord.CrmShopInfo.MallCode = crmShop.mallCode;
                                    syncRecord.CrmShopInfo.ShopCategory = crmShop.operationType1;
                                    syncRecord.CrmShopInfo.ShopType = crmShop.operationType2;
                                    syncRecord.CrmShopInfo.CommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_First_Code ?? "0");
                                    syncRecord.CrmShopInfo.SubCommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_Second_Code ?? "0");
                                    syncRecord.CrmShopInfo.CommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code))?.Name;
                                    syncRecord.CrmShopInfo.SubCommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_Second_Code))?.Name;

                                    await xtdShopSyncRecordRepository.InsertAsync(syncRecord);
                                    continue;
                                }
                                /******** 2024-04-18 已同步的数据无需记录直接丢弃 *******/
                                //else/* if (syncRecord.ApprovalStatus == ShopSyncApprovalStatus.WaitApprove || syncRecord.ApprovalStatus == ShopSyncApprovalStatus.Reject)*/
                                //{
                                //    syncRecord.ApprovalStatus = ShopSyncApprovalStatus.WaitApprove;
                                //    syncRecord.UpdateTime = DateTime.Now;
                                //    syncRecord.Updator = "商户数据同步";
                                //    syncRecord.CrmShopInfo = Mc.Util.ModelConverter.ConvertObject<XTDCrmShopModel, CrmShopInfo>(shop);
                                //    syncRecord.CrmShopInfo.MallCode = crmShop.mallCode;
                                //    syncRecord.CrmShopInfo.ShopCategory = crmShop.operationType1;
                                //    syncRecord.CrmShopInfo.ShopType = crmShop.operationType2;
                                //    syncRecord.CrmShopInfo.CommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_First_Code ?? "0");
                                //    syncRecord.CrmShopInfo.SubCommercialTypeID = Convert.ToInt32(commercialTypeShip.Mallcoo_Second_Code ?? "0");
                                //    syncRecord.CrmShopInfo.CommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_First_Code))?.Name;
                                //    syncRecord.CrmShopInfo.SubCommercialTypeName = mc_comms.FirstOrDefault(e => e.ID == int.Parse(commercialTypeShip.Mallcoo_Second_Code))?.Name;

                                //    await xtdShopSyncRecordRepository.UpdateOneAsync(e => e.ID == syncRecord.ID, syncRecord);
                                //    continue;
                                //}
                                ////else
                                ////{
                                ////    await OnlineShopSync(syncRecord);
                                ////}
                                /******** 2024-04-18 已同步的数据无需记录直接丢弃 *******/
                            }
                        }
                        while (pageCount > 0);
                        } // end foreach crmMallID

                        if (lastRecord == null)
                        {
                            lastRecord = new SyncRecord
                            {
                                Module = Enum.LD.SyncModule.Shop,
                                LastSyncTime = endTime,
                                MallID = mallship.MallID
                            };
                        }
                        else
                        {
                            lastRecord.LastSyncTime = endTime;
                        }
                        await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == mallship.MallID && e.Module == Enum.LD.SyncModule.Shop, lastRecord, true);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                        {
                            CreateTime = DateTime.Now,
                            Exception = ex.StackTrace,
                            Type = Enum.Logs.BusinessLogType.XTDShopSync,
                            TypeName = Enum.Logs.BusinessLogType.XTDShopSync.GetDesc()
                        });
                    }
                }
            }).Start();
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 审核通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> ShopAuditPass(ShopAuditPassRequest request)
        {
            var syncRecord = await xtdShopSyncRecordRepository.GetAsync(e => e.ID == request.ID && e.MallID == request.Mallid &&
                e.ApprovalStatus != ShopSyncApprovalStatus.Approved && !e.IsDel);
            if (syncRecord == null)
            {
                return new ContractModel.ResponseModel
                {
                    Code = 0,
                    Message = "单据未找到"
                };
            }
            var result = await OnlineShopSync(syncRecord);
            if (result.Item1)//成功的话，更新状态
            {
                if (request.UpdatorID > 0)
                {
                    await xtdShopSyncRecordRepository.FindOneAndUpdateAsync(e => e.ID == syncRecord.ID, MLong_CustomRepostory<XTDShopSyncRecord>.Update.Set(x => x.ApprovalStatus, ShopSyncApprovalStatus.Approved).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, request.Updator).Set(x => x.UpdatorID, request.UpdatorID).Set(x => x.Approver, request.Updator).Set(x => x.ApproverID, request.UpdatorID).Set(x => x.ApproverTime, DateTime.Now));
                }
                return new ContractModel.ResponseModel();
            }
            return new ContractModel.ResponseModel
            {
                Code = 0,
                Message = $"商户同步失败:{result.Item2}"
            };
        }

        /// <summary>
        /// 重新同步商户
        /// </summary>
        /// <returns></returns>
        public static ContractModel.ResponseModel ReSyncShop()
        {
            new Task(async () =>
            {
                var reSyncList = await crmShopSyncLogRepository.GetListAsync(Builders<CrmDataSyncLog>.Filter
                    .Where(e => e.SyncStatus == Enum.LD.SyncStatus.Doing && e.SyncType == Enum.LD.SyncType.Shop
                    && e.MallScope == Enum.MallScopeName.XTD),
                    sort: Builders<CrmDataSyncLog>.Sort.Descending(e => e.SyncTime), limit: 50);
                if (reSyncList.Count == 0)
                {
                    return;
                }
                foreach (var reSync in reSyncList)
                {
                    if (reSync.SyncDest == Enum.LD.SyncDest.PrivateCRM)
                    {
                        // 同步本地化crm
                        #region 私有crm数据同步
                        if (reSync.PrivateMid != 0)
                        {
                            var update_private_shop = new
                            {
                                MallID = reSync.PrivateMid,
                                Name = reSync.CrmShop.name,
                                ShopType = 1,
                                ThirdShopID = reSync.CrmShop.storeCode,
                                Status = reSync.CrmShop.active,
                                ThirdMallCategoryID = reSync.CrmShop.operationType2,
                            };
                            var update_private_shop_res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = 11224,//mallship.MallID,
                                Method = "ShopAddModify",
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(update_private_shop) }
                            });
                            if (update_private_shop_res.Code != 1)
                            {
                                reSync.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}私有crm同步失败,原因:{update_private_shop_res.Message}";
                                reSync.SyncResult = false;
                                reSync.SyncStatus = Enum.LD.SyncStatus.Fail;
                                await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == reSync.ID, reSync);
                                continue;
                            }
                            else
                            {
                                reSync.ErrLog += $"&#10;{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}私有crm同步成功";
                                reSync.SyncResult = true;
                                reSync.SyncStatus = Enum.LD.SyncStatus.Success;
                                await crmShopSyncLogRepository.UpdateOneAsync(e => e.ID == reSync.ID, reSync);
                            }
                            var private_sid = Convert.ToInt64(update_private_shop_res.Data);
                            //  判断商户是否审核
                            var syncRecord = await xtdShopSyncRecordRepository.GetAsync(e => e.MallID == reSync.MallID && e.OLShopInfo.ShopID == private_sid
                                && e.CrmShopInfo.ShopCode == reSync.CrmShop.storeCode && !e.IsDel);
                            if (syncRecord == null)
                            {
                                syncRecord = new XTDShopSyncRecord
                                {
                                    Creator = "商户同步",
                                    ApprovalStatus = ShopSyncApprovalStatus.WaitApprove,
                                    CreateTime = DateTime.Now,
                                    IsDel = false,
                                    MallID = reSync.MallID,
                                    OLShopInfo = new OLShopInfo
                                    {
                                        MallID = reSync.PrivateMid,
                                        ShopID = private_sid,
                                        ThirdMallCategoryID = reSync.CrmShop.operationType2
                                    },
                                };
                                syncRecord.CrmShopInfo = new CrmShopInfo
                                {
                                    MallCode = reSync.CrmShop.mallCode,
                                    ShopCode = reSync.CrmShop.storeCode,
                                    Location = reSync.CrmShop.floor,
                                    MallAddress = reSync.CrmShop.address,
                                    ShopName = reSync.CrmShop.name,
                                    ShopID = int.Parse(reSync.CrmShop.storeid),
                                    ShopType = reSync.CrmShop.operationType2,
                                    ShopCategory = reSync.CrmShop.operationType1,
                                };
                                await xtdShopSyncRecordRepository.InsertAsync(syncRecord);
                                continue;
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        var syncRecord = await xtdShopSyncRecordRepository.GetAsync(e => e.MallID == reSync.MallID &&
                        e.ApprovalStatus == ShopSyncApprovalStatus.Approved && e.CrmShopInfo.ShopCode == reSync.CrmShop.storeCode
                        && !e.IsDel);
                        if (syncRecord != null)
                        {
                            await OnlineShopSync(syncRecord);
                        }
                    }
                }
            }).Start();

            return new ContractModel.ResponseModel();
        }

        /// <summary>
        /// 线上商户同步
        /// </summary>
        /// <param name="syncRecord"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> OnlineShopSync(XTDShopSyncRecord syncRecord)
        {
            var crmShopInfo = syncRecord.CrmShopInfo;
            #region 线上CRM数据同步
            var crmShop = new CrmShopModel
            {
                active = "1",
                address = crmShopInfo.MallAddress,
                floor = crmShopInfo.Location,
                IsHaveCommercialType = true,
                IsHaveFloor = true,
                mallId = syncRecord.MallID.ToString(),
                name = crmShopInfo.ShopName,
                operationType1 = crmShopInfo.ShopCategory,
                operationType2 = crmShopInfo.ShopType,
                storeArea = crmShopInfo.Area.ToString("F2"),
                storeCode = crmShopInfo.ShopCode,
                telephone = crmShopInfo.ContactPhone,
                mallCode = crmShopInfo.MallCode
            };

            // 楼层处理
            var shopFloors = new List<ServiceModel.ShopFloor>();
            if (!string.IsNullOrEmpty(crmShop.floor))
            {
                crmShop.Floors = new List<Floor> {
                    new Floor {
                        FloorName = crmShop.floor,
                        DoorNo = crmShop.address
                    }
                };
            }
            if (crmShop.IsHaveFloor)
            {
                #region 商户楼层信息
                if (crmShop.Floors != null && crmShop.Floors.Count > 0)
                {
                    var floors = crmShop.Floors.Select(e => e.FloorName).ToList();
                    var floorShips = await shopFloorShipRepository.GetListAsync(e => e.MallID == syncRecord.MallID && floors.Contains(e.Crm_Floor_Name));
                    if (floorShips != null)
                    {
                        shopFloors = floorShips.Select(e => new Mc.Custom.ClientApp.Service.ServiceModel.ShopFloor
                        {
                            FloorID = e.Mallcoo_Floor_ID,
                            FloorName = e.Mallcoo_Floor_Name,
                            DoorNo = crmShop.Floors.FirstOrDefault(f => f.FloorName == e.Crm_Floor_Name)?.DoorNo ?? ""
                        }).ToList();
                    }
                }
                #endregion
            }

            int? blockID = null;
            var mallship = await mallRelationShipRepository.GetAsync(e => !e.IsDel && e.MallID == syncRecord.MallID);
            if (mallship == null)
            {
                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                {
                    CrmShop = crmShop,
                    CrmShopCode = crmShop.storeCode,
                    MallID = syncRecord.MallID,
                    IsHaveFloor = crmShop.IsHaveFloor,
                    IsHaveCommercialType = crmShop.IsHaveCommercialType,
                    Name = crmShop.name,
                    SyncResult = false,
                    SyncStatus = Enum.LD.SyncStatus.Fail,
                    ErrLog = $"商场映射关系不存在",
                    SyncTime = DateTime.Now,
                    MallScope = Enum.MallScopeName.XTD
                });
                return new Tuple<bool, string>(false, "商场映射关系不存在");
            }
            var mc_blockId = mallship.BlockRelationShips.FirstOrDefault(e => e.CrmBlockID == syncRecord.CrmShopInfo.MallCode)?.MallBlockID;
            if (!string.IsNullOrWhiteSpace(mc_blockId))
            {
                blockID = int.Parse(mc_blockId.Trim());
            }
            if (!blockID.HasValue || blockID.Value == 0)
            {
                blockID = crmShopInfo.McBlockID;
            }

            // 查询商户是否存在
            var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
            {
                MallID = mallship.MallID,
                ShopCode = syncRecord.OLShopInfo.ShopID.ToString()
            });

            var errorLog = "";
            var isOk = false;
            #region 获取拼音
            bool isContainsChineseLetter = Mc.Web.Util.Common.IsContainsChineseLetter(crmShopInfo.ShopName);
            string py = Mc.Web.Util.Common.ConvertChineseToPinyin(crmShopInfo.ShopName, false, isContainsChineseLetter);
            var shoppNamePinyin = py.ToLower();
            #endregion
            if (shopRes.Code == 1 && shopRes.Data != null)
            {
                var updateshop_res = await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest
                {
                    Desc = crmShopInfo.Remarks,
                    Address = crmShopInfo.MallAddress,
                    Area = crmShopInfo.Area,
                    BlockID = blockID,
                    CommercialTypeID = crmShopInfo.CommercialTypeID,
                    MallID = syncRecord.MallID,
                    Name = crmShop.name,
                    ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                    {
                        DoorNo = e.DoorNo,
                        FloorID = Convert.ToInt32(e.FloorID),
                        FloorName = e.FloorName
                    }).ToList() : null),
                    SubCommercialTypeID = crmShopInfo.SubCommercialTypeID,
                    ShopMode = Mall.Enum.ShopMode.RealityShop,
                    ShopType = Mall.Enum.ShopType.Noraml,
                    Status = Mall.Enum.Status.Normal,
                    ShopCode = syncRecord.OLShopInfo.ShopID.ToString(),
                    ShopID = shopRes.Data.ShopID,
                    PinYin = shoppNamePinyin
                });

                errorLog = updateshop_res.Message;
                if (updateshop_res.Code == 1)
                {
                    errorLog = updateshop_res.Message;
                    // 更新成功
                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                    {
                        CrmShop = crmShop,
                        CrmShopCode = crmShop.storeCode,
                        McShopID = updateshop_res.Data.ShopID,
                        MallID = syncRecord.MallID,
                        IsHaveFloor = crmShop.IsHaveFloor,
                        IsHaveCommercialType = crmShop.IsHaveCommercialType,
                        Name = crmShop.name,
                        SyncResult = true,
                        ErrLog = "",
                        SyncStatus = Enum.LD.SyncStatus.Success,
                        SyncTime = DateTime.Now,
                        MallScope = Enum.MallScopeName.XTD
                    });
                    isOk = true;
                    syncRecord.McShopInfo = new McShopInfo
                    {
                        MallID = syncRecord.MallID,
                        ShopID = updateshop_res.Data.ShopID,
                        CommercialTypeID = crmShopInfo.CommercialTypeID,
                        ShopType = "1",
                        SubCommercialTypeID = crmShopInfo.SubCommercialTypeID
                    };
                }
            }
            else
            {
                // 不存在，新增
                var addshop_res = await Mc.Mall.Client.APIClient.GetInstance.AddShopField(new Mall.Service.ContractModel.AddShopFieldRequest
                {
                    Desc = crmShopInfo.Remarks,
                    Address = crmShopInfo.MallAddress,
                    Area = crmShopInfo.Area,
                    BlockID = blockID,
                    CommercialTypeID = crmShopInfo.CommercialTypeID,
                    MallID = syncRecord.MallID,
                    Name = crmShop.name,
                    ShopFloorList = (shopFloors.Count > 0 ? shopFloors.Select(e => new Mall.Service.ContractModel.ShopFloor
                    {
                        DoorNo = e.DoorNo,
                        FloorID = Convert.ToInt32(e.FloorID),
                        FloorName = e.FloorName
                    }).ToList() : null),
                    SubCommercialTypeID = crmShopInfo.SubCommercialTypeID,
                    ShopMode = Mall.Enum.ShopMode.RealityShop,
                    ShopType = Mall.Enum.ShopType.Noraml,
                    Status = Mall.Enum.Status.Normal,
                    ShopCode = syncRecord.OLShopInfo.ShopID.ToString(),
                    PinYin = shoppNamePinyin
                });
                if (addshop_res.Code == 1)
                {
                    // 更新成功
                    await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                    {
                        CrmShop = crmShop,
                        CrmShopCode = crmShop.storeCode,
                        McShopID = addshop_res.Data.ShopID,
                        MallID = syncRecord.MallID,
                        Name = crmShop.name,
                        IsHaveFloor = crmShop.IsHaveFloor,
                        IsHaveCommercialType = crmShop.IsHaveCommercialType,
                        SyncResult = true,
                        ErrLog = "",
                        SyncStatus = Enum.LD.SyncStatus.Success,
                        SyncTime = DateTime.Now,
                        MallScope = Enum.MallScopeName.XTD
                    });
                    isOk = true;
                    syncRecord.McShopInfo = new McShopInfo
                    {
                        MallID = syncRecord.MallID,
                        ShopID = addshop_res.Data.ShopID,
                        CommercialTypeID = crmShopInfo.CommercialTypeID,
                        ShopType = "1",
                        SubCommercialTypeID = crmShopInfo.SubCommercialTypeID
                    };
                    // 新增成功择新增外部ID表
                    await xtdDevShopInfoRepository.InsertAsync(new XTDDevShopInfo
                    {
                        CreateTime = DateTime.Now,
                        Creator = "同步",
                        CrmShopID = syncRecord.OLShopInfo.ShopID,
                        DevShopID = crmShop.storeCode,
                        MallID = syncRecord.MallID,
                        ShopID = addshop_res.Data.ShopID,
                        ShopName = crmShop.name,
                        DevShopStatus = XTDDevShopStatus.UnConfirm,
                        IsDel = false
                    });
                }
                errorLog = addshop_res.Message;
            }

            #endregion
            if (!isOk)
            {
                // 更新成功
                await crmShopSyncLogRepository.InsertAsync(new CrmDataSyncLog
                {
                    CrmShop = crmShop,
                    CrmShopCode = syncRecord.OLShopInfo.ShopID.ToString(),
                    MallID = syncRecord.MallID,
                    IsHaveFloor = crmShop.IsHaveFloor,
                    IsHaveCommercialType = crmShop.IsHaveCommercialType,
                    Name = crmShop.name,
                    SyncStatus = Enum.LD.SyncStatus.Fail,
                    SyncResult = false,
                    ErrLog = errorLog,
                    SyncTime = DateTime.Now,
                    MallScope = Enum.MallScopeName.XTD
                });
                return new Tuple<bool, string>(false, errorLog);
            }
            // 更新同步线上商户
            await xtdShopSyncRecordRepository.FindOneAndUpdateAsync(e => e.ID == syncRecord.ID, MLong_CustomRepostory<XTDShopSyncRecord>.Update.Set(e => e.McShopInfo, syncRecord.McShopInfo));
            return new Tuple<bool, string>(true, errorLog);
        }
        #endregion

        #region 礼品列表页配置
        /// <summary>
        ///获取礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<GiftConfigModel>> GetGiftConfig(BaseMallIdRequest request)
        {
            var config = await xtdGiftConfigRepo.GetAsync(x => !x.IsDel && x.MallID == request.Mallid);
            if (config == null)
            {
                return new ContractModel.ResponseModel<GiftConfigModel>()
                {
                    Data = new GiftConfigModel()
                    {
                        IconList = new List<ContentModel>(),
                        FocusPhotoList = new List<ContentModel>()
                    }
                };
            }
            var result = new GiftConfigModel()
            {
                IconList = new List<ContentModel>(),
                FocusPhotoList = new List<ContentModel>()
            };
            if (config.IconList != null && config.IconList.Count > 0)
            {
                result.IconList.AddRange(config.IconList.Select(x => new ContentModel()
                {
                    Photo = x.Photo,
                    Url = x.Url,
                    Title = x.Title
                }));
            }
            if (config.FocusPhotoList != null && config.FocusPhotoList.Count > 0)
            {
                result.FocusPhotoList.AddRange(config.FocusPhotoList.Select(x => new ContentModel()
                {
                    Photo = x.Photo,
                    Url = x.Url,
                    Title = x.Title
                }));
            }
            return new ContractModel.ResponseModel<GiftConfigModel>()
            {
                Data = result
            };
        }
        /// <summary>
        /// 获取定制分组礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<long>>> GetGiftGroup(GiftGroupRequest request)
        {
            var config = await xtdGiftConfigRepo.GetAsync(x => !x.IsDel && x.MallID == request.Mallid);
            if (config == null || config.IconList == null)
            {
                return new ContractModel.ResponseModel<List<long>>()
                {
                    Code = 0,
                    Message = "该分类不存在"
                };
            }
            var icon = config.IconList.Find(x => x.ID == request.GroupID);
            if (icon == null || icon.Type == GiftIconType.Url)
            {
                return new ContractModel.ResponseModel<List<long>>()
                {
                    Code = 0,
                    Message = "参数错误"
                };
            }
            return new ContractModel.ResponseModel<List<long>>() { Data = icon.Ids };

        }
        #endregion

        #region 岭南天地剩余停车位
        /// <summary>
        /// 获取停车场配置
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<ParkExtendModel>>> GetParkList(BaseMallIdRequest request)
        {
            #region  获取数据库list
            var resList = await xtdParkExtendRepo.GetListAsync(Builders<XTDParkExtend>.Filter.Where(x => x.IsDel == false && x.Status == Status.Normal && x.MallID == request.Mallid), null, sort: Builders<XTDParkExtend>.Sort.Descending(x => x.Rank));
            #endregion
            #region 获取第三方的车位信息
            var parkRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Mallid == 10296 || request.Mallid == 10008 ? 10778 : request.Mallid,
                Method = "XTDGetParkList",
                Args = new List<string>() { "" }
            })).ConfigureAwait(false);
            if (parkRes.Code != 1)
            {
                return new ContractModel.ResponseModel<List<ParkExtendModel>>()
                {
                    Code = 0,
                    Message = parkRes.Message
                };
            }
            if (string.IsNullOrEmpty(parkRes.Data))
            {
                return new ContractModel.ResponseModel<List<ParkExtendModel>>()
                {
                    Code = 0,
                    Message = parkRes.Message
                };
            }
            var parkInfo = JsonConvert.DeserializeObject<ParkResult>(parkRes.Data);
            if (parkInfo.list.Count <= 0)
            {
                return new ContractModel.ResponseModel<List<ParkExtendModel>>()
                {
                    Data = new List<ParkExtendModel>()
                };
            }
            #endregion
            var result = new List<ParkExtendModel>();
            foreach (var item in resList)
            {
                var parkItem = parkInfo.list.Where(x => x.parkId == item.ParkCode).FirstOrDefault();
                if (parkItem != null)
                {
                    result.Add(new ParkExtendModel()
                    {
                        ParkName = item.ParkName,
                        ParkAddress = item.ParkAddress,
                        PaymentDes = item.PaymentDes,
                        PaymentRule = item.PaymentRule,
                        RemainCount = parkItem.freeLots,
                        Longitude = item.Longitude,
                        Latitude = item.Latitude
                    });
                }
            }
            return new ContractModel.ResponseModel<List<ParkExtendModel>>()
            {
                Data = result
            };
        }
        #endregion

        #region  上海新天地廿享卡
        /// <summary>
        /// 获取廿享卡会员信息以及绑定廿享卡
        /// Source=ITDXCX表示绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<XTDBankMemberModel>> GetBankMember(BankMemberRequest request)
        {
            var result = new XTDBankMemberModel();
            if (request.Source == "ITDXCX")//来源第三方小程序  绑定银行卡
            {
                #region  验证数据
                if (string.IsNullOrEmpty(request.MiniOpenID)) //判断openid是否有会员
                {
                    return new ContractModel.ResponseModel<XTDBankMemberModel>()
                    {

                        Code = 0,
                        Message = "参数异常：小程序openid参数不存在"
                    };
                }
                #endregion 
                #region 查询用户并插入数据
                var userBatchRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new GetUserBatchRequest()
                {

                    GetList = new List<GetUserBatchModel>() {
                        new GetUserBatchModel(){
                            ParaType=7,
                            ParaValue=request.MiniOpenID,
                            MallID=request.Mallid,
                            RefID=request.MiniOpenID
                        }
                    }
                });
                if (userBatchRes.Code == 1 && userBatchRes.Data != null && userBatchRes.Data.UserBatchDic != null && userBatchRes.Data.UserBatchDic.ContainsKey(request.MiniOpenID))
                {
                    //查看是否含有某个key
                    var userinfo = userBatchRes.Data.UserBatchDic[request.MiniOpenID];
                    if (userinfo != null)
                    {
                        #region  插入记录
                        var bankMember = new XTDBankMember()
                        {
                            UserId = userinfo.UserID,
                            CardNo = userinfo.CardNo,
                            Mobile = userinfo.Mobile,
                            MiniOpenID = request.MiniOpenID,
                            MallID = request.Mallid,
                            VerifyStatus = request.VerifyStatus,
                            CreateTime = DateTime.Now,
                            CreatorID = request.UID,
                            Creator = userinfo.NickName
                        };
                        await xtdBankMemberRepositpry.InsertAsync(bankMember);
                        #endregion
                        if (request.VerifyStatus == "0")
                        {
                            #region  升级卡级&&添加标签
                            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                            {
                                MallID = request.Mallid,
                                UserID = userinfo.UserID
                            });
                            if (cardRes.Code == 1 && cardRes.Data != null)//表示有用户
                            {
                                //查询配置
                                var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                                {
                                    ConfigKey = "XTD_JHBindBank_Upgrade",
                                    MallID = request.Mallid
                                });
                                if (config.Code == 1 && config.Data != null)
                                {
                                    var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(config.Data.ConfigValue) as JObject;
                                    var cardTypeID = configObj.Value<long>("CardTypeID");
                                    var cardLevel = configObj.Value<int>("CardLevel");
                                    #region 升级卡级
                                    if (cardTypeID != 0 && (
                                        cardRes.Data.CardTypeID == null
                                        || cardRes.Data.CardTypeID == 0 ||
                                        cardRes.Data.CardLevel == Mc.ClientUser.Enum.CardLevel.Level0 || cardRes.Data.CardLevel.GetValue() < cardLevel)//升级卡级
                                        )
                                    {
                                        var updateMallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest()
                                        {
                                            UID = request.UID,
                                            MallID = request.Mallid,
                                            UpdateDic = new Dictionary<string, string>() {
                            { "MemberCardConfigID", cardTypeID.ToString() },
                            { "GraderecordRemark", $"绑定建行廿享卡成功" }
                        }
                                        });
                                        if (updateMallCardRes.Code == 1)
                                        {
                                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, true).Set(x => x.UpgradeFailMessage, $"升级成功"));
                                        }
                                        else
                                        {

                                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.UpgradeFailMessage, $"升级失败：{updateMallCardRes.Message}"));
                                        }
                                    }
                                    else
                                    {
                                        if (cardRes.Data.CardLevel.GetValue() >= cardLevel)
                                        {
                                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, true).Set(x => x.UpgradeFailMessage, $"该会员已大于等于升级卡级"));
                                        }
                                        else
                                        {


                                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.UpgradeFailMessage, $"查询卡级配置不正确"));
                                        }
                                    }
                                    #endregion
                                    #region 添加标签
                                    try
                                    {
                                        var tagID = configObj.Value<long>("TagID");
                                        if (tagID > 0)
                                        {
                                            var addTagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest()
                                            {
                                                MemberTagIDList = new List<long>() { tagID },

                                                MallID = request.Mallid,
                                                Mobile = cardRes.Data.Mobile
                                            }); ;
                                            if (addTagRes.Code == 1)
                                            {
                                                await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.IsAddTagSuccess, true).Set(x => x.AddTagFailMessage, $"标签添加成功"));
                                            }
                                            else
                                            {

                                                await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.IsAddTagSuccess, false).Set(x => x.AddTagFailMessage, $"标签添加失败：{addTagRes.Message}"));
                                            }

                                        }
                                        else
                                        {
                                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.AddTagFailMessage, $"标签添加失败：没有设置标签ID"));
                                        }

                                    }
                                    catch (Exception ex)
                                    {

                                        await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.AddTagFailMessage, $"标签添加失败：{ex.Message}"));
                                    }
                                    #endregion
                                }
                                else
                                {
                                    await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.UpgradeFailMessage, $"查询配置失败：{config.Message}").Set(x => x.isUpgradeSuccess, false).Set(x => x.AddTagFailMessage, $"查询配置失败：{cardRes.Message}"));
                                }
                            }
                            else
                            {
                                await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.UpgradeFailMessage, $"查询会员失败：{cardRes.Message}").Set(x => x.isUpgradeSuccess, false).Set(x => x.AddTagFailMessage, $"查询会员失败：{cardRes.Message}"));
                            }
                            #endregion
                        }
                        else
                        {
                            await xtdBankMemberRepositpry.FindOneAndUpdateAsync(x => x.ID == bankMember.ID, Builders<XTDBankMember>.Update.Set(x => x.isUpgradeSuccess, false).Set(x => x.UpgradeFailMessage, "验证失败").Set(x => x.isUpgradeSuccess, false).Set(x => x.AddTagFailMessage, "验证失败"));
                        }
                    }
                    else
                    {
                        await xtdBankMemberRepositpry.InsertAsync(new XTDBankMember()
                        {

                            MiniOpenID = request.MiniOpenID,
                            MallID = request.Mallid,
                            VerifyStatus = request.VerifyStatus,
                            CreateTime = DateTime.Now,
                            CreatorID = request.UID,
                        });
                    }
                }
                else
                {
                    await xtdBankMemberRepositpry.InsertAsync(new XTDBankMember()
                    {

                        MiniOpenID = request.MiniOpenID,
                        MallID = request.Mallid,
                        VerifyStatus = request.VerifyStatus,
                        CreateTime = DateTime.Now,
                        CreatorID = request.UID,
                    });
                }
                #endregion
            }
            #region 获取用户信息
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.Mallid,
                UID = request.UID
            });

            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                result.Birthday = data.Birthday;
                result.UserName = data.UserName;
                result.UserID = request.UID;
                result.Gender = data.Gender_New;
                result.Marital = data.Marital;
                result.Remark4 = data.Remark4;
            }
            else
            {
                return new ContractModel.ResponseModel<XTDBankMemberModel>()
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };
            }
            #endregion
            #region 获取廿享卡的数据
            var xtdMembers = await xtdBankMemberRepositpry.GetListAsync(x => x.MallID == request.Mallid && x.UserId == request.UID && x.isUpgradeSuccess);
            if (xtdMembers.Count > 0)
            {
                if (xtdMembers.Count(x => x.VerifyStatus == "0") > 0)
                {
                    result.VerifyStatus = "0";
                }
                else
                {

                    result.VerifyStatus = xtdMembers[0].VerifyStatus;
                }
            }
            #endregion
            return new ContractModel.ResponseModel<XTDBankMemberModel>()
            {
                Data = result
            };
        }
        /// <summary>
        ///  更新绑定建行银行卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> UpdateBankMember(UpdateBankMemberRequest request)
        {
            var updateDic = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(request.UserName))
            {

                return new ContractModel.ResponseModel()
                {

                    Code = 0,
                    Message = "请填写姓名"
                };
            }
            if (!request.Gender.HasValue)
            {

                return new ContractModel.ResponseModel()
                {

                    Code = 0,
                    Message = "请选择性别"
                };
            }
            if (!request.Birthday.HasValue)
            {

                return new ContractModel.ResponseModel()
                {

                    Code = 0,
                    Message = "请选择出生日期"
                };
            }
            if (!request.Marital.HasValue)
            {

                return new ContractModel.ResponseModel()
                {

                    Code = 0,
                    Message = "请选择婚姻状况"
                };

            }
            if (string.IsNullOrEmpty(request.Remark4))
            {

                return new ContractModel.ResponseModel()
                {

                    Code = 0,
                    Message = "请填写建行卡号"
                };

            }
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            var postMallCardResult = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new ClientUser.Service.ContractModel.MallCardPostRequestV2()
            {
                MallCardPostCModel = new ClientUser.Service.ContractModel.MallCardPostCModel()
                {
                    MallID = request.Mallid,
                    UID = request.UID,
                    Mobile = cardRes.Data.Mobile,
                    ID = cardRes.Data.ID,
                },
                UserInfo = $"{{\"UserName\":\"{request.UserName}\",\"Gender\":\"{request.Gender.Value}\",\"Birthday\":\"{request.Birthday.Value.ToString("yyyy-MM-dd HH:mm:ss")}\",\"Remark4\":\"{request.Remark4}\",\"Marital\":\"{request.Marital.Value}\"}}"
            });
            if (postMallCardResult.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = postMallCardResult.Code,
                    Message = postMallCardResult.Message
                };
            }
            return new ContractModel.ResponseModel();
        }
        #endregion

        #region VIP预约车位
        /// <summary>
        /// 获取预约配置
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<VIPParkingAreaModel>> GetVIPParkingArea(VIPParkingAreaRequest request, long UID)
        {
            var now = DateTime.Now;
            #region   获取会员
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message,
                };
            }
            #endregion
            #region 车位区域查找
            var filter = Builders<XTDVIPParkingArea>.Filter.Where(x => x.MallID == request.Mallid);
            if (!string.IsNullOrEmpty(request.ParkID))
            {
                filter = Builders<XTDVIPParkingArea>.Filter.And(filter, Builders<XTDVIPParkingArea>.Filter.Where(x => x.ParkID == request.ParkID));
            }
            if (request.AreaID.HasValue && request.AreaID != 0)
            {
                filter = Builders<XTDVIPParkingArea>.Filter.And(filter, Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == request.AreaID));
            }
            var areas = await xtdVIPParkingAreaRepo.GetListAsync(filter, null, Builders<XTDVIPParkingArea>.Sort.Descending(x => x.CreateTime));
            if (areas == null || areas.Count <= 0)
            {
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = 0,
                    Message = "没有可预约的车位区域"
                };
            }
            var area = areas.FirstOrDefault();
            var result = new VIPParkingAreaModel()
            {
                AreaID = area.ID,
                ParkID = area.ParkID,
                ParkAreaCode = area.ParkAreaCode,
                ReservedDuration = area.ReservedDuration,
                ReservationBonus = area.ReservationBonus,
                ReservationRule = area.ReservationRule,
                MallCardTypes = Mc.Util.ModelConverter.ConvertObject<List<MallCardType>, List<Mc.Custom.ClientApp.Service.ContractModel.XTD.MallCardTypeModel>>(area.MallCardTypes),
                ReservationLimit = area.ReservationLimit,
                Inventory =area.IsOpenReservation? area.Inventory:0
            };
            #endregion
            result.ReservationStatus = 1;
            result.ReservationBtnText = $"支付积分：{result.ReservationBonus}(离场后返还)";
            if (result.MallCardTypes != null && result.MallCardTypes.Count > 0)
            {
                var reservationBtnText = string.Join("、", result.MallCardTypes.Where(x => !x.Name.Equals("黑金卡")).Select(x => x.Name).ToList());
                if (result.MallCardTypes.Exists(x => x.Name.Equals("黑金卡")))
                {
                    reservationBtnText += "及特邀会员";
                }
                result.ReservationBtnText = $"{reservationBtnText}专享";
            }
            #region 判断时间是否可预约
            if (area.StartTime.HasValue&& now.Date<area.StartTime.Value) {
                result.ReservationStatus = 7;
                result.ReservationBtnText = $"当前时间段不可预约";
            }
            if (area.EndTime.HasValue && now.Date > area.EndTime.Value) {
                result.ReservationStatus = 7;
                result.ReservationBtnText = $"当前时间段不可预约";
            }
            if (area.TimePeriods!=null&&area.TimePeriods.Count>0) 
            {
                var isPass = false;
                TimeSpan nowSpan = now.TimeOfDay;
                foreach (var item in area.TimePeriods)
                {
                    if (item.StartTime<= nowSpan&&item.EndTime> nowSpan) {
                        isPass = true;
                        break;
                    }
                }
                if (!isPass) 
                {
                    result.ReservationStatus = 7;
                    result.ReservationBtnText = $"当前时间段不可预约";
                }
            }
            #endregion
            #region 查询是否有预约中
            if (await xtdParkingReservationOrderRepo.ExistsAsync(x =>
            x.MallID == request.Mallid && x.UserId == UID &&
            x.ParkID == result.ParkID && x.AreaID == result.AreaID
            && (x.Status == XTDParkingReservationOrderStatus.Reservation || x.Status == XTDParkingReservationOrderStatus.Enter)))
            {
                result.ReservationStatus = 2;
                result.ReservationBtnText = "已预约";
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = 1,
                    Data = result
                };
            }
            #endregion
            #region 无车位
            if (result.Inventory <= 0)
            {
                result.ReservationStatus = 3;
                result.ReservationBtnText = "预约车位已满";
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = 1,
                    Data = result
                };
            }
            #endregion
            #region 查询是否达上线
            if (result.ReservationLimit.HasValue)
            {
                var nowTime = DateTime.Now;
                var startTime = nowTime.Date;
                var endTime = startTime.AddDays(1);
                var count = await xtdParkingReservationOrderRepo.CountAsync(x => x.MallID ==
                request.Mallid && x.UserId == UID && x.ParkID == result.ParkID && x.AreaID ==
                result.AreaID && (x.Status ==
                XTDParkingReservationOrderStatus.Success || x.Status == XTDParkingReservationOrderStatus.Overtime) &&
                x.ReservationTime >= startTime && x.ReservationTime < endTime);
                if (count >= result.ReservationLimit.Value)
                {
                    result.ReservationStatus = 4;
                    result.ReservationBtnText = "今日预约次数已达上限";
                    return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                    {
                        Code = 1,
                        Data = result
                    };
                }
            }
            #endregion
            #region  积分不足
             if (cardRes.Data.Bonus < result.ReservationBonus)
            {
                result.ReservationStatus = 5;
                result.ReservationBtnText = $"积分不足";
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = 1,
                    Data = result
                };
            }
            #endregion
            #region 等级不足
             if (result.MallCardTypes != null && result.MallCardTypes.Count > 0)
            {
                if (cardRes.Data.CardTypeID.HasValue)
                {
                    var card = result.MallCardTypes.FirstOrDefault(x => x.ID == cardRes.Data.CardTypeID.Value);
                    if (card == null)
                    {
                        result.ReservationStatus = 6;
                        result.ReservationBtnText = "等级不足";
                        return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                        {
                            Code = 1,
                            Data = result
                        };
                        //result.ReservationBtnText = $"{string.Join("、", result.MallCardTypes.Where(x=>x.Name.Equals("黑金卡")).Select(x => x.Name).ToList())}及特邀会员专享";
                    }
                }
                else
                {
                    result.ReservationStatus = 6;
                    result.ReservationBtnText = "等级不足";
                    return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                    {
                        Code = 1,
                        Data = result
                    };
                    //result.ReservationBtnText = $"{string.Join("、", result.MallCardTypes.Where(x => x.Name.Equals("黑金卡")).Select(x => x.Name).ToList())}及特邀会员专享";
                }
            }
            return new ContractModel.ResponseModel<VIPParkingAreaModel>()
            {
                Code = 1,
                Data = result
            };
            #endregion
        }
        /// <summary>
        /// 预约
        /// </summary>
        public static async Task<ContractModel.ResponseModel> ReservationParkingPlace(ReservationParkingPlaceRequest request, long UID)
        {
            var now = DateTime.Now;
            #region   获取会员
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                UID = UID,
                MallID = request.Mallid
            });
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                };
            }
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message,
                };
            }
            #endregion
            #region 车位区域查找
            var filter = Builders<XTDVIPParkingArea>.Filter.Where(x => x.MallID == request.Mallid);
            if (!string.IsNullOrEmpty(request.ParkID))
            {
                filter = Builders<XTDVIPParkingArea>.Filter.And(filter, Builders<XTDVIPParkingArea>.Filter.Where(x => x.ParkID == request.ParkID));
            }
            if (request.AreaID.HasValue && request.AreaID != 0)
            {
                filter = Builders<XTDVIPParkingArea>.Filter.And(filter, Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == request.AreaID));
            }
            var areas = await xtdVIPParkingAreaRepo.GetListAsync(filter, null, Builders<XTDVIPParkingArea>.Sort.Descending(x => x.CreateTime));
            if (areas == null || areas.Count <= 0)
            {
                return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                {
                    Code = 0,
                    Message = "没有可预约的车位区域"
                };
            }
            var area = areas.FirstOrDefault();
            #endregion
            #region 判断时间是否可预约
            if (area.StartTime.HasValue && now.Date < area.StartTime.Value)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "当前时间段不可预约"
                };
            }
            if (area.EndTime.HasValue && now.Date > area.EndTime.Value)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "当前时间段不可预约"
                };
            }
            if (area.TimePeriods != null && area.TimePeriods.Count > 0)
            {
                var isPass = false;
                TimeSpan nowSpan = now.TimeOfDay;
                foreach (var item in area.TimePeriods)
                {
                    if (item.StartTime <= nowSpan && item.EndTime > nowSpan)
                    {
                        isPass = true;
                        break;
                    }
                }
                if (!isPass)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "当前时间段不可预约"
                    };
                }
            }
            #endregion
            #region 判断是否有正在预约的订单
            if (await xtdParkingReservationOrderRepo.ExistsAsync(x => x.MallID == request.Mallid && x.UserId == UID &&
            (x.Status == XTDParkingReservationOrderStatus.Reservation || x.Status == XTDParkingReservationOrderStatus.Enter)))
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "有正在进行中的预约"
                };
            }
            #endregion
            #region 判断次数
            var startTime = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            var endTime = startTime.AddDays(1);
            if ((await xtdParkingReservationOrderRepo.CountAsync(x => x.MallID == request.Mallid && x.UserId == UID && (x.Status == XTDParkingReservationOrderStatus.Success || x.Status == XTDParkingReservationOrderStatus.Overtime)
            && x.ReservationTime >= startTime && x.ReservationTime < endTime)) >= area.ReservationLimit)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "今日预约次数已达上限"
                };
            }
            #endregion
            #region 无车位
            if (!area.IsOpenReservation)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "预约车位已满"
                };
            }
            if (area.Inventory <= 0)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "预约车位已满"
                };
            }
            #endregion
            #region 判断是否符合
            if (area.MallCardTypes != null && area.MallCardTypes.Count >= 0)
            {
                if (!area.MallCardTypes.Exists(x => x.ID == cardRes.Data.CardTypeID))
                {
                    return new ContractModel.ResponseModel<VIPParkingAreaModel>()
                    {
                        Code = 0,
                        Message = $"仅限{string.Join("", area.MallCardTypes.Select(x => x.Name).ToList())}预约"
                    };
                }
            }
            #endregion
            #region 扣减车位
            area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == area.ID&&x.Inventory>=1),
                Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, -1).Inc(x => x.ReservationCount, 1));
            #endregion
            #region 创建预订单
            //获取区域
            var order = new XTDParkingReservationOrder()
            {
                MallID = request.Mallid,
                UserId = UID,
                CardId = cardRes.Data.ID,
                CardNo = cardRes.Data.CardNo,
                CardName = cardRes.Data.CardTitle,
                UserName = userRes.Data.UserName,
                Mobile = userRes.Data.Mobile,
                AreaID = area.ID,
                ParkID = area.ParkID,
                ParkAreaCode = area.ParkAreaCode,
                OrderNo = Guid.NewGuid().ToString(),
                PlateNo = request.PlateNo,
                ReservationBonus = area.ReservationBonus,
                ReservationTime = DateTime.Now,
                FailureTime = DateTime.Now.AddSeconds(area.ReservedDuration),
                Status = XTDParkingReservationOrderStatus.None,
                ReduceFeeStatus = area.ReservationBonus > 0 ? ReduceFeeStatus.UnReduce : ReduceFeeStatus.UnKnow,
                Log = new List<XTDParkingReservationOrderLog>() {
                  new XTDParkingReservationOrderLog(){
                    Operation="申请预约",
                    UpdateTime=DateTime.Now,
                    Updator=cardRes.Data.CardNo
                  }
                }
            };
            var result = xtdParkingReservationOrderRepo.InsertAsync(order);
            #endregion
            #region 扣减积分
            if (order.ReservationBonus > 0)
            {
                var modifyBonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                {
                    Bonus = -order.ReservationBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    BonusTime = DateTime.Now,
                    CreatorID = order.UserId,
                    Creator = order.UserName,
                    MallID = order.MallID,
                    Reason = "VIP车位预约",
                    UserID = order.UserId,
                    Cost = 0,
                    Pwd = "",
                    RefID = order.OrderNo
                });
                if (modifyBonusRes.Code == 1)
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                        Builders<XTDParkingReservationOrder>.Update.Set(x => x.ReduceFeeStatus, ReduceFeeStatus.Reduced)
                        .Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = "扣减积分成功",
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }));
                }
                else
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                        Builders<XTDParkingReservationOrder>.Update.Set(x => x.ReduceFeeStatus, ReduceFeeStatus.Failed)
                        .Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = "扣减积分失败",
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }).Set(x => x.Status, XTDParkingReservationOrderStatus.Close));
                    #region 归还车位
                    area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == area.ID),
                     Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                    #endregion
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = modifyBonusRes.Message
                    };
                }
            }
            #endregion
            #region 调用第三方接口下单
            var outTime = "";
            try
            {
                var config_mallid_res = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.Mallid,
                    ConfigKey = "ParkingReserve_OutTime"
                });
                if (config_mallid_res.Code==1&& config_mallid_res.Data!=null)
                {
                    outTime = config_mallid_res.Data.ConfigValue;
                }
            }
            catch (Exception ex)
            {
                outTime = "";
            }
           
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "ParkingReserve",
                MallID = request.Mallid == 10232 ? 10764 : request.Mallid,
                Args = new List<string>() {
                   Newtonsoft.Json.JsonConvert.SerializeObject(new {
                       ParkId=area.ParkID,
                       PlateNo=request.PlateNo,
                       EnterTime=order.ReservationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                       OutTime =string.IsNullOrEmpty(outTime)?order.ReservationTime.AddHours(2).ToString("yyyy-MM-dd HH:mm:ss"):outTime,
                       failureTime=order.FailureTime.ToString("yyyy-MM-dd HH:mm:ss"),
                       ParkSpace=order.ParkAreaCode,
                       UserName=userRes.Data.UserName??userRes.Data.NickName,
                       Mobile=order.Mobile
                   })
                },
            });
            if (res.Code != 1)
            {
                await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                     Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                     Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                     {
                         Operation = "调用第三方预约接口失败" + res.Message,
                         UpdateTime = DateTime.Now,
                         Updator = "",
                         Remarks = "第三方返回值：" + res.Data
                     }).Set(x => x.Status, XTDParkingReservationOrderStatus.Close));
                #region 归还车位
                area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == area.ID),
                 Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                #endregion
                #region 退还积分
                await ReservationParkingPlaceReturnBonus(order, "VIP车位预约失败退还积分", "fail");
                #endregion
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "车位预约失败"
                };
            }
            else
            {
                var resCode = res.Data.GetJsonString("resCode");
                var resMsg = res.Data.GetJsonString("resMsg");
                var orderNo = res.Data.GetJsonString("data").GetJsonString("orderNo");
                if (resCode != "0" || string.IsNullOrEmpty(orderNo))
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                    Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                    Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                    {
                        Operation = "调用第三方预约接口失败" + resMsg,
                        UpdateTime = DateTime.Now,
                        Updator = "",
                        Remarks = "第三方返回值：" + res.Data
                    }).Set(x => x.Status, XTDParkingReservationOrderStatus.Close));
                    #region 归还车位
                    area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == area.ID),
                     Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                    #endregion
                    await ReservationParkingPlaceReturnBonus(order, "VIP车位预约失败退还积分", "fail");
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "车位预约失败"
                    };
                }
                await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                   Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                   Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                   {
                       Operation = "调用第三方预约接口成功",
                       UpdateTime = DateTime.Now,
                       Updator = "",
                       Remarks = "第三方返回值：" + res.Data
                   }).Set(x => x.Status, XTDParkingReservationOrderStatus.Reservation).Set(x => x.ThirdOrderNo, orderNo));
            }
            #endregion
            return new ContractModel.ResponseModel();
        }
        /// <summary>
        /// 退积分
        /// </summary>
        /// <param name="order"></param>
        /// <param name="Reason"></param>
        /// <param name="refRemarks"></param>
        /// <returns></returns>
        private static async Task ReservationParkingPlaceReturnBonus(XTDParkingReservationOrder order, string Reason, string refRemarks)
        {
            if (order.ReservationBonus > 0)
            {
                var modifyBonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                {
                    Bonus = order.ReservationBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    BonusTime = DateTime.Now,
                    CreatorID = order.UserId,
                    Creator = order.UserName,
                    MallID = order.MallID,
                    Reason = Reason,
                    UserID = order.UserId,
                    Cost = 0,
                    Pwd = "",
                    RefID = refRemarks + order.OrderNo,
                });
                if (modifyBonusRes.Code == 1)
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter
                        .Where(x => x.ID == order.ID), Builders<XTDParkingReservationOrder>.Update.Set(x => x.ReduceFeeStatus, ReduceFeeStatus.Returned)
                        .Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = Reason + ":退还积分成功",
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }));
                }
                else
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                        Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                        Builders<XTDParkingReservationOrder>.Update.Set(x => x.ReduceFeeStatus, ReduceFeeStatus.Returned).Push(x => x.Log, new XTDParkingReservationOrderLog()
                        {
                            Operation = Reason + ":退还积分失败:" + modifyBonusRes.Message,
                            UpdateTime = DateTime.Now,
                            Updator = ""
                        }));
                }

            }
        }
        /// <summary>
        /// 预约记录
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<ParkingReservationOrderModel>>> GetReservationOrder(ReservationOrderRequest request, long UID)
        {
            var filter = Builders<XTDParkingReservationOrder>.Filter.Where(x => x.MallID == request.Mallid && x.UserId == UID && x.Status != XTDParkingReservationOrderStatus.None && x.Status != XTDParkingReservationOrderStatus.Close);
            var orders = await xtdParkingReservationOrderRepo.GetListAsync(filter, null, Builders<XTDParkingReservationOrder>.Sort.Descending(x => x.ReservationTime));
            var result = orders.Select(item => new ParkingReservationOrderModel()
            {
                ReservationTime = item.ReservationTime,
                FailureTime = item.FailureTime,
                Status = item.Status,
                PlateNo = item.PlateNo,
                ID = item.ID,
                CancelReason = item.Status == XTDParkingReservationOrderStatus.Cancel ? item.CancelReason : item.AdminCancelReason
            }).ToList();
            return new ContractModel.ResponseModel<List<ParkingReservationOrderModel>>()
            {
                Data = result
            };
        }
        /// <summary>
        /// 取消预约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> CancelReservationParkingPlace(CancelReservationParkingPlaceRequest request)
        {
            var order = await xtdParkingReservationOrderRepo.GetAsync(x => x.ID == request.OrderId);
            if (order == null || string.IsNullOrEmpty(order.ThirdOrderNo))
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            if (order.Status == XTDParkingReservationOrderStatus.AdminCancel || order.Status == XTDParkingReservationOrderStatus.Cancel)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "该预约已取消，请勿重复操作"
                };
            }
            if (order.Status != XTDParkingReservationOrderStatus.Reservation)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "该预约无法执行取消预约操作"
                };
            }
            #region 调用第三方接口取消预约
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Method = "CancelParkingReserve",
                MallID = request.Mallid == 10232 ? 10764 : request.Mallid,
                Args = new List<string>() {
                   order.ThirdOrderNo,
                   order.ParkID
                },
            });
            if (res.Code != 1)
            {
                await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                     Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                     Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                     {
                         Operation = "调用第三方取消预约接口失败" + res.Message,
                         UpdateTime = DateTime.Now,
                         Updator = "",
                         Remarks = "第三方返回值：" + res.Data
                     }));
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "取消车位预约失败"
                };
            }
            else
            {
                var resCode = res.Data.GetJsonString("resCode");
                var resMsg = res.Data.GetJsonString("resMsg");
                if (resCode != "0")
                {
                    await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                    Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                    Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                    {
                        Operation = "调用第三方取消预约接口失败" + resMsg,
                        UpdateTime = DateTime.Now,
                        Updator = "",
                        Remarks = "第三方返回值：" + res.Data
                    }));
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "车位预约失败"
                    };
                }
                await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                   Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID),
                   Builders<XTDParkingReservationOrder>.Update.Push(x => x.Log, new XTDParkingReservationOrderLog()
                   {
                       Operation = "调用第三方取消预约接口成功",
                       UpdateTime = DateTime.Now,
                       Updator = "",
                       Remarks = "第三方返回值：" + res.Data
                   }).Set(x => x.Status, XTDParkingReservationOrderStatus.Cancel).Set(x => x.CancelReason, request.CancelReason));
                #region 归还车位
                await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == order.AreaID),
                 Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                #endregion
                await ReservationParkingPlaceReturnBonus(order, "VIP取消车位预约退还积分", "cancel");
                //推送订单到BI
                await SendOrderToBIAsync(order);
            }
            #endregion
            return new ContractModel.ResponseModel()
            {

            };
        }

        /// <summary>
        /// 添加测试车位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<long>> TestVIPParkingArea(BaseMallIdRequest request)
        {
            var area = new XTDVIPParkingArea()
            {
                MallID = request.Mallid,
                ParkID = "4878",
                ParkAreaCode = "4",
                ReservedDuration = 3900,
                ReservationBonus = 100,
                ReservationRule = "1.预定成功后的65分钟内，车辆可入场，65分钟内可无责取消，超过65分钟未到场即预约失效" +
                "2.单日最多两次预约" +
                "4.预约需支付100积分，履约离场后积分返还，如未到场不作退还，提前取消可退还积分" +
                "5.线上开放车位总数30个（线下3个车位作为机动车位不释放）" +
                "6.如存在进行中的订单，只在订单取消或结束后方可再次预约",
                MallCardTypes = new List<MallCardType>() {
                  new MallCardType(){
                     ID=466,
                     Name="绿卡"
                  }
                },
                Inventory = 30,
                InventoryCount = 30,
                ReservationCount = 0,
                ReservationLimit = 2,
            };
            await xtdVIPParkingAreaRepo.InsertAsync(area);
            return new ContractModel.ResponseModel<long>()
            {

                Data = area.ID
            };
        }
        /// <summary>
        /// 车辆进场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, ContractModel.ResponseModel>> ParkingReservationEnterExitNotify(EnterExitNotify request)
        {
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new
                MallExtentionConfigRequest
            {
                MallID = 10000,
                ConfigKey = "XTD_EnterExitNotify"
            });
            if (configRes.Code != 1 || configRes.Data == null || string.IsNullOrEmpty(configRes.Data.ConfigKey))
            {
                return new Tuple<bool, ContractModel.ResponseModel>(false, null);
            }
            else
            {
                var mallList = configRes.Data.ConfigValue.Split(',').ToList();
                if (mallList.Exists(x => x == request.MallID.ToString()))
                {
                    return new Tuple<bool, ContractModel.ResponseModel>(true, await ParkingEnterExitNotify(request));
                }
                else
                {
                    return new Tuple<bool, ContractModel.ResponseModel>(false, null);
                }
            }
        }
        /// <summary>
        /// 车辆进场通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> ParkingEnterExitNotify(EnterExitNotify request)
        {
            string lockKey = $"Custom:ParkingEnterExitNotify_{request.MallID}_{request.ParkAreaCode}_{request.PlateNo}_{request.Type}";
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, lockKey, TimeSpan.FromSeconds(5));
            if (!isLock)
            {
                return new ContractModel.ResponseModel() { Code = 1103, Message = "不能重复提交数据" };
            }
            if (string.IsNullOrWhiteSpace(request.ParkAreaCode) ||
                           string.IsNullOrWhiteSpace(request.PlateNo) ||
                           string.IsNullOrWhiteSpace(request.Time))
            {
                return new ContractModel.ResponseModel() { Code = 2, Message = "参数异常" };
            }
            if (!await xtdVIPParkingAreaRepo.ExistsAsync(o => o.ParkAreaCode == request.ParkAreaCode && o.MallID == request.MallID))
            {
                return new ContractModel.ResponseModel() { Code = 1101, Message = "没有找到相关预约区域" };
            }
            var order = await xtdParkingReservationOrderRepo.GetAsync(o => o.MallID == request.MallID
            && o.ParkAreaCode == request.ParkAreaCode && o.PlateNo == request.PlateNo,
            sortExp: o => o.ReservationTime, sortType: SortType.Descending);

            if (order == null || (order.Status != XTDParkingReservationOrderStatus.Reservation && order.Status != XTDParkingReservationOrderStatus.Enter))
            {
                return new ContractModel.ResponseModel() { Code = 1102, Message = "未找到匹配的预约订单" };
            }

            if (request.Type == 0 && order.Status != XTDParkingReservationOrderStatus.Enter)
            {
                return new ContractModel.ResponseModel() { Code = 1102, Message = "未找到匹配的预约订单" };
            }
            //处理预约操作
            switch (request.Type)
            {
                case 0:
                    order = await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                           Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID), Builders<XTDParkingReservationOrder>.Update.
                           Set(x => x.Status, XTDParkingReservationOrderStatus.Success).Set(x => x.LeaveTime, DateTime.Parse(request.Time))
                           .Push(x => x.Log, new XTDParkingReservationOrderLog()
                           {
                               Operation = "车辆出场",
                               UpdateTime = DateTime.Now,
                               Updator = "出入场通知"
                           }));
                    break;
                case 1:
                    order = await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                         Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID), Builders<XTDParkingReservationOrder>.Update.
                         Set(x => x.Status, XTDParkingReservationOrderStatus.Enter).Set(x => x.EnterTime, DateTime.Parse(request.Time))
                         .Push(x => x.Log, new XTDParkingReservationOrderLog()
                         {
                             Operation = "车辆入场",
                             UpdateTime = DateTime.Now,
                             Updator = "出入场通知"
                         }));
                    break;
            }
            if (request.Type == 0) //出场退积分
            {
                #region 归还车位
                var area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == order.AreaID),
                 Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1));
                #endregion
                await ReservationParkingPlaceReturnBonus(order, "VIP车位预约出场退还积分", "leave");
                //推送订单到BI
                await SendOrderToBIAsync(order);
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 车场预约订单处理
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> ParkingReservationOrderJob(BaseRequest request)
        {
            //查询所有已预约且逾期的订单
            var orderList = await xtdParkingReservationOrderRepo.GetListAsync(x =>
             x.Status == XTDParkingReservationOrderStatus.Reservation && x.FailureTime < DateTime.Now.AddMinutes(-1));
            foreach (var item in orderList)
            {
                var order = await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Status == XTDParkingReservationOrderStatus.Reservation,
                    Builders<XTDParkingReservationOrder>.Update.Set(x => x.Status, XTDParkingReservationOrderStatus.Overtime).Push(x => x.Log, new XTDParkingReservationOrderLog()
                    {
                        Operation = "预约订单超时",
                        UpdateTime = DateTime.Now,
                        Updator = "系统功能"
                    }));
                if (order != null)
                {
                    //归还车位
                    #region 归还车位
                    await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter
                        .Where(x => x.ID == order.AreaID),
                     Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1).Inc(x => x.ReservationCount, -1));
                    #endregion
                }
                //推送订单到BI
                await SendOrderToBIAsync(order);
            }
            return new ContractModel.ResponseModel() { };
        }

        /// <summary>
        /// 推送订单到BI
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task<ContractModel.ResponseModel<string>> SendOrderToBIAsync(XTDParkingReservationOrder order)
        {
            //推送订单到BI
            return await parkingReservationService.Value.SendOrderToBIAsync(ConvertToParkingReservationOrder(order), order.Status.GetDesc());
        }

        private static Entity.Parking.ParkingReservationOrder ConvertToParkingReservationOrder(XTDParkingReservationOrder order)
        {
            return new Entity.Parking.ParkingReservationOrder()
            {
                MallID = order.MallID,
                OrderNo = order.OrderNo,
                CardNo = order.CardNo,
                Mobile = order.Mobile,
                PlateNo = order.PlateNo,
                AreaCode = order.ParkAreaCode,
                CreateTime = order.ReservationTime,
                ReservationTime = order.ReservationTime,
                EnterTime = order.EnterTime,
                LeaveTime = order.LeaveTime,
            };
        }
        /// <summary>
        /// 手动处理
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> ManualEndParkingReservationOrder(ManualEndRequest request)
        {
            var order = await xtdParkingReservationOrderRepo.GetAsync(o => o.MallID == request.Mallid && o.ID == request.OrderId, readPreference: ReadPreference.Primary);
            if (order == null)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "未找到匹配的预约订单" };
            }
            var oldStatus = order.Status;
            if (order.AdminOperation == null)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "未找到匹配的预约订单" };
            }
            if (order.AdminOperation.Operator != request.Operator || order.AdminOperation.OperatorID != request.OperatorID || order.AdminOperation.OperatorTime != request.OperatorTime)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "未找到匹配的预约订单" };
            }
            if (order.Status != XTDParkingReservationOrderStatus.Enter && order.Status != XTDParkingReservationOrderStatus.Overtime)
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "订单状态异常" };
            }
            order = await xtdParkingReservationOrderRepo.FindOneAndUpdateAsync(
                          Builders<XTDParkingReservationOrder>.Filter.Where(x => x.ID == order.ID), Builders<XTDParkingReservationOrder>.Update.
                          Set(x => x.Status, XTDParkingReservationOrderStatus.Success)
                          .Push(x => x.Log, new XTDParkingReservationOrderLog()
                          {
                              Operation = "人工结单",
                              UpdateTime = DateTime.Now,
                              Updator = $"{request.Operator}【{request.OperatorID}】"
                          }));
            if (oldStatus == XTDParkingReservationOrderStatus.Enter)
            {
                #region 归还车位
                var area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(x => x.ID == order.AreaID),
                 Builders<XTDVIPParkingArea>.Update.Inc(x => x.Inventory, 1));
                #endregion
            }
            await ReservationParkingPlaceReturnBonus(order, "VIP车位预约人工结单退还积分", "OperatorLeave");
            //推送订单到BI
            await SendOrderToBIAsync(order);
            return new ContractModel.ResponseModel() { Code = 1 };
        }


        /// <summary>
        /// 车位预约 - 推送订单到BI
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> SendOrdersToBIAsync(long mallID, DateTime startTime, DateTime endTime, IEnumerable<XTDParkingReservationOrderStatus> status)
        {

            int pageIndex = 1;
            int getSize = 0;
            int targetSize = 10;

            do
            {
                var orders = await xtdParkingReservationOrderRepo.TupleList(o => o.MallID == mallID && o.ReservationTime >= startTime && o.ReservationTime <= endTime && status.Contains(o.Status), pageIndex: pageIndex, pageSize: targetSize);
                getSize = orders.Item1.Count;
                pageIndex++;

                //SendToBI
                foreach (var order in orders.Item1)
                {
                    await SendOrderToBIAsync(order);
                }
            } while (getSize == targetSize);

            return new ContractModel.ResponseModel<string>() { Code = 1 };
        }

        /// <summary>
        /// 车位预约 - 推送订单到BI
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> SendOrderToBIAsync(long mallID, long orderId)
        {
            var order = await xtdParkingReservationOrderRepo.GetAsync(o => o.MallID == mallID && o.ID == orderId);
            return await SendOrderToBIAsync(order);
        }
        /// <summary>
        /// 更新车位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<long>> TestUpdateVIPParkingArea(TestUpdateVIPParkingArea request)
        {
            var area = await xtdVIPParkingAreaRepo.FindOneAndUpdateAsync(Builders<XTDVIPParkingArea>.Filter.Where(
                x => x.ID == request.Id && x.MallID == request.MallID), Builders<XTDVIPParkingArea>.Update.Set(x => x.Inventory, request.Inventory));

            return new ContractModel.ResponseModel<long>()
            {

                Data = area.Inventory
            };
        }
        #endregion

        #region 即将清零积分显示
        /// <summary>
        /// 即将清零积分显示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<UserExpiredBounsPlanModel>> ExpiredBounsRecord(ExpiredBounsRecordRequest request)
        {
            //计算当年清零积分
            var now = DateTime.Now.AddMonths(6);
            var clearTime = new DateTime(now.Year, now.Month, now.Day, 22, 0, 0);
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsPlanAsync(new UserExpiredBounsPlanRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID,
                ClearPlanType = 0,
                ClearTime = clearTime
            });
            if (res.Code != 1)
            {
                return new ContractModel.ResponseModel<UserExpiredBounsPlanModel>()
                {
                    Code = res.Code,
                    Message = res.Message
                };
            }
            if (res.Data == null || res.Data.Count <= 0)
            {
                return new ContractModel.ResponseModel<UserExpiredBounsPlanModel>()
                {
                    Code = 0,
                    Message = "没有即将清零积分"
                };
            }
            var result = new UserExpiredBounsPlanModel();
            result.Plans = res.Data.Where(x => x.Bonus > 0).OrderBy(x => x.ClearTime).ToList();
            var activityPlan = result.Plans.FirstOrDefault(x => x.ClearPlanType == 2);
            var yearEndPlan = result.Plans.FirstOrDefault(x => x.ClearPlanType == 1);
            if (activityPlan != null)
            {
                result.RecentActivityBonus = activityPlan.Bonus;
                result.RecentActivityClearTime = activityPlan.ClearTime;
            }
            if (yearEndPlan != null)
            {
                result.YearEndClearBonus = yearEndPlan.Bonus;
                result.YearEndClearTime = yearEndPlan.ClearTime;
            }
            result.IsShowMore = result.Plans.Where(x => x.ClearPlanType == 2).Count() > 1 ? true : false;
            return new ContractModel.ResponseModel<UserExpiredBounsPlanModel>()
            {
                Data = result
            };
        }
        /// <summary>
        /// 获取即将清零积分总额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public static async Task<ContractModel.ResponseModel<double>> AllExpiredBouns(BaseMallIdUIDRequest request)
        {
            //计算当年清零积分
            var now = DateTime.Now.AddMonths(6);
            var clearTime = new DateTime(now.Year, now.Month, now.Day, 22, 0, 0);
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsPlanAsync(new UserExpiredBounsPlanRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID,
                ClearPlanType = 0,
                ClearTime = clearTime
            });
            if (res.Code != 1 || res.Data == null || res.Data.Count <= 0)
            {
                return new ContractModel.ResponseModel<double>()
                {
                    Data = 0,
                };
            }
            double result = 0;
            foreach (var item in res.Data)
            {
                result = result + item.Bonus;
            };
            return new ContractModel.ResponseModel<double>()
            {
                Data = result
            };

        }
        #endregion

        #region 券核销通知
        /// <summary>
        ///绿色聚合页
        /// </summary>
        private static MLong_CustomRepostory<XTDGreenPolymerization> xtdGreenPolymerizationRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDGreenPolymerization>>();
        private static MLong_CustomRepostory<XTDGreenCouponUseRecord> xtdGreenCouponUseRecordRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XTDGreenCouponUseRecord>>();
        /// <summary>
        /// 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(MQCouponUseNotifyRequest request)
        {
            //查询当前商场有没有配置
            var config = await xtdGreenPolymerizationRepo.GetAsync(x => x.MallID == request.Data.MallID);
            if (config == null)
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = 0,
                    Message = "该商场无可用活动"
                };
            }
            if (config.Coupons == null || config.Coupons.Count <= 0)
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = 0,
                    Message = "本商场的活动没有关联券"
                };
            }
            if (!config.Coupons.Exists(x => x.CVRID == request.Data.CVRID))
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = 0,
                    Message = "该券不参与活动"
                };
            }
            await xtdGreenCouponUseRecordRepo.InsertAsync(new XTDGreenCouponUseRecord()
            {
                UID = request.Data.UserID,
                CVRID = request.Data.CVRID,
                SendTime = request.Data.SendTime,
                CreateTime = DateTime.Now,
                Data = Newtonsoft.Json.JsonConvert.SerializeObject(request.Data),
                MallID = request.Data.MallID
            });
            return new ContractModel.MQ.MQNoResultResponse();
        }
        /// <summary>
        /// 获取绿色聚合页配置
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<XTDGreenPolymerizationModel>> GetGreenPolymerizationConfig(BaseMallIdUIDRequest request)
        {
            var config = await xtdGreenPolymerizationRepo.GetAsync(x => x.MallID == request.Mallid);
            if (config == null)
            {
                return new ContractModel.ResponseModel<XTDGreenPolymerizationModel>()
                {
                    Code = 0,
                    Message = "无相关活动"
                };
            }
            var couponUseCount = await xtdGreenCouponUseRecordRepo.CountAsync(x => x.MallID == request.Mallid && x.UID == request.UID);
            var result = new XTDGreenPolymerizationModel()
            {
                BannerLink = config.Banner?.JumpUrl ?? "",
                BannerPicture = config.Banner?.Picture ?? "",
                BannerTitle = config.Banner?.Title ?? "",
                RewardLink = config.RewardLink,
                DoubleGraphicTemplates = config.DoubleGraphicTemplates?.Select(item => new ContractModel.XTD.GraphicTemplateInfo()
                {
                    Title = item.Title,
                    Picture = item.Picture,
                    Link = item.JumpUrl
                }).ToList() ?? new List<ContractModel.XTD.GraphicTemplateInfo>(),
                SingleGraphicTemplates = config.SingleGraphicTemplates?.Select(item => new ContractModel.XTD.GraphicTemplateInfo()
                {
                    Title = item.Title,
                    Picture = item.Picture,
                    Link = item.JumpUrl

                }).ToList() ?? new List<ContractModel.XTD.GraphicTemplateInfo>(),
                CouponUseCount = couponUseCount,
            };
            return new ContractModel.ResponseModel<XTDGreenPolymerizationModel>()
            {
                Data = result
            };
        }
        #endregion

        #region 黑卡配置页
        /// <summary>
        /// 获取单个组件配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<XTDBlackCardPageConfig>> GetBlackCardInfo(BaseMallIdRequest request, long userId)
        {
            var pageConfig = await xtdComponentsRepo.GetComponents(request.Mallid, "XTD_BlackCard_Page_Config");
            if (pageConfig == null)
            {
                return new ContractModel.ResponseModel<XTDBlackCardPageConfig>()
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            var pageConfigObject = Newtonsoft.Json.JsonConvert.DeserializeObject<XTDBlackCardPageConfig>(pageConfig.ComponentContent);
            //查询配置
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "XTD_BlackCard_Config",
                MallID = request.Mallid
            });
            if (config != null && config.Code == 1 && !string.IsNullOrEmpty(config.Data.ConfigValue))
            {
                var configObject = Newtonsoft.Json.JsonConvert.DeserializeObject<BlackCardInfo>(config.Data.ConfigValue);
                if (configObject.CardID.HasValue)//黑卡ID
                {
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = userId,
                    });
                    if (cardRes.Code == 1 && configObject.CardID == cardRes.Data.CardTypeID)
                    {
                        pageConfigObject.IsBlackCard = true;
                    }
                    if (configObject.TagID.HasValue)
                    {
                        var tagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new GetMemberTagByUserIDRequest()
                        {
                            MallID = request.Mallid,
                            UserID = userId,
                        });
                        if (tagRes.Code == 1 && tagRes.Data.MemberTagList != null && tagRes.Data.MemberTagList.Exists(x => x.ID == configObject.TagID))
                        {
                            pageConfigObject.IsShowMark = true;
                        }
                    }
                }

            }
            return new ContractModel.ResponseModel<XTDBlackCardPageConfig>()
            {
                Data = pageConfigObject
            };
        }
        /// <summary>
        /// 验证黑卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>

        public static async Task<ContractModel.ResponseModel<CheckBlackCard>> CheckBlackCard(BaseMallIdRequest request, long userId)
        {
            //查询配置
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "XTD_BlackCard_Config",
                MallID = request.Mallid
            });
            var result = new CheckBlackCard()
            {
                IsBlackCard = false
            };
            if (config != null && config.Code == 1 && !string.IsNullOrEmpty(config.Data.ConfigValue))
            {
                var configObject = Newtonsoft.Json.JsonConvert.DeserializeObject<BlackCardInfo>(config.Data.ConfigValue);
                if (configObject.CardID.HasValue)//黑卡ID
                {
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                    {
                        MallID = request.Mallid,
                        UserID = userId,
                    });
                    if (cardRes.Code == 1 && configObject.CardID == cardRes.Data.CardTypeID)
                    {
                        #region  获取升级成黑卡的时间
                        result.IsBlackCard = true;
                        var gradeRecordRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new GetGradeRecordRequest()
                        {
                            MallID = request.Mallid,
                            UserID = userId
                        });
                        if (gradeRecordRes.Code != 1)
                        {
                            return new ContractModel.ResponseModel<CheckBlackCard>()
                            {
                                Code = gradeRecordRes.Code,
                                Message = gradeRecordRes.Message
                            };
                        }
                        if (gradeRecordRes.Data == null || gradeRecordRes.Data.Count < 0)
                        {
                            result.UpgradeTime = cardRes.Data.CreateTime;
                        }
                        else
                        {
                            var gradeRecordData = gradeRecordRes.Data.OrderByDescending(x => x.CreateTime).ToList();
                            if (gradeRecordData[0].CardTypeAfterID == configObject.CardID)
                            {
                                result.UpgradeTime = gradeRecordData[0].CreateTime;
                            }
                            else
                            {
                                result.IsBlackCard = false;
                            }
                        }
                        #endregion

                        #region  是否荣耀黑卡

                        if (configObject.TagID.HasValue && result.IsBlackCard)
                        {
                            var tagRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new GetMemberTagByUserIDRequest()
                            {
                                MallID = request.Mallid,
                                UserID = userId,
                            });
                            if (tagRes.Code == 1 && tagRes.Data.MemberTagList != null && tagRes.Data.MemberTagList.Exists(x => x.ID == configObject.TagID))
                            {
                                result.IsGloryBlackCard = true;
                            }
                        }

                        #endregion
                    }
                }
            }
            return new ContractModel.ResponseModel<CheckBlackCard>()
            {
                Data = result
            };
        }
        #endregion
        #region 定制升降级规则
        /// <summary>
        /// 定制升降级规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<CardRuleConfigModel>>> GetCardRuleConfig(BaseMallIdRequest request)
        {
            var pageConfig = await xtdComponentsRepo.GetComponents(request.Mallid, "XTD_Card_Rule_Config");
            if (pageConfig != null && !string.IsNullOrEmpty(pageConfig.ComponentContent))
            {
                return new ContractModel.ResponseModel<List<CardRuleConfigModel>>()
                {
                    Data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CardRuleConfigModel>>(pageConfig.ComponentContent)
                };

            }
            return new ContractModel.ResponseModel<List<CardRuleConfigModel>>()
            {
                Data = new List<CardRuleConfigModel>()
            };
        }
        #endregion

        #region 岭南天地 企点客服数据推送
        /// <summary>
        /// 腾讯企点，更新企点客户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<string>>> SetQiDianCustInfo(SetQiDianCustInfoRequest request)
        {
            if (request.Channel != "9" && request.Channel != "11")
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "通道错误"
                };
            }
            #region 获取自定义参数
            if (string.IsNullOrEmpty(request.CID))
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "未获取到C端用户"
                };
            }
            var miniProgramRes = request.CID.Split('|');
            if (miniProgramRes == null || miniProgramRes.Length != 2)
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "C端用户解析异常"
                };
            }
            var GetQiDianNonCustInfoRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {

                Method = "GetQiDianNonCustInfo",
                Args = miniProgramRes.ToList(),
                MallID = request.Mallid
            });
            if (GetQiDianNonCustInfoRes.Code != 1)
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "获取自定义参数失败"
                };
            }
            var userdef = GetQiDianNonCustInfoRes.Data.GetJsonString($"{miniProgramRes[1]}.userdef");
            if (string.IsNullOrEmpty(userdef))
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "未获取到自定义参数"
                };
            }
            var userdefArgs = userdef.Split('-');
            if (userdefArgs == null || userdefArgs.Length != 2)
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = "自定义参数解析异常"
                };
            }
            #endregion
            #region 获取用户信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = long.Parse(userdefArgs[0]),
                UID = long.Parse(userdefArgs[1])
            });
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel<List<string>>()
                {
                    Code = 0,
                    Message = $"获取用户信息失败:{userRes.Message}"
                };
            }
            #endregion
            #region 获取会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = long.Parse(userdefArgs[0]),
                UserID = long.Parse(userdefArgs[1])
            });
            #endregion
            var userInfo = new List<string>() {
              userRes.Data.CreateTime.ToString("yyyy-MM-dd"),
              cardRes?.Data?.Bonus.ToString()??"",
              cardRes?.Data?.CardTitle??"",
              userRes.Data.Mobile,
              cardRes?.Data?.CardNo??"",
              userdefArgs[1]
            };
            var _ = Task.Run(async () =>
            {
                #region 获取cust_id
                var GetQiDianCuinBySocialAccountRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {

                    Method = "GetQiDianCuinBySocialAccount",
                    Args = miniProgramRes.ToList(),
                    MallID = request.Mallid
                });
                if (GetQiDianCuinBySocialAccountRes.Code == 1)
                {
                    var cust_id = GetQiDianCuinBySocialAccountRes.Data.GetJsonString($"data.cust_id");
                    if (!string.IsNullOrEmpty(cust_id))
                    {
                        var setQiDianCustInfoRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                        {

                            Method = "SetQiDianCustInfo",
                            Args = new List<string>() {
                            cust_id,
                            userInfo[0],
                            userInfo[1],
                            userInfo[2],
                            userInfo[3],
                            userInfo[4],
                            userInfo[5],
                            },
                            MallID = request.Mallid
                        });
                    }
                }
                #endregion
            });
            userInfo.Add(userRes.Data.NickName);
            return new ContractModel.ResponseModel<List<string>>() { Data = userInfo };
        }
        #endregion

        #region 绿色能量值
        /// <summary>
        /// 规则引擎
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQMarketingRule(MQMarketingRuleActiveRequest request)
        {
            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<MQMarketingRuleActiveModel, ContractModel.ResponseModel<BizResultResponse>>("/XTD/MQ/MarketingRule", request.Data);
            if (result.Code == 1 && result.Data.bizCode == 1)
            {
                return new MQNoResultResponse()
                {
                    Code = 1
                };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = result.Data.msg
                };
            }
        }
        #endregion

        #region style Ⅱ 券核销
        /// <summary>
        /// 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify_InviteNew(MQCouponUseNotifyRequest request)
        {
            var result = await APIClientV3.GetInstance(HttpClientServiceName.Customv3_Service).DoPost<MQCouponUseNotifyModel, ContractModel.ResponseModel<BizResultResponse>>("/XTD/StyleInviteNew/UseCoupon", request.Data);
            if (result.Code == 1 && result.Data.bizCode == 1)
            {
                return new MQNoResultResponse()
                {
                    Code = 1
                };
            }
            else
            {
                return new MQNoResultResponse()
                {
                    Code = 0,
                    Message = result.Message ?? result.Data.msg
                };
            }
        }
        #endregion

        #region 保级数据同步
        /// <summary>
        /// 会员保级成功事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQGradeRetain(MQGradeRetainRequest request)
        {
            try
            {
                if (request.Data.UserID == 0)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "无此会员信息" };
                }
                var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID
                });
                //Func<int, string> getGradeType = (o) =>
                //{
                //    switch (o)
                //    {
                //        case 0: return "升级";
                //        case 1: return "降级";
                //        case 2: return "保级";
                //    }
                //    return "未知";
                //};
                //Func<GradeChangeType?, string> getGradeChangeType = (o) =>
                //{
                //    if (o.HasValue)
                //    {
                //        switch (o)
                //        {
                //            case GradeChangeType.AutoGrade: return "自动升降级";
                //            case GradeChangeType.ManualAdjust: return "手工调整";
                //        }
                //    }
                //    return "未知";
                //};
                Dictionary<string, string> eventData = new Dictionary<string, string>()
                {
                    { "time", request.Data.ExecutionTime.ToString("yyyy-MM-dd HH:mm:ss")},
                    { "member_card_id",mallcardRes.Data.CardNo},
                    { "mobile",mallcardRes.Data.Mobile},
                    { "card_grade_type","保级" },
                    { "card_type",request.Data?.TargetCardTitle},
                    { "card_type_before",request.Data?.CurCardTitle},
                    //{ "grade_rule_desc",request.Data.Desc},
                    //{ "grade_rule_id",request.Data.GradeChangeRuleID.ToString()},
                    { "grade_rule_type","自动升降级"}
                };
                string unique_id = eventData.ToJson().MD5Encrypt();
                //if (string.IsNullOrEmpty(unique_id))
                //{eventData.ToJson().MD5Encrypt();5Encrypt();
                //}
                eventData.Add("unique_id", unique_id);
                var data = new
                {
                    EventType = 502002,
                    EventData = HttpUtility.UrlEncode(eventData.ToJson(), Encoding.UTF8)
                };
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "EventDataImport",
                    Args = new List<string>()
                         {
                           data.ToJson()
                         }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion
    }
}

