using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum.OffLine;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.JobService.core;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Mc.PayCenter.Util.Encrypt;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 停车状态消息队列
    /// </summary>
    [DependencyIoc(typeof(MqParkingStateSubJob))]
    public class MqParkingStateSubJob
    {
        private  Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public MqParkingStateSubJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _serviceAccountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IServiceAccountRepository>();
            _payAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<IPayAccountConfigRepository>();

            _appAccountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IAppAccountRepository>();
            userCenterClientWrap = GlobalAppContext.ServiceProvider.GetRequiredService<IUserCenterClientWrap>();
            offlineBusinessBoundaryRecordRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOfflineBusinessBoundaryRecordRepository>();

            _log = new Log(nameof(MqParkingStateSubJob));
        }


        private  string AppName = "WXBUSINESSCIRCLE";
        private  IServiceAccountRepository _serviceAccountRepository;
        private  IPayAccountConfigRepository _payAccountConfigRep;

        private  IAppAccountRepository _appAccountRepository;
        private  IUserCenterClientWrap userCenterClientWrap;
        private  IOfflineBusinessBoundaryRecordRepository offlineBusinessBoundaryRecordRepository;

        private  string QUNEUE_NAME = "park.enterOrExitNotify.paycenter";
        private  string RouteKey = "park.enterOrExitNotify";
        private  string Exchange = "enterOrExitNotify";

        private  Log _log = new Log(nameof(MqParkingStateSubJob));
        private  string SPLIT_SYMBOL = ":";
        private  bool isRunning;
         FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);

        private  IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();

        /// <summary>
        /// 启动订阅
        /// </summary>
        public  void Run()
        {
            isRunning = true;
            _log.Info("订阅车场停车状态任务开启");
            try
            {
                //订阅
                ParkMQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, (mqParkingState) =>
                {
                    fixThreadPoolUtil.AddQueue(() =>
                    {
                        ParkingStateSyncNotify(mqParkingState);
                    });
                    return true;
                });
            }
            catch (Exception ex)
            {
                _log.Error("订阅车场停车状态异常{0}:", ex);
            }

            _log.Info("订阅车场停车状态开启正常");
        }

        /// <summary>
        /// 停止订阅
        /// </summary>
        public  void Stop()
        {
            _log.Info("订阅车场停车状态停止");
            if (ParkMQClient.Instance.MqClient.Available)
            {
                _log.Info("订阅车场停车状态关闭Available");
                ParkMQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }


        //微信同步积分
        private bool ParkingStateSyncNotify(string mqParkingState)
        {
            try
            {
                if (!isRunning)
                {
                    return false;
                }
                var parkData = JsonConvert.DeserializeObject<ParkingStateMqEntity>(mqParkingState);
                if (parkData != null && parkData.UID > 0 && parkData.MallID > 0)
                {
                    return SyncParkingState(parkData).Result;
                }
            }
            catch (Exception ex)
            {
                _log.Error("车场停车状态异常数据:{0},异常原因：{1}", mqParkingState, ex.Message);
                return true;
            }
            return true;
        }

        /// <summary>
        /// 同步停车状态
        /// </summary>
        /// <param name="mqconsume"></param>
        /// <returns></returns>
        private async Task<bool> SyncParkingState(ParkingStateMqEntity mqparkData)
        {
            OffLineBusinessBoundaryRecord record = new OffLineBusinessBoundaryRecord();
            record.PlateNumber = mqparkData.PlateNo;
            record.MallId = mqparkData.MallID;
            record.UserId = mqparkData.UID;
            record.CreateTime = DateTime.Now;
            record.CrossTime = mqparkData.Time;
            record.BoundaryCrossMethod = mqparkData.Action == 1 ? BoundaryCrossMethod.In : BoundaryCrossMethod.Out;
            record.BoundayCrossType = BoundayCrossType.CardIn;


            //log mqconsume.TradeSerialNo
            IBusinessCircleProvider provider = Util.ObjectFactory.GetInstance<IBusinessCircleProvider>(services,AppName);
            try
            {
                //获取商户号
                string mchId = await GetMchIdByMallId(mqparkData.MallID);
                if (string.IsNullOrEmpty(mchId) || string.IsNullOrEmpty(mqparkData.PlateNo))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "未配置商户号";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    return true;
                }

                //获取微信openId
                var openId = await userCenterClientWrap.GetWxOpenId(mqparkData.MallID, mqparkData.UID);
                if (string.IsNullOrEmpty(openId))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "没有微信公众号openId";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    return true;
                }
                record.OpenId = openId;


                //获取品牌方信息
                var brandIdStr = await userCenterClientWrap.GetBrandId(mqparkData.MallID);
                if (string.IsNullOrEmpty(brandIdStr))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "没有品牌Id";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    return true;
                }
                //获取mallId
                string appid = await GetAppIdByMallId(mqparkData.MallID);
                if (string.IsNullOrEmpty(appid))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "商场没有授权公众号";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    return true;
                }

                record.AppId = appid;
                //品牌方Id
                int brandId = 0;
                if (!int.TryParse(brandIdStr, out brandId) || brandId <= 0)
                {
                    record.CrossResult = "9999";
                    record.FailReason = "品牌Id异常";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    return true;
                }
                record.BrandId = brandIdStr;
                //获取平台账号
                var serviceAccount = await GetAccount(mqparkData.MallID);
                if (serviceAccount != null)
                {
                    SyncParkingStateRequest request = new SyncParkingStateRequest
                    {
                        MchId = mchId,
                        AppId = appid,
                        BrandId = brandId,
                        PlateNumber = mqparkData.PlateNo,
                        Time = mqparkData.Time.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                        OpenId = openId,
                        State = mqparkData.Action == 1 ? "IN" : "OUT",
                    };
                    //调用微信接口，同步停车状态
                    var result = await provider.DoSyncParkingState(serviceAccount, request);
                    if (result != null && result.IsSuccess && string.IsNullOrEmpty(result.code))
                    {
                        record.CrossResult = "1";
                        record.FailReason = "成功";
                        await offlineBusinessBoundaryRecordRepository.InsertAsync(record);

                        string key = GetRealCarEnterDataCacheKey(mqparkData.MallID);
                        //入场
                        if (mqparkData.Action == 1)
                        {
                            var tomorrowZeroTime = DateTime.Now.AddDays(1).Date;
                            var timeSpan = tomorrowZeroTime - DateTime.Now;

                            distributedCache.HashSet(key, mqparkData.UID.ToString(), mqparkData.PlateNo, timeSpan);
                        }
                        else
                        {
                            //出场
                            distributedCache.HashDelete(key, mqparkData.UID.ToString());
                        }
                    }
                    else
                    {
                        record.CrossResult = result.code;
                        record.FailReason = result.message;
                        await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                        _log.Error("同步停车状态异常:会员Id，" + mqparkData.UID + "，异常原因:" + result.message);
                    }
                    return true;

                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return true;
            }
            return true;
        }

        /// <summary>
        /// 获取商户号
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        private async Task<string> GetMchIdByMallId(long mallId)
        {
            string mchId = "";
            //通过支付商户号查询商场mallId
            var appAccount = await _appAccountRepository.GetAppAccountByNameAsync("微信商圈");
            if (appAccount == null || appAccount.ID <= 0)
            {
                return mchId;
            }
            var payAccounts = await _payAccountConfigRep.GetWxTradeAccountsByMallIdAndAppId(mallId, appAccount.ID);
            var wxTradeAccount = payAccounts?.FirstOrDefault();
            if (wxTradeAccount != null && wxTradeAccount.AccountGroup != null && wxTradeAccount.AccountGroup.MpPay != null &&
                !string.IsNullOrEmpty(wxTradeAccount.AccountGroup.MpPay.MchId))
            {
                mchId = wxTradeAccount.AccountGroup.MpPay.MchId;
            }
            return mchId;
        }
        /// <summary>
        /// 根据mallId获取AppId
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private  async Task<string> GetAppIdByMallId(long mallId)
        {
            string appId = "";
            //通过支付商户号查询商场mallId
            var getAppIdResult = await Mc.OPService.Client.APIClient.GetInstance.GetMPAppIDAsync(new OPService.ContractModel.MPConfigRequest()
            {
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.WeiXin
            });
            if (getAppIdResult != null && getAppIdResult.Code == OPService.Code.CodeEnum.Success)
            {
                appId = getAppIdResult.Data;
            }
            return appId;
        }



        /// <summary>
        /// 获取线下支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private  async Task<WxMallOfflinePayAccount> GetAccount(long mallId)
        {
            //获取服务商账号
            var serviceAccounts = await _serviceAccountRepository.GetListAsync(null);
            var serviceAccount = serviceAccounts?.FirstOrDefault();
            if (serviceAccount == null)
            {
                return null;
            }
            WxMallOfflinePayAccount account = new WxMallOfflinePayAccount()
            {
                Certificate = X509Certificate2Store.GetX509Certificate2(serviceAccount.Certificate, serviceAccount.CertificatePwd),
                CertificateBytes = serviceAccount.Certificate,
                ApiSecretKey = serviceAccount.CertificatePwd,
                IsUsePayPub =  serviceAccount.IsUsePayPub,
                PlatformPayPublicKey = serviceAccount.PlatformPayPublicKey,
                PlatformPayPubKeyId = serviceAccount.PlatformPayPubKeyId
            };
            return account;
        }


        /// <summary>
        /// 获取真实车辆入场得Key
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private  string GetRealCarEnterDataCacheKey(long mallId)
        {
            return "pay:realcarenter" + SPLIT_SYMBOL + DateTime.Now.ToString("yyyyMMdd") + SPLIT_SYMBOL + mallId;
        }
    }
}
