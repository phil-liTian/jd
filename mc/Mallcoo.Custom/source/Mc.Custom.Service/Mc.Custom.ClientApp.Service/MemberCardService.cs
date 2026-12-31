using Mc.Custom.ClientApp.Repository.QROpenMallCard;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.QROpenMallCard;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class MemberCardService
    {
        private static string qrDesKey = "D~p_(&%K";
        const string SendGiftRedisLockKey = "QROpenSendGift_RedisLockKey_Use_";
        const string ExMallConfig_IMSMarketingRuleChangeMallcardLevel_PlanIds = "IMS_ChangeMallcardLevel_PlanIds";
        const string ExMallConfig_IMSMarketingRuleChangeMallcardLevel_MallcardChangeDic = "IMS_ChangeMallcardLevel_MallcardChangeDic";
        /// <summary>
        /// 获取锁的间隔时间(毫秒)
        /// </summary>
        const int SendGiftRedisLockWaitTime = 50;
        private static QROpenMallCardInfoRepo qrOpenMallCardInfoRepo => RepositoryContainer.Resolve<QROpenMallCardInfoRepo>();
        private static QROpenMallCardSendGiftConfigRepo qrOpenMallCardSendGiftConfigRepo => RepositoryContainer.Resolve<QROpenMallCardSendGiftConfigRepo>();
        private static QROpenMallCardSendGiftRecordRepo qrOpenMallCardSendGiftRecordRepo => RepositoryContainer.Resolve<QROpenMallCardSendGiftRecordRepo>();
        /// <summary>
        /// 获取二维码信息
        /// </summary>
        /// <param name="q">qrdata</param>
        /// <param name="a">mac</param>
        public async static Task<QROpenMallCardInfo> GetCardNoQROpenByCard(long MallID, string q)
        {
            string[] cardCodes = new string[2];
            try
            {
                var cardCode = Mc.Web.Util.Common.DesDecrypt(q, qrDesKey);
                cardCodes[0] = cardCode.Substring(0, cardCode.Length - 8);
                cardCodes[1] = cardCode.Substring(cardCode.Length - 8);
            }
            catch
            {
                return null;
            }
            var card = await qrOpenMallCardInfoRepo.GetAsync(o => o.MallID == MallID && o.CardNo == cardCodes[0]);
            if (card != null && card.salt1 == cardCodes[1])
            {
                //if (request.a == Mc.Web.Util.Common.StrToMd5(request.q + card.salt2))
                //{
                return card;
                //}
            }
            return null;
        }

        public async static Task<ContractModel.ResponseModel<bool>> CheckMallCard(CheckMallCardRequest request)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardStatusAsync(new ClientUser.Service.ContractModel.GetMallCardStatusRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (res.Code != 0)
            {
                return new ContractModel.ResponseModel<bool>() { Code = 1, Data = res.Data, Message = res.Message };
            }
            return new ContractModel.ResponseModel<bool>() { Code = res.Code, Data = res.Data, Message = res.Message };
        }

        #region 开卡送礼

        /// <summary>
        /// 获取二维码信息
        /// </summary>
        /// <param name="mallId">c</param>
        /// <param name="q">qrdata</param>
        public async static Task<QROpenMallCardSendGiftRecord> GetSendGiftRecordByQR(long mallId, string q)
        {
            string[] vCodeData;
            try
            {
                byte[] bytes = new byte[q.Length / 2];
                //十六进制转回base64
                for (int i = 0; i < q.Length; i += 2)
                {
                    bytes[i / 2] = Convert.ToByte(q.Substring(i, 2), 16);
                }
                var base64 = Encoding.UTF8.GetString(bytes);
                var vCodeDes = Mc.Web.Util.Common.DesDecrypt(base64, qrDesKey);
                vCodeData = vCodeDes.Split('_');
            }
            catch
            {
                return null;
            }
            var record = await qrOpenMallCardSendGiftRecordRepo.GetAsync(o => o.MallID == mallId && o.VCode == vCodeData[1] && o.Salt1 == vCodeData[2]);
            if (record != null)
            {
                //if (request.a == Mc.Web.Util.Common.StrToMd5(request.q + card.salt2))
                //{
                return record;
                //}
            }
            return null;
        }

        /// <summary>
        /// 获取二维码信息
        /// </summary>
        /// <param name="mallId">c</param>
        /// <param name="q">qrdata</param>
        public async static Task<QROpenMallCardSendGiftConfig> GetSendGiftConfigByQR(long mallId, string q)
        {
            string[] vCodeData;
            long configId;
            try
            {
                byte[] bytes = new byte[q.Length / 2];
                //十六进制转回base64
                for (int i = 0; i < q.Length; i += 2)
                {
                    bytes[i / 2] = Convert.ToByte(q.Substring(i, 2), 16);
                }
                var base64 = Encoding.UTF8.GetString(bytes);
                var vCodeDes = Mc.Web.Util.Common.DesDecrypt(base64, qrDesKey);
                vCodeData = vCodeDes.Split('_');
                long.TryParse(vCodeData[0], out configId);
            }
            catch
            {
                return null;
            }
            DateTime now = DateTime.Now;
            var config = await qrOpenMallCardSendGiftConfigRepo.GetAsync(o => o.MallID == mallId && o.ID == configId && o.Status == Enum.BasicStatus.Active && o.StartTime <= now && o.EndTime >= now && o.QRData == q);
            if (config != null)
            {
                //if (request.a == Mc.Web.Util.Common.StrToMd5(request.q + card.salt2))
                //{
                return config;
                //}
            }
            return null;
        }

        /// <summary>
        /// 获取开卡送礼配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<QROpenMallCardSendGiftConfig> GetSendGiftConfigAsync(long mallId, long id)
        {
            DateTime now = DateTime.Now;
            return await qrOpenMallCardSendGiftConfigRepo.GetAsync(o => o.MallID == mallId && o.ID == id && o.Status == Enum.BasicStatus.Active && o.StartTime <= now && o.EndTime >= now && o.IsDel == false);
        }

        public static async Task<ResponseModel> QROpenSendGiftCheck(long mallId, int t, string q)
        {
            switch (t)
            {
                case 1:
                    var config = await MemberCardService.GetSendGiftConfigByQR(mallId, q);
                    if (config == null || config.ID == 0)
                    {
                        return new ResponseModel() { Code = 0, Message = "无效的二维码" };
                    }
                    if (config.OpenNum >= config.Num)
                    {
                        return new ResponseModel() { Code = 0, Message = "活动名额已满" };
                    }
                    return new ResponseModel() { Code = 1 };
                case 0:
                    var record = await MemberCardService.GetSendGiftRecordByQR(mallId, q);
                    if (record == null || record.ConfigID == 0)
                    {
                        return new ResponseModel() { Code = 0, Message = "无效的二维码" };
                    }
                    else
                    {
                        if (record.IsUse == true)
                        {
                            return new ResponseModel() { Code = 2, Message = "此二维码已被使用" };
                        }
                        return new ResponseModel() { Code = 1 };
                    }
            }
            return new ResponseModel();
        }

        /// <summary>
        /// 通过开卡订阅处理开卡送礼
        /// </summary>
        /// <param name="mqData"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> QROpenSendGiftByMQOpenAsync(MQOpenOrBindingMallCardModel mqData)
        {
            if (!string.IsNullOrWhiteSpace(mqData.BusinessSourceData))
            {
                var _temp = mqData.BusinessSourceData.Split(',');
                if (_temp.Length == 2)
                {

                    string type = _temp[0];
                    string q = _temp[1];
                    //锁定
                    var redisKey = $"{SendGiftRedisLockKey}{mqData.MallID}_{q}";

                    if (await RedisLock(redisKey) == false)
                    {
                        return new MQOpenOrBindingMallCardResponse() { Code = -1, Message = "系统繁忙" };
                    }

                    //检查可用性
                    var checkRes = await QROpenSendGiftCheck(mqData.MallID, int.Parse(type), q);
                    if (checkRes.Code != 1)
                    {
                        return new MQOpenOrBindingMallCardResponse() { Code = checkRes.Code, Message = checkRes.Message };
                    }

                    QROpenMallCardSendGiftConfig config;
                    QROpenMallCardSendGiftRecord record;
                    switch (type)
                    {
                        case "1":
                            //通用码
                            config = await GetSendGiftConfigByQR(mqData.MallID, q);
                            record = new QROpenMallCardSendGiftRecord()
                            {
                                MallID = mqData.MallID,
                                ConfigID = config.ID,
                                IsUse = true,
                                UID = mqData.UID,
                                CardNo = mqData.CardNo,
                                Mobile = mqData.Mobile,
                                OpenTime = mqData.ApplyTime,
                            };
                            await qrOpenMallCardSendGiftRecordRepo.InsertAsync(record);
                            break;
                        case "0":
                            //唯一码
                            record = await GetSendGiftRecordByQR(mqData.MallID, q);
                            config = await GetSendGiftConfigAsync(mqData.MallID, record.ConfigID);
                            break;
                        default:
                            //解锁
                            await RedisUnLock(redisKey);
                            return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "不支持的类型" };
                    }
                    record.UID = mqData.UID;
                    record.CardNo = mqData.CardNo;
                    record.Mobile = mqData.Mobile;
                    await OpenSendGiftReward(config, record);
                    record.IsUse = true;
                    //更新参与人数
                    await qrOpenMallCardSendGiftConfigRepo.SendOneGift(config);
                    //保存记录
                    await qrOpenMallCardSendGiftRecordRepo.UpdateOneAsync(o => o.ID == record.ID && o.MallID == record.MallID, record);

                    //解锁
                    await RedisUnLock(redisKey);

                    return new MQOpenOrBindingMallCardResponse();
                }
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = "业务数据不正确" };
            }
            return new MQOpenOrBindingMallCardResponse();
        }

        private static async Task OpenSendGiftReward(QROpenMallCardSendGiftConfig config, QROpenMallCardSendGiftRecord record)
        {
            DateTime now = DateTime.Now;
            record.RewardTime = now;
            if (config.IsRewardBonus)
            {
                var modifyRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                {
                    Bonus = config.RewardBonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "邀请送积分",
                    BonusTime = now,
                    MallID = config.MallID,
                    UserID = record.UID,
                    RefID = $"QR-{record.MallID}-{record.ID}"
                });
                if (modifyRes.Code == 1)
                {
                    record.IsRewardBonusSuccess = true;
                    record.RewardBonus = modifyRes.Data.GetBonus;
                }
                else
                {
                    record.IsRewardBonusSuccess = false;
                }
            }
            if (config.IsRewardCoupon)
            {
                var rewardedCouponList = new List<Entity.RewardedCoupon>();
                for (int ruleIndex = 0; ruleIndex < config.CouponRuleList.Count; ruleIndex++)
                {
                    var couponRule = config.CouponRuleList[ruleIndex];
                    var rewardedCoupon = new Entity.RewardedCoupon
                    {
                        Count = couponRule.RewardCount,
                        Name = couponRule.Name,
                        PutID = couponRule.PutID,
                        RuleID = couponRule.RuleID,
                    };

                    var userCouponList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    for (int i = 0; i < couponRule.RewardCount; i++)
                    {
                        userCouponList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                        {
                            CardNo = record.CardNo,
                            Mobile = record.Mobile,
                            PICMID = couponRule.PutID,
                            UserID = record.UID,
                            TraceID = $"{record.ID}-{couponRule.PutID}-{i}",
                            BussinessID = record.ID.ToString(),
                        });
                    }
                    var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                    {
                        MallID = record.MallID,
                        ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Invitation,
                        IsAllSuccess = true,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                        UserList = userCouponList
                    });
                    if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        record.IsRewardCouponSuccess = true;
                        rewardedCoupon.CouponList = sendRes.Data.Select(e => new Entity.Coupon
                        {
                            ID = e.CVIID,
                            VCode = e.VCode,
                            EnableTime = e.EnableTime,
                            ExpiredTime = e.OverdueTime
                        }).ToList();

                        // 减库存
                        await qrOpenMallCardSendGiftConfigRepo.FindOneAndUpdateAsync(o => o.ID == config.ID, MongoDB.Driver.Builders<QROpenMallCardSendGiftConfig>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                    }
                    rewardedCouponList.Add(rewardedCoupon);
                }
                record.IsRewardCouponSuccess = rewardedCouponList.Count == config.CouponRuleList.Count;
                record.RewardCouponList = rewardedCouponList;
            }
            if (config.IsRewardGame)
            {
                var rewardLogList = new List<Entity.RewardLog>();

                var rewardedGameList = new List<Entity.RewardedGame>();
                foreach (var game in config.RewardGameList)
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
                        MallID = record.MallID,
                        UserID = record.UID
                    });
                    if (lotteryRes.Code == Lottery.Enum.Code.Success)
                    {
                        rewardedGameList.Add(rewardedGame);
                    }
                }
                record.IsRewardGameSuccess = rewardedGameList.Count == config.RewardGameList.Count;
                record.RewardGameList = rewardedGameList;
            }
        }

        #endregion

        #region Redis锁-单实例
        /// <summary>
        /// Redis上锁 - 仅单Redis实例时可用
        /// </summary>
        /// <param name="redisLockKey"></param>
        /// <returns></returns>
        private static async Task<bool> RedisLock(string redisLockKey)
        {
            string guid = Guid.NewGuid().ToString();

            //总等待时间为2000毫秒，防止操作超时
            for (int waitTime = 0; waitTime < 2000; waitTime += SendGiftRedisLockWaitTime)
            {
                //检查Redis是否有锁
                var redisLockValue = await RedisServiceClient.CacheInstance.GetAsync<string>(redisLockKey);

                if (redisLockValue == guid)
                {
                    //成功上锁
                    return true;
                }

                //未上锁
                if (string.IsNullOrWhiteSpace(redisLockValue))
                {
                    //上锁 过期时间比接口超时时间长2s，防止超时处理时锁被提前释放
                    await RedisServiceClient.CacheInstance.SetAsync(redisLockKey, guid, new TimeSpan(0, 0, 5));

                    //等待 时长=UseRedisLockWaitTime
                    await Task.Delay(SendGiftRedisLockWaitTime);
                    waitTime += SendGiftRedisLockWaitTime;

                    //确认是否锁住
                    redisLockValue = await RedisServiceClient.CacheInstance.GetAsync<string>(redisLockKey);
                    if (redisLockValue == guid)
                    {
                        //成功上锁
                        return true;
                    }
                }
                await Task.Delay(SendGiftRedisLockWaitTime);
            }
            return false;
        }

        /// <summary>
        /// Redis解锁 - 仅单Redis实例时可用
        /// </summary>
        /// <param name="redisLockKey"></param>
        /// <returns></returns>
        private static async Task RedisUnLock(string redisLockKey)
        {
            await RedisServiceClient.CacheInstance.RemoveAsync(redisLockKey);
        }
        #endregion

        #region 卡级变更

        /// <summary>
        /// 通过IMS推送变更用户会员卡级
        /// </summary>
        /// <param name="requestData"></param>
        /// <returns></returns>
        public async static Task<MQNoResultResponse> MQIMSMarketingRuleChangeMallcardLevel(MQMarketingRuleActiveModel requestData)
        {
            var planIds = await MallExtentionConfigService.GetMallExtentionConfigValue<HashSet<long>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = requestData.MallID,
                ConfigKey = ExMallConfig_IMSMarketingRuleChangeMallcardLevel_PlanIds
            });
            if (planIds.Item1 && planIds.Item2.Contains(requestData.PlanID))
            {

                var mallcardChangeDic = await MallExtentionConfigService.GetMallExtentionConfigValue<Dictionary<long, long>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = requestData.MallID,
                    ConfigKey = ExMallConfig_IMSMarketingRuleChangeMallcardLevel_MallcardChangeDic
                });

                if (mallcardChangeDic.Item1)
                {
                    var mallcardRes = await CommonService.GetInstance.GetMallCard(new GetMallCardRequest()
                    {
                        MallID = requestData.MallID,
                        UID = requestData.UserID,
                    });
                    if (mallcardRes.Code == 1 && mallcardRes.Data != null && mallcardRes.Data.CardTypeID.HasValue)
                    {
                        if (mallcardChangeDic.Item2.ContainsKey(mallcardRes.Data.CardTypeID.Value))
                        {
                            long newCardTypeId = mallcardChangeDic.Item2[mallcardRes.Data.CardTypeID.Value];
                            // 升级会员卡
                            var updateRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest
                            {
                                MallID = requestData.MallID,
                                UID = requestData.UserID,
                                Updator = "Custom_变更卡级_IMS",
                                UpdateDic = new Dictionary<string, string> {
                                    { "MemberCardConfigID", newCardTypeId.ToString() }
                                }
                            });
                            if (updateRes.Code == 1)
                            {
                                return MQNoResultResponse.MQNoResultResponseSuccess();
                            }
                            return MQNoResultResponse.MQNoResultResponseFail("卡级变更失败");
                        }
                        else
                        {
                            return MQNoResultResponse.MQNoResultResponseFail("未配置对应卡级");
                        }
                    }
                    else
                    {
                        return new MQNoResultResponse { Code = mallcardRes.Code, Message = mallcardRes.Message };
                    }
                }
                else
                {
                    return MQNoResultResponse.MQNoResultResponseFail("未配置卡级信息");
                }
            }
            else
            {
                return MQNoResultResponse.MQNoResultResponseFail("未配置IMS的PlanID");
            }
        }
        #endregion
    }
}
