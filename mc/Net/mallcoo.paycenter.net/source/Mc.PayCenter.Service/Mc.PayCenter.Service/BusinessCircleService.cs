using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.OffLine;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Mc.PayCenter.Util.Encrypt;

namespace Mc.PayCenter.Service
{


    [DependencyIoc(typeof(IBusinessCircleService))]
    public class BusinessCircleService : IBusinessCircleService
    {
        const string AppName = "WXBUSINESSCIRCLE";

        private static IAppAccountRepository _appAccountRepository;
        private static IUserCenterClientWrap userCenterClientWrap;
        private static IOPServiceClientWrap oPServiceClientWrap;

        private static IServiceAccountRepository _serviceAccountRepository;

        private static IOfflineBusinessBoundaryRecordRepository offlineBusinessBoundaryRecordRepository;

        private static IPayAccountConfigRepository _payAccountConfigRep;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;

        const string SPLIT_SYMBOL = ":";

        //出场间隔时长
        const int ExitIntervalDuration = 5;
        public BusinessCircleService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(services);
            userCenterClientWrap = ObjectFactory.GetInstance<IUserCenterClientWrap>(services);
            oPServiceClientWrap = ObjectFactory.GetInstance<IOPServiceClientWrap>(services);
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(services);
            offlineBusinessBoundaryRecordRepository = ObjectFactory.GetInstance<IOfflineBusinessBoundaryRecordRepository>(services);
            _payAccountConfigRep = ObjectFactory.GetInstance<IPayAccountConfigRepository>(services);
        }

        private Log _log = new Log("BusinessCircleService");

        private static IDistributedCache distributedCache = SingleInstance<RedisDistributedCache>.Instance;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BusinessCircleEntranceResponse>> Entrance(BusinessCircleEntranceRequest request)
        {
            OffLineBusinessBoundaryRecord record = new OffLineBusinessBoundaryRecord();
            record.PlateNumber = "*";
            record.MallId = request.MallID;
            record.UserId = request.UserId;
            record.CreateTime = DateTime.Now;
            record.CrossTime = DateTime.Now;
            record.BoundaryCrossMethod = BoundaryCrossMethod.In;
            record.BoundayCrossType = BoundayCrossType.CardIn;

            if (request.MallID < 1 || string.IsNullOrEmpty(request.AppId) || request.UserId <= 0)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }

            string relCarEnterCacheKey = GetRealCarEnterDataCacheKey(request.MallID);

            try
            {
                //如果已经入场成功，则直接返回
                if (distributedCache.HashExist(relCarEnterCacheKey, request.UserId.ToString()))
                {
                    return PayResponse<BusinessCircleEntranceResponse>.Success(new BusinessCircleEntranceResponse());
                }
            }
            catch { }
            IBusinessCircleProvider provider = ObjectFactory.GetInstance<IBusinessCircleProvider>(services, AppName);
            if (provider == null)
            {
                throw new McPayException(Enum.ResponseCode.PayChannelInavailable);
            }

            try
            {
                //获取微信配置
                var wxMemberBusConfigResponse = await userCenterClientWrap.GetWxMemberBusConfigAsync(request.MallID);

                if (wxMemberBusConfigResponse.Code == 1 && wxMemberBusConfigResponse.Data != null && !wxMemberBusConfigResponse.Data.IsAdmission)
                {
                    throw new McPayException(Enum.ResponseCode.NotOpenAdmission);
                }
                //获取商户号
                string mchId = await GetMchIdByMallId(request.MallID);
                if (string.IsNullOrEmpty(mchId))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "未配置商户号";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    throw new McPayException(Enum.ResponseCode.BusinessCircleMchNotExist);
                }

