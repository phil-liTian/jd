using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Community;
using Mc.Custom.Code;
using Newtonsoft.Json.Linq;
using Senparc.NeuChar.NeuralSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 前滩太古里 券信息 - 进销存
    /// </summary>
    public class QTTGLService
    {
        private const string TrdAction_CouponSyncToCRM = "CouponSyncToCRM";
        private static readonly string Redis_Eteams_Code_Prex = "QTTGLSSO:CouponSyncCode";

        private static Lazy<CouponSyncService<CouponSyncToCRMParamModel>> couponSyncService => new Lazy<CouponSyncService<CouponSyncToCRMParamModel>>();

        #region 同步CRM 数据
        public class CouponSyncToCRMParamModel
        {
            public long MallId { get; set; }
            public string TraceId { get; set; }

            public string CouponChangeType { get; set; }

            public long CouponId { get; set; }
            public string CouponRuleNo { get; set; }
            public string CouponChangeTime { get; set; }
        }
        #endregion

        #region 消息订阅 - 券

        /// <summary>
        /// 券发放处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendNotify(ContractModel.Coupons.MQCouponSendNotifyModel notify)
        {
            if (notify == null || notify.Type != CouponCenter.Enum.CardVoucherType.ExchangeVoucher)
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = 1,
                    Message = "只同步兑换券状态变更"
                };
            }
            var res = await TrdCouponSyncToCRMAsync(notify.MallID, notify.TraceID, "券发放", couponId: 0, couponRuleNo: notify.RuleNo, vCode: notify.VCode, changeTime: notify.SendTime);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyModel notify)
        {
            if (notify == null || notify.Type != CouponCenter.Enum.CardVoucherType.ExchangeVoucher)
            {
                return new ContractModel.MQ.MQNoResultResponse()
                {
                    Code = 1,
                    Message = "只同步兑换券状态变更"
                };
            }
            var res = await TrdCouponSyncToCRMAsync(notify.MallID, notify.TraceID, "券核销", couponId: notify.CouponID, couponRuleNo:notify.RuleNo, vCode: notify.VCode, changeTime: notify.OperatorTime);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券撤销核销处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(ContractModel.Coupons.MQCouponCancelUseNotifyModel notify)
        {
            //四级Id为空时自动生成
            if (string.IsNullOrWhiteSpace(notify.TraceID))
            {
                notify.TraceID = $"{notify.VCode}_{notify.UseCancelTime.ToString("yyyyMMddHHmmss")}";
            }
            //券同步
            var res = await TrdCouponSyncToCRMAsync(notify.MallID, notify.TraceID, "券撤销核销", couponId: notify.CouponID, couponRuleNo: null, vCode: notify.VCode, changeTime: notify.UseCancelTime);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }

        /// <summary>
        /// 券过期处理
        /// </summary>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ContractModel.MQ.MQCouponExpireNotifyModel notify)
        {
     
            var res = await TrdCouponSyncToCRMAsync(notify.MallID, notify.TraceID, "券过期", couponId: notify.CouponID, couponRuleNo: null, vCode: notify.VCode, changeTime: notify.OverdueTime);
            return new ContractModel.MQ.MQNoResultResponse()
            {
                Code = res.Code,
                Message = res.Message
            };
        }


        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="traceId"></param>
        /// <param name="changeType"></param>
        /// <param name="couponId"></param>
        /// <param name="couponRuleNo"></param>
        /// <param name="vCode"></param>
        /// <param name="changeTime"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> TrdCouponSyncToCRMAsync(long mallId, string traceId, string changeType, long couponId = 0, string couponRuleNo = null, string vCode = null, DateTime? changeTime = null)
        {
            if ( string.IsNullOrEmpty(couponRuleNo) && !string.IsNullOrEmpty(vCode))
            {
                var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = mallId,
                    //CouponID = couponId,
                    VCode = vCode,
                });
                if (couponRuleRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = (int)couponRuleRes.Code, Message = couponRuleRes.Message };
                }

                if (couponRuleRes.Data == null || couponRuleRes.Data.Type != CouponCenter.Enum.CardVoucherType.ExchangeVoucher)
                {
                    return new ContractModel.MQ.MQNoResultResponse()
                    {
                        Code = 1,
                        Message = "只同步兑换券状态变更"
                    };
                }

                couponRuleNo = couponRuleRes.Data.CouponRuleNo;
                couponId = couponRuleRes.Data.CouponID;
            }

            var param = new CouponSyncToCRMParamModel()
            {
                MallId = mallId,
                TraceId = traceId,
                CouponChangeType = changeType,
                CouponId = couponId,
                CouponRuleNo = couponRuleNo,
                CouponChangeTime = changeTime.HasValue? changeTime.Value.ToString("yyyy-MM-dd HH:mm") : ""
            };
            var trdRes = await TrdCouponSyncToCRMAsync(param);

            if (trdRes.Code != 1)
            {
                await couponSyncService.Value.AddNewCouponSyncTask(new Entity.Coupons.CouponSyncTask<CouponSyncToCRMParamModel>()
                {
                    MallType = "QTTGL",
                    MallID = mallId,
                    CouponRuleId = couponId,
                    CouponRuleNo = couponRuleNo,
                    VCode = vCode,
                    TryNum = 0,
                    TraceId = traceId,
                    FuncParam = param,
                });
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }


        /// <summary>
        /// 接口accesstoken
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetAccessToken(long mallID)
        {
            var redisKey = $"{mallID}_{Redis_Eteams_Code_Prex}";
            var token = MemoryCacheManager.Get<string>(redisKey);
            if (!string.IsNullOrWhiteSpace(token))
            {
                return token;
            }
            var accessToken = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                return accessToken;
            }

            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(Redis_Eteams_Code_Prex, mallID, TimeSpan.FromSeconds(5));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                await Task.Delay(100);
                accessToken = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    return accessToken;
                }
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(Redis_Eteams_Code_Prex, mallID, TimeSpan.FromSeconds(5));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 3) {
                    return "";
                }
            }

            try
            {
                accessToken = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    return accessToken;
                }


                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    //从接口获取
                    var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallID,
                        Method = "GetAuthCode",
                        Args = new List<string>(),
                    });
                    if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data))
                    {
                        var trdTokenRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                        {
                            MallID = mallID,
                            Method = "GetAuthAccessToken",
                            Args = new List<string>() { trdRes.Data },
                        });

                        if (trdTokenRes.Code == 1 && trdTokenRes.Data != null && !string.IsNullOrWhiteSpace(trdTokenRes.Data))
                        {
                            accessToken = trdTokenRes.Data.GetJsonString("accessToken");
                            await RedisServiceClient.CacheInstance.SetAsync(redisKey, accessToken, DateTimeOffset.Now.AddSeconds(int.Parse(trdTokenRes.Data.GetJsonString("expires_in")) - 600));
                            MemoryCacheManager.Set(redisKey, accessToken, TimeSpan.FromSeconds(int.Parse(trdTokenRes.Data.GetJsonString("expires_in")) - 550));
                        }
                    }
                }
                return accessToken;

            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(Redis_Eteams_Code_Prex, mallID);
            }
        }


        /// <summary>
        /// 同步CRM
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> TrdCouponSyncToCRMAsync(CouponSyncToCRMParamModel param)
        {

            var accessToken = await GetAccessToken(param.MallId);
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = param.MallId,
                Method = "CreateForm",
                Args = new List<string>()
                {
                    accessToken,
                    param.CouponRuleNo,
                    param.CouponChangeTime,
                    param.CouponChangeType
                }
            });
            if (trdRes.Code != 1 || trdRes.Data == null)
            {
                return new ResponseModel() { Code = 0, Message = trdRes.Message };
            }
            return new ResponseModel() { Code = 1 };
        }
    }
}
