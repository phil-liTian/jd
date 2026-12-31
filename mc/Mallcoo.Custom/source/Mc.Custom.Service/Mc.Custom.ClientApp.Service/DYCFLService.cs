using Mc.CacheEntity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.DYCFL;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.Entity.DYCFL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 大悦春风里
    /// </summary>
    public class DYCFLService
    {
        private static TicketActivityRepo ticketActivityRepo => RepositoryContainer.Resolve<TicketActivityRepo>();
        private static TicketActivityRewardLogRepo ticketLogRepo => RepositoryContainer.Resolve<TicketActivityRewardLogRepo>();

        public async Task<TicketActivityResponse> GetTicketActivityInfo(DYCFLTicketActivityRequest request)
        {
            var result = new TicketActivityResponse();

            var key = string.Empty;
            var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { ConfigKey = "DYCFLTicketActivity_KEY", MallID = request.MallID });
            if (config.Code == 1)
            {
                key = config.Data.ConfigValue;
            }
            else
            {
                return new TicketActivityResponse{ Code = 0, Message = config.Message };
            }

            try
            {

                var requestTimestamp = Des64Decrypt(request.Timestamp, key);
                requestTimestamp = requestTimestamp.Trim(new char[] { '\u0003' });
                requestTimestamp = requestTimestamp.Trim(new char[] { '\0' });
                //去空格
                long decData = long.Parse(requestTimestamp);//入参时间\
                long nowTimestamp = long.Parse(DateTime.Now.ToTimestampMs()); ;//本地时间 ,豪秒 级时间戳

                var timediff = nowTimestamp - decData;
                if (timediff > 120 * 1000) //超过两分钟；
                {
                    return new TicketActivityResponse { Code = 2, Message = "链接已失效" };
                }
                //取 当前mallid 线上活动   //验证活动有效时间
                var activity = await ticketActivityRepo.GetAsync(e => e.MallID == request.MallID && e.Status == Enum.InviteStatus.OnLine && e.StartTime <= DateTime.Now && e.EndTime > DateTime.Now);
                if (activity == null)
                {
                    return new TicketActivityResponse
                    {
                        Code = 0,
                        Message = "当前无有效的券活动"
                    };
                }
                var activityData = Mc.Util.ModelConverter.ConvertObject<TicketActivity, TicketActivityModel>(activity);
                activityData.Timestamp = requestTimestamp;

                result.Code = 1;
                result.Data = activityData;
                return result;

            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
                return result;
            }


        }

        public async Task<TicketActivityResponse> ConfirmationTicket (DYCFLTicketActivityRequest request)
        {

            var result = await GetTicketActivityInfo(request);
            if (result.Code != 1)
            {
                return result;
            }

            // 缓存处理
            string redisKey = MallExtentionConfig_CE.GetKey(request.MallID + "_" + request.Timestamp);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<int?>(redisKey);
            if (redisModel != null)// 查数据库
            {
                //有数据，拒绝领取
                return new TicketActivityResponse
                {
                    Code = 2,
                    Message = "奖励已被领取"
                };
            }


            //领券
            //获取线上会员卡相关信息，
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID};
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                result.Code = mallCardRes.Code;
                result.Message = mallCardRes.Message;
                return result;
            }

            // 添加缓存
            RedisServiceClient.CacheInstance.Set(redisKey, 1, TimeSpan.FromMinutes(2));
            // 已奖励次数
            var rewardedCount = await ticketLogRepo.CountAsync(e => e.MallID == request.MallID && e.Timestamp == result.Data.Timestamp && e.IsReward);
            if (rewardedCount > 0)
            {
                //奖励已被领取
                return new TicketActivityResponse
                {
                    Code = 2,
                    Message = "奖励已被领取"
                };
            }

            var mallCardModel = mallCardRes.Data;
            var activityData = result.Data;

            var rewardLogList = await RewardCoupon(activity: activityData, cardNo: mallCardModel.CardNo, mobile: mallCardModel.Mobile, userID: request.UID, timestamp: activityData.Timestamp);

            var rewardLog = new TicketActivityRewardLog()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ActivityID = activityData.ID,
                ActivityName = activityData.Name,
                Mobile = mallCardModel.Mobile,
                Timestamp = activityData.Timestamp,
                UpdateTime = DateTime.Now,
                IsReward = true,
                RewardLogList = rewardLogList,
            };

            if (rewardLogList.All(e => !e.IsSuccess))
            {
                rewardLog.IsReward = false;
                await ticketLogRepo.InsertAsync(rewardLog);

                result.Code = 3;
                result.Data = null;
                result.Message = "发券失败";
                return result;
            }
            rewardLog.IsReward = true;
            await ticketLogRepo.InsertAsync(rewardLog);

            result.Code = 1;
            result.Data = null;
            return result;
        }

        public static async Task<List<RewardLog>> RewardCoupon(TicketActivityModel activity, string cardNo, string mobile, long userID, string timestamp)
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
                        CardNo = cardNo,
                        Mobile = mobile,
                        PICMID = couponRule.PutID,
                        UserID = userID,
                        //UserName = userName,
                        TraceID = timestamp + "-n" + "-" + ruleIndex + "-" + i,
                        BussinessID = activity.ActivityNo
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = activity.MallID,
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
                    await ticketActivityRepo.FindOneAndUpdateAsync(e => e.ID == activity.ID, Builders<TicketActivity>.Update.Inc(e => e.CouponRuleList[ruleIndex].RemainCount, -couponRule.RewardCount));
                }
                rewardLogList.Add(rewardLog);
                rewardedCouponList.Add(rewardedCoupon);
            }
            //record.IsRewardCoupon = true;
            //record.RewardCouponList = rewardedCouponList;
            return rewardLogList;
        }


        #region  des64解密
        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="message">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public string Des64Decrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            try
            {
                byte[] data = Convert.FromBase64String(message);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion
    }
}
