using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.WebSite;
using Newtonsoft.Json;
using Mc.CacheEntity;
using Mc.Custom.ClientApp.API.HostCore.Util;
using StackExchange.Redis;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Code;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CouponController : BaseApiController
    {
        const string ExMallConfig_CouponSyncTask_SendEmail = "CouponSyncTask_SendEmail";
        private static CouponService couponService = new CouponService();
        private CouponSyncService couponSyncService = new CouponSyncService();
        /// <summary>
        /// 积分兑换明细列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<GetCouponListResponse> GetCouponList(/*[FromUri]*/GetCouponListRequest request)
        {
            //request.UID = UID;
            var res = await couponService.GetCouponList(request);
            return res;
        }

        #region 第三方券查询
        /// <summary>
        /// 查询第三方券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponListResponse> GetThirdCouponList(GetThirdCouponListRequest request)
        {
            request.UID = UID;
            return await couponService.GetThirdCouponList(request);
        }

        /// <summary>
        /// 查询第三方券详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponDetailResponse> GetThirdCouponDetail(GetThirdCouponDetailRequest request)
        {
            request.UID = UID;
            return await couponService.GetThirdCouponDetail(request);
        }

        /// <summary>
        /// 查询券商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponProductDetailResponse> GetThirdCouponProductDetail(GetThirdCouponProductDetailRequest request)
        {
            return await couponService.GetThirdCouponProductDetail(request);
        }
        #endregion

        #region 龙湖礼品券(定制)
        [HttpPost]
        [CheckUserToken]
        public async Task<LhCouponListResponse> GetLHCouponList(LhCouponListRequest request)
        {
            request.UID = UID;
            var res = await couponService.GetLHCouponList(request);
            return res;
        }
        #endregion

        #region 中信泰富
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.DLYY.DLYYCouponListReponse> GetZxtfCouponList(Service.ContractModel.DLYY.DLYYCouponListRequest request)
        {
            request.UID = UID;
            return await couponService.GetZxtfCouponList(request);
        }
        #endregion


        #region MQ消息订阅

        /// <summary>
        /// 消息订阅 - 券发放通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendNotify(MQCouponSendNotifyRequest request)
        {
            return await CouponService.MQCouponSendNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 券发放通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendNotifyV2(MQCouponSendNotifyModel request)
        {
            // 此处需要读取研发配置
            var cache_key = "10000_Custom_MQ_CouponSendNotify";
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if(memoryModel == null)
            {
                memoryModel = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = "Custom_MQ_CouponSendNotify"
                });
                MemoryCacheManager.Set(cache_key, memoryModel, TimeSpan.FromMinutes(5)); // 内存缓存5分钟
            }


            if (memoryModel.Code != 1)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            var _typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(memoryModel.Data.ConfigValue);
            foreach (var _typeMallID in _typeMallIDs)
            {
                if (_typeMallID.Value.Contains(request.MallID))
                {
                    var real_request = new MQCouponSendNotifyRequest
                    {
                        Data = request,
                        MallType = _typeMallID.Key
                    };
                    await CouponService.MQCouponSendNotify(real_request);
                }
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };

            
        }

        /// <summary>
        /// 消息订阅 - 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(MQCouponUseNotifyRequest request)
        {
            return await CouponService.MQCouponUseNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 撤销券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(MQCouponCancelUseNotifyRequest request)
        {
            return await CouponService.MQCouponCancelUseNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 券过期通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(Service.ContractModel.MQ.MQBaseRequest<Service.ContractModel.MQ.MQCouponExpireNotifyModel> request)
        {
            return await CouponService.MQCouponExpireNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 券过期通知(中转服务)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotifyV2(Service.ContractModel.MQ.MQCouponExpireNotifyModel request)
        {
            // 此处需要读取研发配置
            var cache_key = "10000_Custom_MQ_CouponExpireNotifyJob";
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if (memoryModel == null)
            {
                memoryModel = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = "Custom_MQ_CouponExpireNotifyJob"
                });
                MemoryCacheManager.Set(cache_key, memoryModel, TimeSpan.FromMinutes(5)); // 内存缓存5分钟
            }
            if (memoryModel.Code!=1)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            var _typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(memoryModel.Data.ConfigValue);
            foreach (var _typeMallID in _typeMallIDs)
            {
                if (_typeMallID.Value.Contains(request.MallID))
                {
                    var real_request = new Service.ContractModel.MQ.MQBaseRequest<Service.ContractModel.MQ.MQCouponExpireNotifyModel> { 
                        Data = request,
                        MallType = _typeMallID.Key
                    };
                    await CouponService.MQCouponExpireNotify(real_request);
                }
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消息订阅 - 券作废通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponInvalidNotify(Service.ContractModel.MQ.MQBaseRequest<Service.ContractModel.MQ.MQCouponInvalidNotifyModel> request)
        {
            return await CouponService.MQCouponInvalidNotify(request);
        }

        /// <summary>
        /// 消息订阅 - 券同步 - 定制自有
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCustomCouponSyncNotify(Service.ContractModel.MQ.MQCouponSyncRequest request)
        {
            return await CouponService.MQCustomCouponSyncNotify(request);
        }

        #endregion

        #region 券同步功能
        /// <summary>
        /// 券同步失败记录重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CouponSyncErrorRecordRetryJob(CouponSyncErrorRecordRetryJobRequest request)
        {
            const string RedisLock_CouponSyncByMQNotify = "Custom_RedisLock_CouponSyncByMQNotify";
            //异步运行
            Task.Run(async () =>
            {
                //基于券通知的重试，超时3600秒，自动中断
                await RedisLockService.LockRun(() =>
                    {
                        CouponNotifySyncByMQNotifyService.SendSync.CouponSyncErrorRecordRetry(request.MallID);
                    }, RedisLock_CouponSyncByMQNotify, 3600, true);
            });

            //不等待，直接返回
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 券同步任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CouponSyncTaskJobAsync(CouponSyncErrorRecordRetryJobRequest request)
        {
            //异步运行
            var _ = Task.Run(async () =>
            {
                Func<Entity.Coupons.CouponSyncTask<MongoDB.Bson.BsonDocument>, Task<int>> func = async (data) =>
                {
                    bool isSendEmail = false;
                    string sendEmailBody = string.Empty;
                    string sendEmailSubject = string.Empty;
                    switch (data.MallType)
                    {
                        case "TGL":
                            var funParam = couponSyncService.BsonDocumentToObject<TGLService.TrdCMSOutClearOrCancelParamModel>(data.FuncParam);
                            var res = await TGLService.TrdCMSOutClearOrCancel(funParam);
                            if (res.Code == 0 && data.TryNum >= 9)
                            {
                                //通过redis限定发邮件频率
                                string redisKey = $"TGL_CouponSyncTask_SendEmail_{data.MallID}";
                                if (!await RedisServiceClient.CacheInstance.ExistsAsync(redisKey))
                                {
                                    //10点前则只提醒一次
                                    if (DateTime.Now.Hour < 10)
                                    {
                                        await RedisServiceClient.CacheInstance.SetAsync(redisKey, "", DateTime.Now.Date.AddHours(10));
                                    }
                                    //8点后则只提醒一次
                                    else if (DateTime.Now.Hour > 20)
                                    {
                                        await RedisServiceClient.CacheInstance.SetAsync(redisKey, "", DateTime.Now.Date.AddDays(1));
                                    }
                                    //其他时间每10分钟提醒一次
                                    else
                                    {
                                        await RedisServiceClient.CacheInstance.SetAsync(redisKey, "", new TimeSpan(0, 10, 0));
                                    }
                                    sendEmailBody = "券同步失败";
                                    sendEmailSubject = $"太古里进销存券同步失败【{data.MallID}】";
                                    isSendEmail = true;
                                }
                                return 2;
                            }
                            return res.Code;
                        case "SLTTGL":
                            var resBH = await SLTTGLService.TrdUseCouponSyncToCRMAsync(couponSyncService.BsonDocumentToObject<SLTTGLService.UseCouponSyncToCRMParamModel>(data.FuncParam));
                            if (resBH.Code == 0 && data.TryNum > 1)
                            {
                                return 2;
                            }
                            return resBH.Code;
                        case "QTTGL":
                            var resCoupon = await QTTGLService.TrdCouponSyncToCRMAsync(couponSyncService.BsonDocumentToObject<QTTGLService.CouponSyncToCRMParamModel>(data.FuncParam));
                            if (resCoupon.Code == 0 && data.TryNum > 1)
                            {
                                return 2;
                            }
                            return resCoupon.Code;
                    }
                    if (isSendEmail)
                    {
                        //sendEmail
                        //获取收件人邮箱
                        var toEmails = await MallExtentionConfigService.GetMallExtentionConfigValue<string[]>(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                        {
                            MallID = data.MallID,
                            ConfigKey = ExMallConfig_CouponSyncTask_SendEmail,
                        });
                        if (toEmails.Item1)
                        {
                            await CommonService.GetInstance.SendSysEmail(toEmails.Item2, null, sendEmailSubject, sendEmailBody, false);
                        }
                    }
                    return 1;
                };
                await couponSyncService.RunCouponSyncTask(func, 0, 10);
            });

            //不等待，直接返回
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 券同步任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CouponSyncTaskJob(long mallId = 0, int pageSize = 10)
        {
            Func<Entity.Coupons.CouponSyncTask<MongoDB.Bson.BsonDocument>, Task<int>> func = async (data) =>
            {
                switch (data.MallType)
                {
                    case "TGL":
                        var funParam = couponSyncService.BsonDocumentToObject<TGLService.TrdCMSOutClearOrCancelParamModel>(data.FuncParam);
                        var res = await TGLService.TrdCMSOutClearOrCancel(funParam);
                        return res.Code;
                    case "SLTTGL":
                        var resBH = await SLTTGLService.TrdUseCouponSyncToCRMAsync(couponSyncService.BsonDocumentToObject<SLTTGLService.UseCouponSyncToCRMParamModel>(data.FuncParam));
                        if (resBH.Code == 0 && data.TryNum > 1)
                        {
                            return 2;
                        }
                        return resBH.Code;
                }
                return 1;
            };
            await couponSyncService.RunCouponSyncTask(func, mallId, pageSize);

            //不等待，直接返回
            return new ResponseModel() { Code = 1 };
        }
        /// <summary>
        /// 券同步任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CouponSyncTaskClear(long mallId = 0, long id = 0)
        {
            await couponSyncService.DeleteTaskAsync(mallId, id);

            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 券同步任务 - 失败记录批量重试
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CouponSyncErrorRetry(long mallId, string mallType, int startId, int endId)
        {
            await couponSyncService.CouponSyncErrorRetry(mallId, mallType, startId, endId);

            return new ResponseModel() { Code = 1 };
        }

        #endregion


        #region 河心岛 券相关定制
        [HttpPost]
        public async Task<HXDCouponRuleResponse> GetCanUseByMobile(HXDCouponRuleRequest request)
        {
            return await couponService.GetCanUseByMobile(request);

        }
        [HttpPost]
        public async Task<HXDCouponRuleResponse> GetDiscountCouponListByMobile(HXDCouponRuleRequest request)
        {
            return await couponService.GetDiscountCouponListByMobile(request);

        }
        [HttpPost]
        public async Task<HXDBatchUseByVCodesResponse> BatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            return await couponService.BatchUseByVCodes(request);
        }
        [HttpPost]
        public async Task<HXDBatchUseByVCodesResponse> DiscountCouponBatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            return await couponService.DiscountCouponBatchUseByVCodes(request);
        }
        [HttpPost]
        public async Task<ResponseModel> ConsumerOrderSubmitOrderID(HXDConsumerOrderRequest request)
        {
            return await couponService.ConsumerOrderSubmitOrderID(request);

        }
        [HttpPost]
        public async Task<HXDCouponCancelUseResponse> CouponCancelUseBySerialNumber(HXDCouponCancelUseRequest request)
        {
            return await couponService.CouponCancelUseBySerialNumber(request);
        }


        #endregion

        #region 数据导入相关
        /// <summary>
        /// 导入兴业太古汇的券信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> CustomCouponRecordImport(Service.ContractModel.Import.BaseImportRequest request)
        {
            return await CouponService.XYTGHGiftCouponRecordImport(request);
        }
        #endregion

        #region 【三亚国际免税城二期】定制一期消费1000元返100元现金券活动
        [HttpPost]
        [CheckUserToken]
        public async Task<SYGJMSCCouponCountResponse> GetCouponCount(SYGJMSCCouponRequest request)
        {
            request.UID = UID;
            return await couponService.GetCouponCount(request);

        }
        [HttpPost]
        public async Task<ResponseModel> GetCouponCheck(SYGJMSCCouponRequest request)
        {
            return await couponService.GetCouponCheck(request);
        }
        #endregion
    }
}
