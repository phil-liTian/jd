using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IWxBusinessService))]
    public class WxBusinessService : IWxBusinessService
    {
        readonly IShopApplyMentsInfoRepository _shopApplyRepository;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly IShopApplyMentOrderRepository _applyMentOrderRep;
        readonly IShopApplyMentOrderStateRepository _applyStateRep;
        readonly IShopAccountRepository _shopAccountRepository;
        readonly ICreateApplyMentOrderTaskRepository _taskRepository;
        readonly IShopApplyMentsInfoRepository _shopApplyMentsInfoRep;
        readonly IApplyMentQuerySettlementTaskRepository _querySettlementTaskRep;
        readonly IShopApplyRecordRepository _applyRecordRep;
        readonly IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;

        readonly IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;

        readonly IApplyAccountConfigRepository _applyAccountConfigRep;

        readonly ICacheService _cacheService;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;

        public WxBusinessService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _shopApplyRepository = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _applyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _applyStateRep = ObjectFactory.GetInstance<IShopApplyMentOrderStateRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _taskRepository = ObjectFactory.GetInstance<ICreateApplyMentOrderTaskRepository>(_services);
            _shopApplyMentsInfoRep = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _querySettlementTaskRep = ObjectFactory.GetInstance<IApplyMentQuerySettlementTaskRepository>(_services);
            _applyRecordRep = ObjectFactory.GetInstance<IShopApplyRecordRepository>(_services);
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            services = _services;
        }


        /// <summary>
        /// 微信图片上传
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MediaUploadResponse> WxMediaUpload(Protocol.MediaUploadRequest request)
        {
            MediaUploadResponse response = new MediaUploadResponse();

            X509Certificate2 x509;

            try
            {
                //电商平台账号Id
                long spAccountId = 0;
                if (request.ShopAccountId > 0)
                {
                    var shopAccount = await _shopAccountRepository.GetAsync(request.ShopAccountId);
                    if (shopAccount == null || shopAccount.ID <= 0)
                    {
                        throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
                    }
                    if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform && shopAccount.PlatformAccountID > 0)
                    {
                        spAccountId = shopAccount.PlatformAccountID;
                    }
                }
                //校验数据
                if (spAccountId <= 0 && request.MallId <= 0)
                {
                    throw new McPayException(ResponseCode.InvalidParam);
                }
                //获取电商平台账号,得到商户证书
                PlatformAccount platformAccount = await _platformAccountRepository.GetPlatformAccountByApplyCategory(spAccountId, request.MallId, ApplyCategories.WxBusiness);
                if (platformAccount == null || platformAccount.ID <= 0)
                {
                    throw new McPayException(ResponseCode.PlatformAccountBindIsError);
                }
                //验证证书合法性
                x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    throw new McPayException(ResponseCode.MerchantCertIsIllegal);
                }
                WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                //调用微信接口，上传图片
                var result = await provider.WxMediaUpload(x509, request.ImgUrl, platformAccount);
                if (result != null && string.IsNullOrEmpty(result.code) && !string.IsNullOrEmpty(result.media_id))
                {
                    response.MediaId = result.media_id;
                }
            }
            catch (Exception ex)
            {
                throw new McPayException(ResponseCode.AttachUploadFaild, ex.Message);
            }
            return response;
        }


        /// <summary>
        /// 异步任务创建进件工单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> CreateApplyMentOrderAsync(CreateApplyMentOrderTask task)
        {
            bool applySuccess = false;
            try
            {
                if (task.RetryCount > 2)
                {
                    task.ErrMsg = "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }


                var shopAccount = await _shopAccountRepository.GetAsync(task.ShopAccountId);
                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    task.ErrMsg += ResponseCode.ShopPayAccountIsNotExist.Description() + "\r\n";
                    task.IncreCount();
                    task.RetryCount += 1;
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }


                //申请进件信息
                var applyMentInfo = await _shopApplyRepository.GetInfoByShopAccountId(shopAccount.ID);
                if (applyMentInfo == null)
                {
                    task.ErrMsg += ResponseCode.ApplyMentInfoNotFound.Description() + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }

                //获取进件工单
                ShopApplyMentOrder order = await _applyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);
                if (order != null && order.WxMerchantState != MerchantState.Frozen && order.WxMerchantState != MerchantState.Rejected && order.WxMerchantState != MerchantState.Canceled)
                {
                    task.ErrMsg = "进件工单状态异常,此时状态为:" + order.WxMerchantState.Description();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                #region 删除旧有得进件信息，进件工单，生成新得
                //删除旧有得进件信息，进件工单，生成新得
                if (order != null && order.WxMerchantState == MerchantState.Canceled)
                {
                    if ((await _shopApplyMentsInfoRep.DeleteShopApplyMentsInfo(shopAccount.ID)))
                    {
                        applyMentInfo.ID = 0;
                        applyMentInfo.IsDel = false;
                        applyMentInfo.UpdateTime = DateTime.Now;
                        applyMentInfo.CreateTime = DateTime.Now;
                        await _shopApplyRepository.InsertAsync(applyMentInfo);
                    }

                    if ((await _applyMentOrderRep.DeleteShopApplyMentOrder(shopAccount.ID)))
                    {
                        order.ID = 0;
                        order.IsDel = false;
                        order.UpdateTime = DateTime.Now;
                        order.CreateTime = DateTime.Now;
                        order.ChannelOrderId = "";
                        order.ApplyMentOrderId = "";
                        await _applyMentOrderRep.InsertAsync(order);
                    }
                }
                #endregion

                X509Certificate2 x509;

                #region 获取电商平台账号
                PlatformAccount platformAccount = new PlatformAccount();
                if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform)
                {
                    platformAccount = await _platformAccountRepository.GetPlatformAccountByIdAndTypeAsync(shopAccount.PlatformAccountID, ApplyChannelType.WxPayNew);
                }
                else
                {
                    platformAccount = await _platformAccountRepository.GetPlatformAccountByMallIdAndTypeAsync(shopAccount.MallId, ApplyChannelType.WxPayNew);
                }
                if (platformAccount == null || platformAccount.ID <= 0)
                {
                    task.ErrMsg += "支付账号绑定电商平台账号失败";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                #endregion

                //验证证书合法性
                x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    task.ErrMsg += ResponseCode.MerchantCertIsIllegal.Description() + "\r\n";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                MerchantState merchantState = MerchantState.Rejected;
                var out_request_no = "APPLYMENT_" + applyMentInfo.AccountId + "_" + applyMentInfo.ID;
                //调用微信接口，创建进件单
                var result = await provider.CreateApplyMentOrder(x509, applyMentInfo, platformAccount);
                if (result != null)
                {
                    if (string.IsNullOrEmpty(result.code) && !string.IsNullOrEmpty(result.applyment_id))
                    {
                        applySuccess = true;
                        merchantState = MerchantState.Checking;
                    }
                    //验证进件工单
                    if (order == null || order.ID <= 0)
                    {
                        order = new ShopApplyMentOrder
                        {
                            MallId = shopAccount.AccountType != MerchantAccountType.MallcooPlatform ? applyMentInfo.MallId : 0,
                            ShopAccountId = applyMentInfo.AccountId,
                            ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no,
                            AccountType = shopAccount.AccountType,
                            ApplyTime = DateTime.Now,
                            ApplyUserId = task.ApplyUserId,
                            ApplyUserName = task.ApplyUserName,
                            Channel = ApplyMentChannel.WeiXin,
                            CreateTime = DateTime.Now,
                            ChannelOrderId = applySuccess ? result.applyment_id : "",
                            OrganizationType = applyMentInfo.OrganizationType,
                            ShopID = applyMentInfo.ShopId,
                            ShopShortName = applyMentInfo.ShopShortName,
                            ShopName = applyMentInfo.StoreName,
                            UpdateTime = DateTime.Now,
                            WxMerchantState = merchantState,
                            RejectReason = applySuccess ? "" : result.message,
                            LegalPerson = applyMentInfo.LegalPerson,
                            ContactName = applyMentInfo.ContactName,
                            IsOperatedSync = false,
                            PlatformAccountID = shopAccount.AccountType == MerchantAccountType.MallcooPlatform ? platformAccount.ID : 0,
                        };
                    }
                    else
                    {
                        order.ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no;
                        order.WxMerchantState = merchantState;
                        order.UpdateTime = DateTime.Now;
                        order.ApplyUserId = task.ApplyUserId;
                        order.ApplyUserName = task.ApplyUserName;
                        order.RejectReason = applySuccess ? "" : result.message;
                        order.OrganizationType = applyMentInfo.OrganizationType;
                        order.ShopShortName = applyMentInfo.ShopShortName;
                        order.ShopName = applyMentInfo.StoreName;
                        order.LegalPerson = applyMentInfo.LegalPerson;
                        order.ContactName = applyMentInfo.ContactName;
                        order.PlatformAccountID = shopAccount.AccountType == MerchantAccountType.MallcooPlatform ? platformAccount.ID : 0;
                        if (applySuccess && !string.IsNullOrEmpty(result.applyment_id))
                        {
                            order.ChannelOrderId = result.applyment_id;
                        }

                    }
                    if (order.ID > 0)
                    {
                        //跟新进件单
                        await _applyMentOrderRep.InsertOrUpdateAsync(order);
                    }
                    else
                    {
                        await _applyMentOrderRep.InsertAsync(order);
                    }
                    //获取进件工单状态表信息
                    ShopApplyMentOrderState shopApplyMentOrderState = await _applyStateRep.GetAsync(out_request_no);
                    if (shopApplyMentOrderState == null)
                    {
                        shopApplyMentOrderState = new ShopApplyMentOrderState
                        {
                            ID = out_request_no,
                            Channel = applyMentInfo.ApplyMentChannel,
                            ChannelOrderId = applySuccess ? result.applyment_id : "",
                            UpdateTime = DateTime.Now,
                            ApplymentState = merchantState,
                            CreateTime = DateTime.Now,
                            IsNeedEditVerify = true
                        };
                    }
                    else
                    {
                        shopApplyMentOrderState.UpdateTime = DateTime.Now;
                        shopApplyMentOrderState.ApplymentState = merchantState;

                    }
                    shopApplyMentOrderState.FinishResult = new FinishResult();
                    shopApplyMentOrderState.RejectedResult = new RejectedResult();
                    shopApplyMentOrderState.FrozenResult = new FrozenResult();
                    shopApplyMentOrderState.SignResult = new SignResult();
                    shopApplyMentOrderState.VerifyResult = new VerifyResult();
                    await _applyStateRep.InsertOrUpdateAsync(shopApplyMentOrderState);

                    if (!applySuccess)
                    {
                        task.ErrMsg += result.message;
                    }
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                }
                else
                {
                    task.ErrMsg += "接口调用失败" + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                task.ErrMsg += ex.Message + "---\r\n";
                task.IncreCount();
                await _taskRepository.InsertOrUpdateAsync(task);
                return false;
            }
            return applySuccess;
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ModifySettleMentResponse> ModifySettlement(Protocol.ModifySettleMentRequest request)
        {
            ModifySettleMentResponse response = new ModifySettleMentResponse
            {
                IsModifySuccess = false
            };

            X509Certificate2 x509;

            if (request.ShopAccountId <= 0 || string.IsNullOrEmpty(request.account_number))
            {
                throw new McPayException(ResponseCode.InvalidParam, "修改结算信息");
            }
            var shopAccount = await _shopAccountRepository.GetAsync(request.ShopAccountId);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            //申请进件信息
            var applyMentInfo = await _shopApplyRepository.GetInfoByShopAccountId(shopAccount.ID);
            if (applyMentInfo == null)
            {
                throw new McPayException(ResponseCode.ApplyMentInfoNotFound);
            }
            //获取进件工单
            ShopApplyMentOrder order = await _applyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);
            if (order == null || order.WxMerchantState != MerchantState.Finish)
            {
                throw new McPayException(ResponseCode.UpdateSettleMentFaild, "进件工单状态异常");
            }
            //电商平台账号Id
            long spAccountId = 0;

            //判断用户类型
            if (request.AccountType == MerchantAccountType.MallcooPlatform)
            {
                if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform && shopAccount.PlatformAccountID > 0)
                {
                    spAccountId = shopAccount.PlatformAccountID;
                }
                else
                {
                    throw new McPayException(ResponseCode.InvalidParam, "修改结算信息");
                }
            }
            //校验数据
            if (spAccountId <= 0 && request.MallId <= 0)
            {
                throw new McPayException(ResponseCode.InvalidParam);
            }
            //获取电商平台账号,得到商户证书
            PlatformAccount platformAccount = await _platformAccountRepository.GetPlatformAccountByApplyCategory(spAccountId, request.MallId, ApplyCategories.WxBusiness);
            if (platformAccount == null || platformAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.PlatformAccountBindIsError);
            }
            //验证证书合法性
            x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
            if (x509 == null || x509.GetRSAPrivateKey() == null)
            {
                throw new McPayException(ResponseCode.MerchantCertIsIllegal);
            }
            WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
            //调用微信接口，修改结算信息
            var result = await provider.ModifySettlement(x509, request, platformAccount);

            if (result != null && string.IsNullOrEmpty(result.code) && !string.IsNullOrEmpty(result.application_no))
            {
                response.IsModifySuccess = true;

                //修改支付账号银行卡信息
                WxPayBankAccount banAccount = new WxPayBankAccount
                {
                    AccountBank = request.account_bank,
                    AccountNumber = request.account_number
                };
                //获取微信收付通配置关联关系
                string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusiness}";
                var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
                if (applyConfigRelation == null || applyConfigRelation.ApplyConfigId <= 0)
                {
                    throw new McPayException(ResponseCode.UpdateSettleMentFaild, "配置关联关系不存在");
                }
                //获取进件账号配置
                var applyAccountConfig = await _applyAccountConfigRep.GetAsync(applyConfigRelation.ApplyConfigId);
                if (applyAccountConfig == null)
                {
                    throw new McPayException(ResponseCode.UpdateSettleMentFaild, "进件账号配置不存在");
                }

                var wxAcccountExt = BsonSerializer.Deserialize<WxBusineseAccountExtend>(applyAccountConfig.ApplyAccountExtend);
                if (wxAcccountExt != null)
                {
                    wxAcccountExt.AccountBank = request.account_bank;
                    wxAcccountExt.BankAccountNum = request.account_number;
                }
                //修改商户支付账号结算信息
                applyAccountConfig.ApplyAccountExtend = wxAcccountExt.ToBsonDocument();
                await _applyAccountConfigRep.UploadExtendInfo(applyAccountConfig);

                order.SettleMentStatus = ModifySettlementStatus.Submitted;
                order.SettleMentAuditDetail = "";
                order.ApplicationNo = result.application_no;
                //修改进件工单，结算信息状态
                await _applyMentOrderRep.UpdateSettleMentStatus(order);

                //修改进件信息结算状态
                applyMentInfo.SettleMentStatus = ModifySettlementStatus.Submitted;
                applyMentInfo.SettleMentAuditDetail = "系统汇款验证中";
                applyMentInfo.ApplicationNo = result.application_no;
                await _shopApplyRepository.UpdateSettleMentStatus(applyMentInfo);

                //创建结算信息查询任务
                //十分钟以后查询结算信息，间隔一小时执行一次
                await _querySettlementTaskRep.InsertAsync(new ApplyMentQuerySettlementTask
                {
                    ShopAccountId = shopAccount.ID,
                    Interval = 3600,
                    NextExeTime = DateTime.Now.AddSeconds(600)
                });
            }
            else
            {

                order.SettleMentStatus = ModifySettlementStatus.Failed;
                order.SettleMentAuditDetail = result.message;
                order.ApplicationNo = "";
                //修改进件工单，结算信息状态
                await _applyMentOrderRep.UpdateSettleMentStatus(order);

                //修改进件信息结算状态
                applyMentInfo.SettleMentStatus = ModifySettlementStatus.Failed;
                applyMentInfo.SettleMentAuditDetail = result.message;
                applyMentInfo.ApplicationNo = "";
                await _shopApplyRepository.UpdateSettleMentStatus(applyMentInfo);

                throw new McPayException(ResponseCode.UpdateSettleMentFaild, result.message);
            }

            return response;
        }
        /// <summary>
        /// 同步申请进件工单（猫管家小程序使用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ApplyMentOrderResponse> CreateMallApplyMentOrderSync(ApplyMentOrderRequest request)
        {
            ApplyMentOrderResponse response = new ApplyMentOrderResponse();
            bool applySuccess = false;

            var shopAccount = await _shopAccountRepository.GetAsync(request.MchId);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }

            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "CreateMallApplyMentOrder-" + shopAccount.MallId + "-" + shopAccount.ID;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                try
                {
                    if (!lockResult.GetLockResult())
                    {
                        throw new McPayException(ResponseCode.ResourceBusy);
                    }

                    //申请进件信息
                    var applyMentInfo = await _shopApplyRepository.GetInfoByShopAccountId(shopAccount.ID);

                    if (applyMentInfo == null)
                    {
                        throw new McPayException(ResponseCode.ApplyMentInfoNotFound);
                    }

                    //获取进件工单
                    ShopApplyMentOrder order = await _applyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);
                    if (order != null && order.WxMerchantState != MerchantState.Frozen && order.WxMerchantState != MerchantState.Rejected && order.WxMerchantState != MerchantState.Canceled)
                    {
                        throw new McPayException(ResponseCode.ApplyMentOrderStateIsError);
                    }


                    if (order != null && order.WxMerchantState == MerchantState.Canceled)
                    {

                        if ((await _shopApplyMentsInfoRep.DeleteShopApplyMentsInfo(shopAccount.ID)))
                        {

                            applyMentInfo.ID = 0;
                            applyMentInfo.IsDel = false;
                            applyMentInfo.UpdateTime = DateTime.Now;
                            applyMentInfo.CreateTime = DateTime.Now;
                            await _shopApplyRepository.InsertAsync(applyMentInfo);
                        }

                        if ((await _applyMentOrderRep.DeleteShopApplyMentOrder(shopAccount.ID)))
                        {
                            order.ID = 0;
                            order.IsDel = false;
                            order.UpdateTime = DateTime.Now;
                            order.CreateTime = DateTime.Now;
                            order.ChannelOrderId = "";
                            order.ApplyMentOrderId = "";
                            await _applyMentOrderRep.InsertAsync(order);
                        }
                    }

                    PlatformAccount platformAccount = new PlatformAccount();
                    X509Certificate2 x509;

                    if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform)
                    {
                        platformAccount = await _platformAccountRepository.GetPlatformAccountByIdAndTypeAsync(shopAccount.PlatformAccountID, ApplyChannelType.WxPayNew);
                    }
                    else
                    {
                        platformAccount = await _platformAccountRepository.GetPlatformAccountByMallIdAndTypeAsync(shopAccount.MallId, ApplyChannelType.WxPayNew);
                    }

                    if (platformAccount == null || platformAccount.ID <= 0)
                    {
                        throw new McPayException(ResponseCode.PlatformAccountBindIsError);
                    }
                    //验证证书合法性
                    x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                    if (x509 == null || x509.PrivateKey == null)
                    {
                        throw new McPayException(ResponseCode.MerchantCertIsIllegal);
                    }
                    WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                    MerchantState merchantState = MerchantState.Rejected;
                    var out_request_no = "APPLYMENT_" + applyMentInfo.AccountId + "_" + applyMentInfo.ID;
                    //调用微信接口，创建进件单
                    var result = await provider.CreateApplyMentOrder(x509, applyMentInfo, platformAccount);
                    if (result != null)
                    {
                        if (string.IsNullOrEmpty(result.code) && !string.IsNullOrEmpty(result.applyment_id))
                        {
                            applySuccess = true;
                            merchantState = MerchantState.Checking;
                            response.ApplyMentOrderId = out_request_no;
                            response.ChannelOrderId = result.applyment_id;
                        }
                        //更改商户基本信息
                        shopAccount.PlatformAccountID = platformAccount.ID;
                        shopAccount.UpdateTime = DateTime.Now;
                        shopAccount.Updator = applyMentInfo.Updator;
                        shopAccount.UpdatorId = applyMentInfo.UpdatorId;
                        await _shopAccountRepository.UpdateOneShopAccount(shopAccount);

                        //更新进件记录
                        ShopApplyRecord record = new ShopApplyRecord
                        {
                            MallId = shopAccount.MallId,
                            ShopAccountId = shopAccount.ID,
                            ShopId = shopAccount.ShopID,
                            ApplyMentStatus = ApplyMentStatus.Applying,
                            ShopShortName = applyMentInfo.ShopShortName,
                            OrganizationType = (int)applyMentInfo.OrganizationType,
                            ApplyChannel = ApplyChannelType.WxPayNew,
                            Name = shopAccount.ShopName,
                            AccountType = shopAccount.AccountType,
                            ChannelMerchantNum = "",
                            ChannelShopNum = "",
                            ChannelSettleNum = "",
                            ChannelMchId = "",
                            UpdateTime = DateTime.Now,
                            UpdatorId = applyMentInfo.UpdatorId,
                            Updator = applyMentInfo.Updator,
                            ID = $"{shopAccount.ID}_{(int)ApplyChannelType.WxPayNew}"
                        };
                        await _applyRecordRep.InsertOrUpdateChannelApplyRecord(record);

                        //验证进件工单
                        if (order == null || order.ID <= 0)
                        {
                            order = new ShopApplyMentOrder
                            {
                                MallId = shopAccount.AccountType != MerchantAccountType.MallcooPlatform ? applyMentInfo.MallId : 0,
                                ShopAccountId = applyMentInfo.AccountId,
                                ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no,
                                AccountType = shopAccount.AccountType,
                                ApplyTime = DateTime.Now,
                                ApplyUserId = request.ApplyUserId,
                                ApplyUserName = request.ApplyUserName,
                                Channel = ApplyMentChannel.WeiXin,
                                CreateTime = DateTime.Now,
                                ChannelOrderId = applySuccess ? result.applyment_id : "",
                                OrganizationType = applyMentInfo.OrganizationType,
                                ShopID = applyMentInfo.ShopId,
                                ShopShortName = applyMentInfo.ShopShortName,
                                ShopName = applyMentInfo.StoreName,
                                UpdateTime = DateTime.Now,
                                WxMerchantState = merchantState,
                                RejectReason = applySuccess ? "" : result.message,
                                LegalPerson = applyMentInfo.LegalPerson,
                                ContactName = applyMentInfo.ContactName
                            };
                        }
                        else
                        {
                            order.ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no;
                            order.WxMerchantState = merchantState;
                            order.UpdateTime = DateTime.Now;
                            order.ApplyUserId = request.ApplyUserId;
                            order.ApplyUserName = request.ApplyUserName;
                            order.RejectReason = applySuccess ? "" : result.message;
                            order.OrganizationType = applyMentInfo.OrganizationType;
                            order.ShopShortName = applyMentInfo.ShopShortName;
                            order.ShopName = applyMentInfo.StoreName;
                            order.LegalPerson = applyMentInfo.LegalPerson;
                            order.ContactName = applyMentInfo.ContactName;
                            if (applySuccess)
                            {
                                order.ChannelOrderId = result.applyment_id;
                            }

                        }
                        if (order.ID > 0)
                        {
                            //跟新进件单
                            await _applyMentOrderRep.InsertOrUpdateAsync(order);
                        }
                        else
                        {
                            await _applyMentOrderRep.InsertAsync(order);
                        }
                        //获取进件工单状态表信息
                        ShopApplyMentOrderState shopApplyMentOrderState = await _applyStateRep.GetAsync(out_request_no);
                        if (shopApplyMentOrderState == null)
                        {
                            shopApplyMentOrderState = new ShopApplyMentOrderState
                            {
                                ID = out_request_no,
                                Channel = ApplyMentChannel.WeiXin,
                                ChannelOrderId = applySuccess ? result.applyment_id : "",
                                UpdateTime = DateTime.Now,
                                ApplymentState = merchantState,
                                CreateTime = DateTime.Now,
                                IsNeedEditVerify = true
                            };
                        }
                        else
                        {
                            shopApplyMentOrderState.UpdateTime = DateTime.Now;
                            shopApplyMentOrderState.ApplymentState = merchantState;
                            if (applySuccess)
                            {
                                shopApplyMentOrderState.ChannelOrderId = result.applyment_id;
                            }
                        }
                        shopApplyMentOrderState.FinishResult = new FinishResult();
                        shopApplyMentOrderState.RejectedResult = new RejectedResult();
                        shopApplyMentOrderState.FrozenResult = new FrozenResult();
                        shopApplyMentOrderState.SignResult = new SignResult();
                        shopApplyMentOrderState.VerifyResult = new VerifyResult();
                        await _applyStateRep.InsertOrUpdateAsync(shopApplyMentOrderState);

                        return response;
                    }
                    else
                    {
                        throw new McPayException(ResponseCode.Error);
                    }
                }
                catch (Exception ex)
                {
                    throw new McPayException(ResponseCode.CreateApplyMentOrderFaild, ex.Message);
                }
            }
        }

        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="subMchId"></param>
        /// <returns></returns>
        public async Task<ModifySettleMentResponse> QuerySettlementInfo(long accountId)
        {
            ModifySettleMentResponse response = new ModifySettleMentResponse
            {
                IsModifySuccess = false
            };
            X509Certificate2 x509;
            //校验参数
            if (accountId <= 0)
            {
                throw new McPayException(ResponseCode.InvalidParam);
            }
            var shopAccount = await _shopAccountRepository.GetAsync(accountId);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsNotExist);
            }
            //电商平台账号Id
            long spAccountId = 0;
            if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform && shopAccount.PlatformAccountID > 0)
            {
                spAccountId = shopAccount.PlatformAccountID;
            }
            else
            {
                if (shopAccount.MallId <= 0)
                {
                    throw new McPayException(ResponseCode.ShopPayAccountIsError);
                }
            }
            //获取电商平台账号,得到商户证书
            PlatformAccount platformAccount = await _platformAccountRepository.GetPlatformAccountByApplyCategory(spAccountId, shopAccount.MallId, ApplyCategories.WxBusiness);
            if (platformAccount == null || platformAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.PlatformAccountBindIsError);
            }
            //验证证书合法性
            x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
            if (x509 == null || x509.PrivateKey == null)
            {
                throw new McPayException(ResponseCode.MerchantCertIsIllegal);
            }
            WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
            //拼接配置Id
            string channelConfigId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
            var channelPayAccountConfig = await _channelPayAccountConfigRep.GetAsync(channelConfigId);
            //微信商户号
            string wxMchId = channelPayAccountConfig != null ? channelPayAccountConfig.MchNum : "";
            //调用微信接口，查询结算信息
            var result = await provider.QuerySettlementInfo(x509, wxMchId, platformAccount);
            if (result == null)
            {
                response.IsModifySuccess = true;
            }
            else
            {
                throw new McPayException(ResponseCode.UpdateSettleMentFaild, result.message);
            }

            return response;
        }
    }
}