                //获取微信openId
                var openId = await userCenterClientWrap.GetWxOpenId(request.MallID, request.UserId);
                if (string.IsNullOrEmpty(openId))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "没有微信公众号openId";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    throw new McPayException(Enum.ResponseCode.BusinessCircleWxOpenIdNotExist);
                }
                record.OpenId = openId;

                //获取品牌方信息
                var brandIdStr = await userCenterClientWrap.GetBrandId(request.MallID);
                if (string.IsNullOrEmpty(brandIdStr))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "没有品牌Id";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    throw new McPayException(Enum.ResponseCode.BrandConfigNotExist);
                }
                //获取mallId
                string appid = await oPServiceClientWrap.GetAppIdByMallId(request.MallID);
                if (string.IsNullOrEmpty(appid))
                {
                    record.CrossResult = "9999";
                    record.FailReason = "商场没有授权公众号";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    throw new McPayException(Enum.ResponseCode.MallNotAuthOfficialAccount);
                }

                record.AppId = appid;
                //品牌方Id
                int brandId = 0;
                if (!int.TryParse(brandIdStr, out brandId) || brandId <= 0)
                {
                    record.CrossResult = "9999";
                    record.FailReason = "品牌Id异常";
                    await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                    throw new McPayException(Enum.ResponseCode.BrandIdError);
                }
                record.BrandId = brandIdStr;

                //获取平台账号
                var serviceAccount = await GetAccount(request.MallID);
                if (serviceAccount != null)
                {
                    DateTime nowTime = DateTime.Now;
                    SyncParkingStateRequest businessCircleRequest = new SyncParkingStateRequest
                    {
                        MchId = mchId,
                        AppId = appid,
                        BrandId = brandId,
                        PlateNumber = "*",
                        Time = nowTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                        OpenId = openId,
                        State = "IN"
                    };
                    //调用微信接口，同步停车状态
                    var result = await provider.DoSyncParkingState(serviceAccount, businessCircleRequest);
                    if (result != null && result.IsSuccess && string.IsNullOrEmpty(result.code))
                    {
                        record.CrossResult = "1";
                        record.FailReason = "成功";
                        await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                        try
                        {
                            string executeTimeStr = nowTime.AddHours(ExitIntervalDuration).ToString("yyyyMMddHH");
                            //19点以后打开小程序，使用*号车牌入场的，统一设置出场执行点为23:00，第二天00：00点执行
                            if (nowTime.Hour + ExitIntervalDuration >= 24)
                            {
                                executeTimeStr = nowTime.ToString("yyyyMMdd") + "23";
                            }
                            //加入mallId
                            var carEnterMallCacheKey = GetCarEnterMallCacheKey(executeTimeStr);
                            distributedCache.SetAdd(carEnterMallCacheKey, request.MallID.ToString());
                            distributedCache.SetupExpire(carEnterMallCacheKey, TimeSpan.FromHours(7));
                            //记录5小时车辆出场，任务执行时间
                            var clientCarEnterCacheKey = GetClientCarEnterDataCacheKey(request.MallID, executeTimeStr);
                            distributedCache.SetAdd(clientCarEnterCacheKey, request.UserId.ToString());
                            distributedCache.SetupExpire(clientCarEnterCacheKey, TimeSpan.FromHours(7));
                        }
                        catch { }
                        return PayResponse<BusinessCircleEntranceResponse>.Success(new BusinessCircleEntranceResponse());
                    }
                    else
                    {
                        record.CrossResult = result.code;
                        record.FailReason = result.message;
                        await offlineBusinessBoundaryRecordRepository.InsertAsync(record);
                        _log.Info("同步停车状态失败:会员Id，" + request.UserId + "，异常原因:" + result.message);
                        return PayResponse<BusinessCircleEntranceResponse>.Error((int)ResponseCode.ExecuteFailed, result.message);
                    }
                }
                throw new McPayException(Enum.ResponseCode.ExecuteFailed, "服务商证书不存在");
            }
            catch (Exception ex)
            {
                _log.Info("同步停车状态异常:{0}", ex);
                return PayResponse<BusinessCircleEntranceResponse>.Error((int)ResponseCode.ExecuteFailed, ex.Message);
            }
        }

        /// <summary>
        /// 获取线下支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static async Task<WxMallOfflinePayAccount> GetAccount(long mallId)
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
        /// 获取真实车辆入场得Key
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static string GetRealCarEnterDataCacheKey(long mallId)
        {
            return "pay:realcarenter" + SPLIT_SYMBOL + DateTime.Now.ToString("yyyyMMdd") + SPLIT_SYMBOL + mallId;
        }
        /// <summary>
        /// 获取小程序事件模拟车辆入场的Key
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static string GetClientCarEnterDataCacheKey(long mallId, string executeTimeStr)
        {
            return "pay:clientcarenter" + SPLIT_SYMBOL + mallId + SPLIT_SYMBOL + executeTimeStr;
        }

        /// <summary>
        /// 获取开通车辆入场的商场缓存Key
        /// </summary>
        /// <returns></returns>
        private static string GetCarEnterMallCacheKey(string executeTimeStr)
        {
            return "pay:carentermall" + SPLIT_SYMBOL + executeTimeStr;
        }
    }
}
