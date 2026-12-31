using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Mc.PayCenter.Util.Encrypt;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.PayCenter.JobService
{
    public class BusinessCircleQuitJob : DistributeJob
    {
        private static IDistributedCache distributedCache = SingleInstance<RedisDistributedCache>.Instance;
        const string SPLIT_SYMBOL = ":";
        const string AppName = "WXBUSINESSCIRCLE";
        private static IUserCenterClientWrap userCenterClientWrap = GlobalAppContext.ServiceProvider.GetRequiredService<IUserCenterClientWrap>();
        private static IPayAccountConfigRepository _payAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<IPayAccountConfigRepository>();
        private static IServiceAccountRepository _serviceAccountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IServiceAccountRepository>();
        private static IAppAccountRepository _appAccountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IAppAccountRepository>();
        private static Log _log = new Log(nameof(BusinessCircleQuitJob));


        //出场间隔时长
        const int ExitIntervalDuration = 5;

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            try
            {
                DateTime nowTime = DateTime.Now;
                //执行上一个整点的任务
                DateTime executeTime = nowTime.AddHours(-1);
                IBusinessCircleProvider provider = Util.ObjectFactory.GetInstance<IBusinessCircleProvider>(GlobalAppContext.ServicesCollection, AppName);
                //获取车辆入场的商场缓存Key
                string mallListCarEnterKey = GetCarEnterMallCacheKey(executeTime.ToString("yyyyMMddHH"));
                //获取执行时间段内的商场
                List<string> mallIdList = distributedCache.GetSetAll(mallListCarEnterKey);
                //获取平台账号
                var serviceAccount = await GetAccount();
                if (serviceAccount != null)
                {
                    if (mallIdList != null && mallIdList.Count > 0)
                    {
                        foreach (var mallId in mallIdList)
                        {
                            try
                            {
                                //本商场Id
                                long currentMallId = long.Parse(mallId);
                                //获取商户号
                                string mchId = await GetMchIdByMallId(currentMallId);
                                if (string.IsNullOrEmpty(mchId))
                                {
                                    continue;
                                }
                                //获取品牌方信息
                                var brandIdStr = await userCenterClientWrap.GetBrandId(currentMallId);
                                if (string.IsNullOrEmpty(brandIdStr))
                                {
                                    continue;
                                }
                                //品牌方Id
                                int brandId = 0;
                                if (!int.TryParse(brandIdStr, out brandId) || brandId <= 0)
                                {
                                    continue;
                                }
                                //appid
                                string appid = await GetAppIdByMallId(currentMallId);
                                if (string.IsNullOrEmpty(appid))
                                {
                                    continue;
                                }

                                //获取商场下的用户
                                string clentCarEnterTimeKey = GetClientCarEnterDataCacheKey(mallId, executeTime);
                                List<string> userIdList = distributedCache.GetSetAll(clentCarEnterTimeKey);
                                if (userIdList != null && userIdList.Count > 0)
                                {
                                    foreach (var userId in userIdList)
                                    {
                                        try
                                        {
                                            //任务如果停止，就结束本次执行
                                            if (context.Scheduler.IsShutdown)
                                            {
                                                return;
                                            }


                                            //获取微信openId
                                            var openId = await userCenterClientWrap.GetWxOpenId(currentMallId, long.Parse(userId));
                                            if (string.IsNullOrEmpty(openId))
                                            {
                                                continue;
                                            }

                                            //零点，直接进行出场,或者后续没有再入场的记录，直接出场
                                            if (nowTime.Hour == 0 || !CheckFollowUpExist(executeTime, mallId, userId))
                                            {
                                                SyncParkingStateRequest request = new SyncParkingStateRequest
                                                {
                                                    MchId = mchId,
                                                    AppId = appid,
                                                    BrandId = brandId,
                                                    PlateNumber = "*",
                                                    Time = nowTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                                                    OpenId = openId,
                                                    State = "OUT",
                                                };
                                                //调用微信接口，同步停车状态
                                                var result = await provider.DoSyncParkingState(serviceAccount, request);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            _log.Info($"{mallId}商场下{userId}用户的商圈出场任务异常:", ex);
                                        }
                                    }
                                }
                                distributedCache.KeyDelete(clentCarEnterTimeKey);
                            }
                            catch (Exception ex)
                            {

                                _log.Info($"{mallId}商场的商圈出场任务异常:", ex);
                            }
                        }
                    }
                }
                //删除时间段内的商场缓存
                distributedCache.KeyDelete(mallListCarEnterKey);
            }
            catch (Exception ex)
            {
                _log.Info("商圈出场任务异常:", ex);
            }
        }

        /// <summary>
        /// 判断后续是否存在（延期出场行为，5小时中又打开了小程序）
        /// </summary>
        /// <param name="execeteTime"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private bool CheckFollowUpExist(DateTime execeteTime, string mallId, string userId)
        {
            //需查询的次数，频率是5个小时，所以这里最大次数是5次
            int maxCount = ExitIntervalDuration;
            if ((24 - execeteTime.Hour) < ExitIntervalDuration)
            {
                maxCount = 24 - execeteTime.Hour;
            }
            //默认5小时后自动出场
            bool isExistFollowUp = false;

            try
            {
                for (int i = 1; i <= maxCount; i++)
                {
                    DateTime currentExecuteTime = execeteTime.AddHours(i);
                    string clentCarEnterCurrentExecuteTimeKey = GetClientCarEnterDataCacheKey(mallId, currentExecuteTime);
                    //延期出场行为，5小时中又打开了小程序，返回true
                    if (distributedCache.SetExist(clentCarEnterCurrentExecuteTimeKey, userId))
                    {
                        isExistFollowUp = true;
                        break;
                    }
                }
            }
            catch { }
            return isExistFollowUp;
        }


        /// <summary>
        /// 获取商户号
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        private static async Task<string> GetMchIdByMallId(long mallId)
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
        private static async Task<string> GetAppIdByMallId(long mallId)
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
        private static async Task<WxMallOfflinePayAccount> GetAccount()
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
                IsUsePayPub = serviceAccount.IsUsePayPub,
                PlatformPayPublicKey = serviceAccount.PlatformPayPublicKey,
                PlatformPayPubKeyId = serviceAccount.PlatformPayPubKeyId
            };
            return account;
        }

        #region  获取各种缓存Key值
        /// <summary>
        /// 获取小程序事件模拟车辆入场的Key
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static string GetClientCarEnterDataCacheKey(string mallId, DateTime executeTime)
        {
            return "pay:clientcarenter" + SPLIT_SYMBOL + mallId + SPLIT_SYMBOL + executeTime.ToString("yyyyMMddHH");
        }

        /// <summary>
        /// 获取开通车辆入场的商场缓存Key
        /// </summary>
        /// <returns></returns>
        private static string GetCarEnterMallCacheKey(string executeTimeStr)
        {
            return "pay:carentermall" + SPLIT_SYMBOL + executeTimeStr;
        }

        #endregion
    }
}
