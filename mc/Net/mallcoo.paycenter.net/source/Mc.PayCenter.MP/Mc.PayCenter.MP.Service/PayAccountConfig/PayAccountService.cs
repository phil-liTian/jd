using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Repository.PlatformAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using NLog.Filters;

namespace Mc.PayCenter.Service.PayAccountConfig
{
    [DependencyIoc(typeof(PayAccountService))]
    public class PayAccountService
    {
        static PayAccountRepository _repoisotry = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountRepository>();
        static PayAccountVersionRepository _versionRepository = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountVersionRepository>();
        //static PayAccountService _instance=null;
        static ShopPayAccountRepository _shopPayAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountRepository>();
        static ShopApplyMentOrderRepository _shopOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderRepository>();
        static ShopApplyMentsInfoRepository _shopApplyMentsRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentsInfoRepository>();

        static ShopApplyMentOrderStateRepository _applyMentOrderStateRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderStateRepository>();

        static PlatformAccountRepository _platformAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountRepository>();

        static PayDepositConfigRepository _depositConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<PayDepositConfigRepository>();

        static JdaShopApplyMentOrderRepository _jdaShopOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopApplyMentOrderRepository>();
        static JdaShopApplyMentsInfoRepository _jdaShopApplyMentsRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopApplyMentsInfoRepository>();

        static JdaShopAttachRecordRepository _jdaShopAttachRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopAttachRecordRepository>();

        //支付账号重构
        static ShopAccountRepository _shopAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopAccountRepository>();
        static ShopApplyConfigRelationRepository _shopApplyConfigRelationRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyConfigRelationRepository>();
        static ApplyAccountConfigRepository _applyAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ApplyAccountConfigRepository>();
        private ShopApplyRecordRepository _shopApplyRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyRecordRepository>();
        static ShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopChannelPayAccountConfigRepository>();

        static TransferApplyDataTaskRepository _transferApplyDataTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<TransferApplyDataTaskRepository>();

        //微信商圈
        static ShopWxApplyMentsInfoRepository _shopWxApplyMentsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopWxApplyMentsInfoRepository>();
        static ShopWxApplyMentOrderRepository _shopWxApplyMentOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopWxApplyMentOrderRepository>();

        static ShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopMallPayChannelConfigRepository>();

        //查询结算信息状态
        static ApplyMentQuerySettlementTaskRepository _applyMentQuerySettlementTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<ApplyMentQuerySettlementTaskRepository>();


        //public static PayAccountService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(PayAccountService))
        //                _instance = new PayAccountService();
        //        }
        //        return _instance;
        //    }
        //}
        public async Task SaveAccount(Entity.PayAccountConfig.PayAccountConfig account)
        {
            var origin = await _repoisotry.GetAsync(account.ID);
            if (origin != null)
            {
                account.Version = ++origin.Version;
            }
            var version = account.ToVersion();
            await _repoisotry.UpdateOneAsync(x => x.ID == account.ID, account, true);
            await _versionRepository.UpdateOneAsync(x => x.ID == version.ID, version, true);
        }
        public async Task<bool> Exist(string id)
        {
            return await _repoisotry.ExistsAsync(a => a.ID == id);
        }
        public async Task Remove(string id)
        {
            await _repoisotry.DeleteOneAsync(id);
            await _versionRepository.RemoveByAccountId(id);
        }

        public async Task<Tuple<List<Entity.PayAccountConfig.PayAccountConfig>, long>> GetPage(IEnumerable<long> mallList, AccountType accountType,
            long mallId, long projectId, long ruleid, int appid, int pageIndex, int pageSize)
        {
            return await _repoisotry.GetPage(mallList, accountType, mallId, projectId, ruleid, appid, pageIndex, pageSize);
        }

        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetByType(AccountType type, long mallId, int appid)
        {
            return await _repoisotry.GetByType(type, mallId, appid);
        }

        public async Task<Entity.PayAccountConfig.PayAccountConfig> GetById(string id)
        {
            return await _repoisotry.GetAsync(id);
        }
        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetByRuleId(long ruleId)
        {
            return await _repoisotry.GetListAsync(a => a.RuleId == ruleId);
        }
        /// <summary>
        /// 根据mallId和RuleId获取商户支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetByMallIdAppIdAccountType(long mallId, int appId, AccountType accountType)
        {
            return await _repoisotry.GetListAsync(a => a.MallId == mallId && a.AppId == appId && a.AccountType == accountType);
        }

        /// <summary>
        /// 根据mallId和RuleId获取商户支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetByMallIdAppId(long mallId, int appId)
        {
            return await _repoisotry.GetListAsync(a => a.MallId == mallId && a.AppId == appId);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<Entity.PayAccountConfig.PayAccountConfig>> GetPayAccountConfigsByMallId(long mallId)
        {
            return await _repoisotry.GetListAsync(a => a.MallId == mallId);
        }

        #region 商户支付账号
        /// <summary>
        /// 获取商户支付账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="accountType"></param>
        /// <param name="orgType"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="wxMchId"></param>
        /// <param name="shopId"></param>
        /// <param name="payBusinessStatus"></param>
        /// <param name="shopStatus"></param>
        /// <param name="jdaWhiteBillMchId"></param>
        /// <param name="jdaOrgType"></param>
        /// <param name="jdaApplyStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopAccountRecordModel>, long>> GetShopPayAccountPage(long mallId, string shopName, string accountType, string orgType, string applyMentStatus, string mchId,
                               long shopId, string applyChannel, string payBusinessStatus, string shopStatus, int pageIndex, int pageSize)
        {
            //获取电商平台账号
            List<long> platAccountIds = new List<long>();
            var platformAccounts = await _platformAccountRep.GetPlatformAccountsByMallId(mallId);
            if (platformAccounts != null && platformAccounts.Count > 0)
            {
                platAccountIds = platformAccounts.Select(p => p.ID).Distinct().ToList();
            }

            long dataCount = 0;
            List<ShopAccountRecordModel> result = new List<ShopAccountRecordModel>();
            var shopAccountList = new List<ShopAccount>();

            List<long> shopAccountIds = new List<long>();

            if (!string.IsNullOrEmpty(applyChannel) && (!string.IsNullOrEmpty(orgType) || !string.IsNullOrEmpty(applyMentStatus) || !string.IsNullOrEmpty(mchId)))
            {
                var tupleShopAccountId = await _shopApplyRecordRep.GetPage(mallId, shopName, accountType, orgType, applyMentStatus, mchId, shopId, applyChannel, 0, 0);
                shopAccountIds = tupleShopAccountId.Item1;
                var tupleShopAccounts = await _shopAccountRep.GetPage(mallId, platAccountIds, accountType, shopStatus,
                      payBusinessStatus, shopId, shopName, shopAccountIds, pageIndex, pageSize);
                shopAccountList = tupleShopAccounts.Item1;
                dataCount = tupleShopAccounts.Item2;
            }
            else
            {
                var tupleShopAccounts = await _shopAccountRep.GetPage(mallId, platAccountIds, accountType, shopStatus, payBusinessStatus,
                    shopId, shopName, shopAccountIds, pageIndex, pageSize);
                shopAccountList = tupleShopAccounts.Item1;
                dataCount = tupleShopAccounts.Item2;
            }

            if (shopAccountList != null && shopAccountList.Count > 0)
            {
                List<long> accountIdList = shopAccountList.Select(p => p.ID).ToList();

                var applyRecordList = await _shopApplyRecordRep.GetApplyRecoordsByIds(accountIdList);

                var configRelationList = await _shopApplyConfigRelationRep.GetListByMchIdList(accountIdList);

                var configIds = configRelationList.Select(p => p.ApplyConfigId).ToList();

                List<ApplyAccountConfig> ApplyAccountConfigList = await _applyAccountConfigRep.GetApplyAccountConfigList(configIds);

                var shopMallPayChannelConfigList = await _shopMallPayChannelConfigRep.GetEnabledConfigByMallId(mallId);

                var wxNewPayConfig = shopMallPayChannelConfigList.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                ShopAccountRecordModel model;
                foreach (var itemShopAccount in shopAccountList)
                {
                    model = new ShopAccountRecordModel();
                    model.ID = itemShopAccount.ID;
                    model.MallId = itemShopAccount.MallId;
                    model.MallName = itemShopAccount.MallName;
                    model.ShopID = itemShopAccount.ShopID;
                    model.ShopName = itemShopAccount.ShopName;
                    model.AccountType = itemShopAccount.AccountType;
                    model.ShopStatus = itemShopAccount.ShopStatus;
                    model.Version = itemShopAccount.Version;
                    model.PayBusinessStatus = itemShopAccount.PayBusinessStatus;

                    if (model.PayBusinessStatus == PayBusinessStatus.Normal)
                    {
                        var jdConfigRetion = configRelationList.Where(p => p.ShopAccountId == itemShopAccount.ID).FirstOrDefault();
                    }
                    var itemApplyRecords = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID).ToList();
                    //获取进件记录
                    var wxRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();
                    var jdWhiteBillRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.JdaWhiteBill).FirstOrDefault();
                    var jdQrRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.JdaHeLiQrPay).FirstOrDefault();
                    var jdPosRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.JdaHeLiPosPay).FirstOrDefault();
                    var wxCircleRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();
                    var allInPayRecord = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && o.ApplyChannel == ApplyChannelType.AllInSharing).FirstOrDefault();

                    //允许重置进件的状态列表
                    var allowResetStateList = new ApplyMentStatus[] { ApplyMentStatus.Applying, ApplyMentStatus.ApplyFinished };

                    //判断是否允许重置进件
                    var allowResetRecordList = applyRecordList.Where(o => o.ShopAccountId == itemShopAccount.ID && allowResetStateList.Contains(o.ApplyMentStatus)).ToList();
                    if (allowResetRecordList != null && allowResetRecordList.Count > 0)
                    {
                        model.IsAllowReset = true;
                    }
                    if (wxRecord != null)
                    {
                        model.WxApplyMentStatus = wxRecord.ApplyMentStatus;
                        model.WxMchId = wxRecord.ChannelMerchantNum;

                        var wxOrgType = (OrganizationType)wxRecord.OrganizationType;
                        model.WxOrgTypeDesc = wxOrgType.Description();
                        model.ShopShortName = wxRecord.ShopShortName;

                        if (wxRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished && wxNewPayConfig != null && wxNewPayConfig.Extend != null)
                        {
                            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);

                            if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.ShopIds.Contains(itemShopAccount.ShopID))
                            {
                                model.IsShowBusinessInfo = true;
                            }
                        }
                    }
                    if (jdWhiteBillRecord != null)
                    {
                        var jdOrgType = (JdACustomerType)jdWhiteBillRecord.OrganizationType;
                        model.JdaOrgTypeDesc = jdOrgType.Description();
                        model.JdaCustomerNum = jdWhiteBillRecord.ChannelMerchantNum;
                        model.JdaShopNum = jdWhiteBillRecord.ChannelShopNum;
                        model.WhiteBillMchId = jdWhiteBillRecord.ChannelMchId;
                        model.WhiteBillApplyMentStatus = jdWhiteBillRecord.ApplyMentStatus;
                        //获取白条息费配置
                        if (model.WhiteBillApplyMentStatus == ApplyMentStatus.ApplyFinished)
                        {
                            var jdConfigRetion = configRelationList.Where(p => p.ShopAccountId == itemShopAccount.ID && p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                            var configId = jdConfigRetion != null ? jdConfigRetion.ApplyConfigId : 0;
                            var jdConfig = await _applyAccountConfigRep.GetAsync(configId);

                            if (jdConfig != null && jdConfig.ApplyAccountExtend != null)
                            {
                                //获取聚合账号扩展信息
                                var jdaAccount = BsonSerializer.Deserialize<JdaApplyAccountExtend>(jdConfig.ApplyAccountExtend);
                                model.MerchantFee = jdaAccount != null && jdaAccount.MerchantFee.HasValue && (bool)jdaAccount.MerchantFee;
                            }
                        }
                    }
                    if (jdQrRecord != null)
                    {
                        model.QrApplyMentStatus = jdQrRecord.ApplyMentStatus;
                        model.JdaCustomerNum = jdQrRecord.ChannelMerchantNum;
                        model.JdaShopNum = jdQrRecord.ChannelShopNum;

                    }
                    if (jdPosRecord != null)
                    {
                        model.PosApplyMentStatus = jdPosRecord.ApplyMentStatus;
                    }

                    if (wxCircleRecord != null)
                    {
                        model.WxbCircleApplyMentStatus = wxCircleRecord.ApplyMentStatus;
                        var paymentAccountType = (ReceiversType)wxCircleRecord.OrganizationType;
                        model.WxbCirclePayAccountTypeDesc = paymentAccountType == ReceiversType.MERCHANT_ID ? "公司微信收款账号" : "个人微信收款账号";
                        model.WxbCricleMchId = wxCircleRecord.ChannelMchId;
                    }

                    if (allInPayRecord != null)
                    {
                        model.AllInPayApplyMentStatus = allInPayRecord.ApplyMentStatus;
                        model.AllInPayMchId = allInPayRecord.ChannelMerchantNum;
                    }

                    result.Add(model);
                }
            }
            return new Tuple<List<ShopAccountRecordModel>, long>(result, dataCount);

        }

        /// <summary>
        /// 获取商场收款账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="accountType"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopPayAccount>, long>> GetPopList(long mallId, string shopName, string accountType,
      string applyMentStatus, int pageIndex, int pageSize)
        {
            return await _shopPayAccountRep.GetPopList(mallId, shopName, accountType, applyMentStatus, pageIndex, pageSize);
        }

        /// <summary>
        /// 进件工单列表
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="wxMerchantState"></param>
        /// <param name="organizationType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopApplyMentOrder>, long>> GetShopApplyMentOrderPage(long mallId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType, string wxMerchantState, string organizationType,
                      string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId, int pageIndex, int pageSize)
        {

            long platformAccountId = 0;
            var platformAccount = await _platformAccountRep.GetPlatformAccountByMallIdAndType(mallId, ApplyCategories.WxBusiness);

            if (platformAccount != null && platformAccount.ID > 0 && (!platformAccount.BusinessType.HasValue || platformAccount.BusinessType == ApplyCategories.WxBusiness))
            {
                platformAccountId = platformAccount.ID;
            }
            return await _shopOrderRepository.GetPage(mallId, platformAccountId, applyMentOrderId, shopName, shopId, mchId, accountType, wxMerchantState, organizationType,
                applyStartTime, applyEndTime, applyUserName, channel, shopAccountId, pageIndex, pageSize);
        }


        /// <summary>
        /// 根据商户账号Id查询进件订单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetShopApplyMentOrderByShopAccountId(long shopAccountId)
        {
            return await _shopOrderRepository.GetOrderByShopAccountId(shopAccountId);
        }

        /// <summary>
        /// 根据进件单号获取进件工单
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetShopApplyMentOrderByOrderId(string applyMentOrderId)
        {
            return await _shopOrderRepository.GetOrderByApplyMentOrderId(applyMentOrderId);
        }


        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> InsertOrUpdateShopApplyMentOrder(ShopApplyMentOrder request)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();

            if (request.ID > 0)
            {
                await _shopOrderRepository.UpdateOneAsync(x => x.ID == request.ID, request);
            }
            else
            {
                await _shopOrderRepository.InsertAsync(request);
            }
            return dic;
        }


        /// <summary>
        /// UNDO    通过商户名称，获取商户账号，用于查询
        /// </summary>
        /// <returns></returns>
        public async Task<ShopAccount> GetShopPayAccountByShopName(long mallId, string shopName)
        {
            long platformAccountId = 0;
            var platformAccount = await _platformAccountRep.GetPlatformAccountByMallId(mallId);

            if (platformAccount != null && platformAccount.ID > 0)
            {
                platformAccountId = platformAccount.ID;
            }
            return await _shopAccountRep.GetShopAccountByShopName(mallId, shopName, platformAccountId);
        }
        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="applyMentId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetShopApplyMentInfo(long applyMentId)
        {
            return await _shopApplyMentsRepository.GetAsync(applyMentId);
        }


        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="applyMentId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetShopApplyMentInfoByShopId(long shopId)
        {
            return await _shopApplyMentsRepository.GetShopApplyMentInfoByShopId(shopId);
        }

        /// <summary>
        /// 获取进件信息
        /// </summary>
        /// <param name="applyMentId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetInfoByShopAccountId(long accountId)
        {
            return await _shopApplyMentsRepository.GetInfoByShopAccountId(accountId);
        }

        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> UpdateShopApplyMent(ShopApplyMentsInfo request)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            await _shopApplyMentsRepository.UpdateOneAsync(x => x.ID == request.ID, request);

            return dic;
        }
        /// <summary>
        /// 插入进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> InsertShopApplyMent(ShopApplyMentsInfo request)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            await _shopApplyMentsRepository.InsertAsync(request);
            return dic;
        }

        /// <summary>
        /// 根据进件单号获取二维码地址
        /// </summary>
        /// <param name="applyMentId"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task<string> GetQRCodeUrl(string applyMentOrderId)
        {
            string response = "";
            var orderStateInfo = await _applyMentOrderStateRep.GetAsync(applyMentOrderId);
            if (orderStateInfo != null)
            {
                if (orderStateInfo.ApplymentState == MerchantState.NeedSign)
                {
                    response = orderStateInfo.SignResult != null ? orderStateInfo.SignResult.SignUrl : "";
                }
                else if (orderStateInfo.ApplymentState == MerchantState.AccountNeedVerify)
                {
                    response = orderStateInfo.VerifyResult != null && !string.IsNullOrEmpty(orderStateInfo.VerifyResult.LegalValidationUrl) ? orderStateInfo.VerifyResult.LegalValidationUrl : "";
                }
            }
            return response;
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> UpdateSettleMentInfo(ShopApplyMentsInfo request)
        {

            return await _shopApplyMentsRepository.UpdateSettleMentInfo(request);
        }

        /// <summary>
        /// 获取进件结果
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrderState> GetApplyMentOrderResult(string applyMentOrderId)
        {
            var orderStateInfo = await _applyMentOrderStateRep.GetAsync(applyMentOrderId);
            return orderStateInfo;
        }

        /// <summary>
        /// 获取正常状态的商户
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetNormalShopPayAccountByShopId(long shopId)
        {
            return await _shopPayAccountRep.GetNormalShopPayAccountByShopId(shopId);
        }

        /// <summary>
        /// 获取单个商户进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopApplyMentOrder>, long>> GetSingleShopApplyMentOrderPage(long mallId, long shopAccountId, int pageIndex, int pageSize)
        {
            return await _shopOrderRepository.GetShopApplyMentOrderPage(mallId, shopAccountId, pageIndex, pageSize);
        }

        /// <summary>
        /// 根据多个商户号Id,查询多个进件工单表
        /// </summary>
        /// <param name="shopAccountIds"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetOrderByShopAccountIds(List<long> shopAccountIds)
        {
            return await _shopOrderRepository.GetOrderByShopAccountIds(shopAccountIds);
        }


        /// <summary>
        /// 重置进件
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>

        public async Task<Tuple<bool, string>> DoRestApplyMentInfo(long shopAccountId, int channel, int initVersion, string updator, long updatorId)
        {
            bool flag = false;
            //获取支付账号信息
            var shopAccount = await _shopAccountRep.GetAsync(shopAccountId);

            #region 校验商户支付账号信息

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                return new Tuple<bool, string>(flag, string.Format("商户账号ID[{0}]不存在", shopAccountId));
            }
            if (shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                return new Tuple<bool, string>(flag, string.Format("商户账号状态异常: {0}", shopAccountId, shopAccount.ShopStatus.Description()));
            }
            if (shopAccount.Version != initVersion)
            {
                return new Tuple<bool, string>(flag, "该商户支付账号信息已变更，请刷新页面");
            }

            #endregion

            //是否需要更改业务支付状态
            bool isNeedEdit = false;

            var applyRecordList = await _shopApplyRecordRep.GetApplyRecordByAccountId(shopAccountId);
            var jdaAccount = applyRecordList.Where(p => p.ApplyChannel != ApplyChannelType.WxPayNew && p.ApplyChannel != ApplyChannelType.WxBusinessCirclePay && p.ApplyChannel != ApplyChannelType.AllInSharing && p.ApplyMentStatus == ApplyMentStatus.ApplyFinished).FirstOrDefault();
            var wxAccount = applyRecordList.Where(p => p.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();
            var wxCircleAccount = applyRecordList.Where(p => p.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();
            var allInAccount = applyRecordList.Where(p => p.ApplyChannel == ApplyChannelType.AllInSharing).FirstOrDefault();

            //京东白条进件
            if (channel == (int)PayChannel.JdAggregate)
            {
                //当前支付业务状态正常，并且其他渠道非进件完成
                if (shopAccount.PayBusinessStatus == PayBusinessStatus.Normal && (wxAccount == null || wxAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished)
                    && (wxCircleAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished) && (allInAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished))
                {
                    isNeedEdit = true;
                }
                //删除京东进件信息
                await _jdaShopApplyMentsRep.DeleteInfoById(shopAccountId);
                //删除京东进件工单
                await _jdaShopOrderRepository.DeleteJdOrderByAccountId(shopAccountId);

                //删除进件记录
                foreach (var item in applyRecordList)
                {
                    if (item.ApplyChannel == ApplyChannelType.WxPayNew || item.ApplyChannel == ApplyChannelType.WxBusinessCirclePay || item.ApplyChannel == ApplyChannelType.AllInSharing)
                    {
                        continue;
                    }

                    await _shopApplyRecordRep.DeleteOneAsync(item.ID);
                }

                //删除关联关系
                string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.JdAggregate}";
                await _shopApplyConfigRelationRep.DeleteOneAsync(relationId);

                //删除渠道支付账号
                var applyAccountConfigList = await _shopChannelPayAccountConfigRep.GetConfigListByAccountId(shopAccountId);
                foreach (var item in applyAccountConfigList)
                {
                    if (item.Channel == (int)PayChannel.WxPayNew || item.Channel == (int)PayChannel.WxBusinessCirclePay)
                    {
                        continue;
                    }
                    await _shopChannelPayAccountConfigRep.DeleteOneAsync(item.ID);
                }
                //重置支付账号
                flag = await _shopAccountRep.ResetShopAccount(shopAccountId, isNeedEdit, updator, updatorId);
            }
            //微信收付通进件
            else if (channel == (int)PayChannel.WxPayNew)
            {
                if (shopAccount.PayBusinessStatus == PayBusinessStatus.Normal && (jdaAccount == null || jdaAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished)
                   && (wxCircleAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished) && (allInAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished))
                {
                    isNeedEdit = true;
                }
                //删除进件信息
                await _shopApplyMentsRepository.DeleteShopApplyMentsInfo(shopAccountId);
                //删除进件工单
                await _shopOrderRepository.DeleteShopApplyMentOrder(shopAccountId);

                //删除进件记录
                if (wxAccount != null)
                {
                    await _shopApplyRecordRep.DeleteOneAsync(wxAccount.ID);
                }
                //删除关联关系
                string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusiness}";
                await _shopApplyConfigRelationRep.DeleteOneAsync(relationId);

                //删除渠道支付账号
                string payAccountConfigId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
                await _shopChannelPayAccountConfigRep.DeleteOneAsync(payAccountConfigId);

                //重置支付账号
                flag = await _shopAccountRep.ResetShopAccount(shopAccountId, isNeedEdit, updator, updatorId);
            }

            //微信商圈收付通进件
            else if (channel == (int)PayChannel.WxBusinessCirclePay)
            {
                if (shopAccount.PayBusinessStatus == PayBusinessStatus.Normal && (jdaAccount == null || jdaAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished)
                   && (wxAccount == null || wxAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished) && (allInAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished))
                {
                    isNeedEdit = true;
                }

                if (shopAccount.AccountType == MerchantAccountType.Mall)
                {
                    //删除进件信息
                    await _shopWxApplyMentsInfoRep.DeleteShopWxApplyMentsInfo(shopAccountId, ApplyCategories.WxBusinessCircle);
                    //删除进件工单
                    await _shopWxApplyMentOrderRep.DeleteShopWxApplyMentOrder(shopAccountId, ApplyCategories.WxBusinessCircle);
                }

                //删除进件记录
                if (wxCircleAccount != null)
                {
                    await _shopApplyRecordRep.DeleteOneAsync(wxCircleAccount.ID);
                }
                //删除关联关系
                string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusinessCircle}";
                await _shopApplyConfigRelationRep.DeleteOneAsync(relationId);

                //删除渠道支付账号
                string payAccountConfigId = $"{shopAccount.ID}_{(int)PayChannel.WxBusinessCirclePay}";
                await _shopChannelPayAccountConfigRep.DeleteOneAsync(payAccountConfigId);

                //重置支付账号
                flag = await _shopAccountRep.ResetShopAccount(shopAccountId, isNeedEdit, updator, updatorId);
            }

            else if (channel == (int)PayChannel.AllInSharing)
            {
                if (shopAccount.PayBusinessStatus == PayBusinessStatus.Normal && (jdaAccount == null || jdaAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished)
              && (wxAccount == null || wxAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished) && (allInAccount == null || wxCircleAccount.ApplyMentStatus != ApplyMentStatus.ApplyFinished))
                {
                    isNeedEdit = true;
                }
                //删除进件记录
                if (allInAccount != null)
                {
                    await _shopApplyRecordRep.DeleteOneAsync(allInAccount.ID);
                    //删除渠道支付账号
                    string payAccountConfigId = $"{shopAccount.ID}_{(int)PayChannel.AllInSharing}";
                    await _shopChannelPayAccountConfigRep.DeleteOneAsync(payAccountConfigId);

                    //删除关联关系
                    string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusiness}";
                    await _shopApplyConfigRelationRep.DeleteOneAsync(relationId);

                }
                //重置支付账号
                flag = await _shopAccountRep.ResetShopAccount(shopAccountId, isNeedEdit, updator, updatorId);
            }
            return new Tuple<bool, string>(flag, flag ? "重置进件成功" : "重置进件失败");
        }


        /// <summary>
        /// 修改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="status"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeBusinessStatus(long shopAccountId, PayBusinessStatus status, int initVersion, string updator, long updatorId)
        {
            bool flag = false;

            var shopAccount = await _shopAccountRep.GetAsync(shopAccountId);

            if (shopAccount == null)
            {
                return new Tuple<bool, string>(flag, string.Format("商户账号ID[{0}]不存在", shopAccountId));
            }
            if (shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                return new Tuple<bool, string>(flag, string.Format("商户账号状态异常: {0}", shopAccountId, shopAccount.ShopStatus.Description()));
            }
            if (shopAccount.Version != initVersion)
            {
                return new Tuple<bool, string>(flag, "该商户支付账号信息已变更，请刷新页面");
            }
            //修改支付业务状态
            flag = await _shopAccountRep.ChangeBusinessStatus(shopAccountId, status, updator, updatorId);
            return new Tuple<bool, string>(flag, flag ? "修改成功" : "修改失败");
        }

        /// <summary>
        /// 保存保证金配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task SaveDepositConfig(PayDepositConfig config)
        {
            await _depositConfigRep.UpdateOneAsync(a => a.ID == config.ID, config, true);
        }

        /// <summary>
        /// 获取商场保证金配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PayDepositConfig> GetDepositConfig(long id)
        {
            return await _depositConfigRep.GetAsync(id);
        }

        /// <summary>
        /// 获取商户报证金信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ApplyAccountConfig> GetShopDepositInfo(long id)
        {
            string relationId = $"{id}_{(int)ApplyCategories.WxBusiness}";

            var configRelation = await _shopApplyConfigRelationRep.GetOneById(relationId);

            if (configRelation == null || configRelation.ApplyConfigId < 1)
            {
                return null;
            }
            return await _applyAccountConfigRep.GetAsync(configRelation.ApplyConfigId);
        }
        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> QueryConfigListById(long id)
        {
            return await _shopChannelPayAccountConfigRep.GetConfigListByAccountId(id);
        }


        /// <summary>
        /// 修改商户保证金信息
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="depositType"></param>
        /// <param name="depositAmount"></param>
        /// <param name="initVersion"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DoEditShopDepositInfo(long shopAccountId, ShopDepositType depositType, decimal depositAmount, int initVersion, string updator, long updatorId)
        {


            var shopAccount = await _shopAccountRep.GetAsync(shopAccountId);

            if (shopAccount == null || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                return new Tuple<bool, string>(false, string.Format("商户账号ID[{0}]异常", shopAccountId));
            }

            if (shopAccount.Version != initVersion)
            {
                return new Tuple<bool, string>(false, "该商户支付账号信息已变更，请刷新页面");
            }

            //获取商户所有进件渠道配置关联信息，目前微信收付通和聚合支付，要把所有渠道的渠道商户配置的保证金都调整
            var configRelationList = await _shopApplyConfigRelationRep.GetListByMchId(shopAccountId);

            if (configRelationList == null || configRelationList.Count < 1)
            {
                return new Tuple<bool, string>(false, "关联关系不存在");
            }

            bool flag = true;
            foreach (var configRelation in configRelationList)
            {
                //获取进件账号配置表
                var applyAccountConfig = await _applyAccountConfigRep.GetAsync(configRelation.ApplyConfigId);
                if (applyAccountConfig == null)
                {
                    return new Tuple<bool, string>(false, "账号配置不存在");
                }
                applyAccountConfig.UpdateTime = DateTime.Now;
                applyAccountConfig.Updator = updator;
                applyAccountConfig.UpdatorId = updatorId;
                applyAccountConfig.ShopDepositAmount = depositAmount;
                applyAccountConfig.ShopDepositType = depositType;

                //修改商户保证金信息
                var isEdit = await _applyAccountConfigRep.EditShopDepositInfo(applyAccountConfig);
                if (!isEdit)
                {
                    flag = false;
                }
            }
            return new Tuple<bool, string>(flag, flag ? "修改成功" : "修改失败");
        }

        #endregion


        /// <summary>
        /// 分页获取京东聚合进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="merchantState"></param>
        /// <param name="orgType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<JdaShopApplyMentOrder>, long>> GetJdaApplyMentOrderPage(long mallId, string applyMentOrderId, string shopName, string mchId, string shopNum, string merchantState, string orgType,
                    string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId, int pageIndex, int pageSize)
        {

            return await _jdaShopOrderRepository.GetPage(mallId, applyMentOrderId, shopName, mchId, shopNum, merchantState, orgType,
                applyStartTime, applyEndTime, applyUserName, channel, shopAccountId, pageIndex, pageSize);
        }


        /// <summary>
        /// 修改商户息费承担状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="isMerchantFee"></param>
        /// <param name="initVersion"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeMerchantFee(long shopAccountId, int initVersion, string updator, long updatorId)
        {
            bool flag = false;

            var shopAccount = await _shopAccountRep.GetAsync(shopAccountId);

            if (shopAccount == null || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
            {
                return new Tuple<bool, string>(flag, string.Format("商户账号ID[{0}]异常", shopAccountId));
            }

            if (shopAccount.Version != initVersion)
            {
                return new Tuple<bool, string>(flag, "该商户支付账号信息已变更，请刷新页面");
            }
            //拼接Id
            string relationId = $"{shopAccountId}_{(int)ApplyCategories.JdAggregate}";

            var configRelation = await _shopApplyConfigRelationRep.GetOneById(relationId);
            if (configRelation == null)
            {
                return new Tuple<bool, string>(flag, "关联关系不存在");
            }
            //获取进件账号配置表
            var applyAccountConfig = await _applyAccountConfigRep.GetAsync(configRelation.ApplyConfigId);
            if (applyAccountConfig == null)
            {
                return new Tuple<bool, string>(flag, "账号配置不存在");
            }
            //获取
            var jdaApplyAccountExt = BsonSerializer.Deserialize<JdaApplyAccountExtend>(applyAccountConfig.ApplyAccountExtend);
            //商户承担息费设置
            //由顾客承担息费改为由商户承担息费
            if (jdaApplyAccountExt != null && jdaApplyAccountExt.MerchantFee == false)
            {
                jdaApplyAccountExt.MerchantFee = true;
            }
            else
            {
                //关闭状态，由商户承担息费改为由顾客承担息费
                jdaApplyAccountExt.MerchantFee = false;
            }

            applyAccountConfig.UpdateTime = DateTime.Now;
            applyAccountConfig.Updator = updator;
            applyAccountConfig.UpdatorId = updatorId;
            applyAccountConfig.ApplyAccountExtend = jdaApplyAccountExt.ToBsonDocument();
            //修改息费承担状态
            flag = await _applyAccountConfigRep.UpdateApplyAccountConfig(applyAccountConfig);
            return new Tuple<bool, string>(flag, flag ? "修改成功" : "修改失败");
        }




        #region 刷数据

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public async Task<string> EditMallShopPayAccountByPage(int index)
        {
            int count = 0;
            try
            {
                var list = await _shopPayAccountRep.GetListAsync(l => l.ID > (index - 1) * 10000 && l.ID <= (index * 10000) && l.ID != 2);

                foreach (var item in list)
                {
                    if (item.AccountGroup == null || item.AccountGroup.JdaWhiteBillApplyAccount == null)
                    {
                        continue;
                    }
                    item.AccountGroup.JdaWhiteBillApplyAccount.MerchantFee = false;
                    item.UpdateTime = DateTime.Now;
                    await _shopPayAccountRep.UpdateOneAsync(x => x.ID == item.ID, item, false);
                    count++;
                }

                return "成功" + count.ToString();
            }
            catch (Exception ex)
            {

                return ex.Message + count.ToString();

            }
        }

        /// <summary>
        /// 插入迁移数据任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<string> InsertTransferApplyDataTask(TransferApplyDataTask task)
        {
            await _transferApplyDataTaskRep.InsertAsync(task);

            return "插入成功";
        }



        /// <summary>
        /// 刷数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public async Task<string> InsertMallShopAccountByPage(int index)
        {
            int count = 0;
            try
            {
                var list = await _shopPayAccountRep.GetListAsync(l => l.ID > (index - 1) * 10000 && l.ID <= (index * 10000));
                ShopAccount shopAccount;
                foreach (var shopPayAccount in list)
                {

                    shopAccount = new ShopAccount();
                    shopAccount.ID = shopPayAccount.ID;
                    shopAccount.MallId = shopPayAccount.MallId;
                    shopAccount.MallName = shopPayAccount.MallName;
                    shopAccount.ShopID = shopPayAccount.ShopID;
                    shopAccount.ShopName = shopPayAccount.ShopName;
                    shopAccount.Version = shopPayAccount.Version;
                    shopAccount.AccountType = shopPayAccount.AccountType;
                    shopAccount.ShopStatus = shopPayAccount.ShopStatus;
                    shopAccount.PayBusinessStatus = shopPayAccount.PayBusinessStatus;
                    shopAccount.PlatformAccountID = shopPayAccount.PlatformAccountID;
                    shopAccount.UpdateTime = shopPayAccount.UpdateTime;
                    shopAccount.Updator = shopPayAccount.Updator;
                    shopAccount.CreateTime = shopPayAccount.CreateTime;
                    shopAccount.UpdatorId = shopPayAccount.UpdatorId;
                    var bools = await _shopAccountRep.UpdateOneAsync(x => x.ID == shopAccount.ID, shopAccount, true);

                    count++;
                }
                return "成功" + count.ToString();
            }
            catch (Exception ex)
            {

                return ex.Message + count.ToString();

            }
        }


        /// <summary>
        /// 重置图片Num
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<string> UpdateAttachRecordAttachNum(long shopId)
        {
            var shopAccount = await _shopPayAccountRep.GetNormalShopPayAccountByShopId(shopId);
            if (shopAccount != null && shopAccount.ID > 0)
            {
                var result = await _jdaShopAttachRecordRep.UpdateAttachRecordAttachNum(shopAccount.MallId, shopAccount.ShopID);
                if (result)
                {
                    return "成功";
                }
                else
                {
                    return "成功0条";
                }
            }
            else
            {
                return "数据不存在";
            }
        }
        #endregion

        #region 商户账号重构

        /// <summary>
        /// 根据Id获取商户账号
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> QueryShopAccountById(long accountId)
        {
            return await _shopAccountRep.GetAsync(accountId);
        }

        /// <summary>
        /// 插入商户账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task InsertShopAccount(ShopAccount account)
        {
            await _shopAccountRep.InsertAsync(account);
        }

        /// <summary>
        /// 保存商户账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task SaveShopAccount(ShopAccount account)
        {
            var origin = await _shopAccountRep.GetAsync(account.ID);
            if (origin != null)
            {
                account.Version = ++origin.Version;
            }
            await _shopAccountRep.UpdateOneAsync(x => x.ID == account.ID, account, true);
        }



        #endregion

        #region 刷商场支付渠道基础数据



        public async Task<string> DoBrushMallPayChannelConfig()
        {
            int wxbCount = 0;
            int jdaCount = 0;


            var jdaApplyOrders = await _jdaShopOrderRepository.GetAllJdaOrder();

            if (jdaApplyOrders != null && jdaApplyOrders.Count > 0)
            {

                var jdaMallIds = jdaApplyOrders.Select(p => p.MallId).Distinct().ToList();

                foreach (var mallId in jdaMallIds)
                {
                    //四方聚合配置
                    string jdaConfigId = $"{mallId}_{(int)ApplyCategories.JdAggregate}";
                    ShopMallPayChannelConfig shopJdaConfig = new ShopMallPayChannelConfig
                    {
                        ID = jdaConfigId,
                        MallId = mallId,
                        Enabled = true,
                        ApplyCategories = ApplyCategories.JdAggregate,
                        Updator = "system",
                        UpdatorId = 0,
                        UpdateTime = DateTime.Now
                    };

                    await _shopMallPayChannelConfigRep.EditShopMallPayChannelConfig(shopJdaConfig);

                    jdaCount++;
                }

            }
            return $"微信刷{wxbCount}条记录，京东刷{jdaCount}条记录";
        }

        #endregion

        //刷结算信息状态数据
        public async Task<string> SettlementInfoDoBrush()
        {
            int settletmentCount = 0;

            var settlementOrders = await _shopOrderRepository.GetSubmittedSettlementOrder();


            if (settlementOrders != null && settlementOrders.Count > 0)
            {
                foreach (var settlementOrder in settlementOrders)
                {

                    //创建结算信息查询任务
                    //十分钟以后查询结算信息，间隔一小时执行一次
                    await _applyMentQuerySettlementTaskRep.InsertAsync(new Entity.TaskModel.ApplyMentQuerySettlementTask
                    {
                        ShopAccountId = settlementOrder.ShopAccountId,
                        Interval = 3600,
                        NextExeTime = DateTime.Now.AddSeconds(600)
                    });


                    settletmentCount++;
                }
            }
            return $"执行刷{settletmentCount}条记录";
        }

        #region 通联支付

        /// <summary>
        /// 商户通联账号配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="channelMerchantNum"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ShopAllInPayConfig(long mallId, long shopAccountId, string channelMerchantNum, ApplyMentStatus applyMentStatus, long userId, string userName)
        {

            var shopAccount = await _shopAccountRep.GetAsync(x => x.ID == shopAccountId && x.ShopStatus != Enum.ShopPayAccount.ShopState.Deleted);
            if (shopAccount == null || shopAccount.MallId != mallId)
            {
                return new Tuple<bool, string>(false, "参数错误,未获取到商户账户信息");
            }

            var shopAccountApply = await GetByShopAccountIdAndChannel(shopAccountId, ApplyChannelType.AllInSharing);
            await InsertOrUpdateShopApplyRecord(mallId, shopAccountId, channelMerchantNum, applyMentStatus, userId, userName, shopAccount, shopAccountApply);
            return new Tuple<bool, string>(true, "保存成功");
        }

        /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="applyChannel"></param>
        /// <returns></returns>
        public async Task<ShopApplyRecord> GetByShopAccountIdAndChannel(long shopAccountId, ApplyChannelType applyChannel)
        {
            return await _shopApplyRecordRep.GetAsync(x => x.ApplyChannel == applyChannel && x.ShopAccountId == shopAccountId);
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="channelMerchantNum"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="shopAccount"></param>
        /// <param name="shopAccountApply"></param>
        /// <returns></returns>
        public async Task InsertOrUpdateShopApplyRecord(long mallId, long shopAccountId, string channelMerchantNum, ApplyMentStatus applyMentStatus, long userId, string userName, ShopAccount shopAccount, ShopApplyRecord shopAccountApply)
        {
            //暂时仅启用的情况下添加 ShopChannelPayAccountConfig配置，更新isDel
            await _shopChannelPayAccountConfigRep.InsertOrUpdateAsync(shopAccountId, mallId, shopAccount.ShopID, channelMerchantNum, PayChannel.AllInSharing, applyMentStatus == ApplyMentStatus.ApplyFinished, userId, userName);

            //激活
            if (applyMentStatus == ApplyMentStatus.ApplyFinished && shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
            {
                await _shopAccountRep.UpdateOneAsync(x => x.ID == shopAccount.ID && x.PayBusinessStatus == PayBusinessStatus.WaitActive, x => x.Set(t => t.PayBusinessStatus, PayBusinessStatus.Normal)
                 .Set(t => t.UpdateTime, DateTime.Now)
                 .Inc(t => t.Version, 1));
            }

            shopAccountApply = new ShopApplyRecord();
            shopAccountApply.ID = $"{shopAccount.ID}_{(int)ApplyChannelType.AllInSharing}";
            shopAccountApply.MallId = mallId;
            shopAccountApply.ShopAccountId = shopAccountId;
            shopAccountApply.ApplyChannel = ApplyChannelType.AllInSharing;
            shopAccountApply.ApplyMentStatus = applyMentStatus;
            shopAccountApply.ShopId = shopAccount.ShopID;
            shopAccountApply.ShopShortName = shopAccount.ShopName;
            shopAccountApply.OrganizationType = (int)ReceiversType.MERCHANT_ID;
            shopAccountApply.ChannelMerchantNum = channelMerchantNum;
            shopAccountApply.ChannelMchId = channelMerchantNum;
            shopAccountApply.AccountType = shopAccount.AccountType;
            shopAccountApply.Name = shopAccount.ShopName;
            shopAccountApply.UpdateTime = DateTime.Now;
            shopAccountApply.UpdatorId = userId;
            shopAccountApply.Updator = userName;
            await _shopApplyRecordRep.FindOneAndUpdateAsync(x => x.ID == shopAccountApply.ID, updateEntity: shopAccountApply, isUpsert: true, writeConcern: WriteConcern.Acknowledged);

            //添加进件账号配置表
            ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
            {
                ChannelMerchantNum = channelMerchantNum,
                ShopDepositType = ShopDepositType.Mall,
                ApplyCategories = ApplyCategories.AllInSharing,
                MallId = shopAccount.MallId,
                UpdateTime = DateTime.Now,
                ApplyAccountExtend = null,
                Updator=userName,
                UpdatorId=userId
            };
            var shopApplyConfigRelation =await _shopApplyConfigRelationRep.GetAsync($"{shopAccount.ID}_{(int)ApplyCategories.AllInSharing}");
            applyAccountConfig.ID = shopApplyConfigRelation?.ApplyConfigId ?? 0;
            //插入数据
            await _applyAccountConfigRep.InsertOrUpdateApplyAccountConfig(applyAccountConfig);
            //添加关联关系
            if (applyAccountConfig.ID > 0)
            {
                ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                {
                    ID = $"{shopAccount.ID}_{(int)ApplyCategories.AllInSharing}",
                    ShopAccountId = shopAccount.ID,
                    ApplyConfigId = applyAccountConfig.ID,
                    MallId = shopAccount.MallId,
                    ApplyCategories = ApplyCategories.AllInSharing,
                    UpdateTime = DateTime.Now,
                    Updator = shopAccount.Updator,
                    UpdatorId = shopAccount.UpdatorId
                };
                //插入数据
                await _shopApplyConfigRelationRep.InsertOrUpdateShopApplyConfigRelation(relation);
            }
        }

        #region 通联支付
        /// <summary>
        /// 获取商圈收付通进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetAllInByMallIDAndChannelType(long mallId, ApplyChannelType applyChannel)
        {
            return await _shopApplyRecordRep.GetListAsync(x => x.MallId == mallId && x.ApplyChannel == applyChannel);
        }

        /// <summary>
        /// 获取商场商户账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetByMallId(long mallId)
        {
            return await _shopAccountRep.GetListAsync(x => x.MallId == mallId && x.ShopStatus != Enum.ShopPayAccount.ShopState.Deleted, sortExp: x => x.CreateTime, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
        }

        /// <summary>
        /// 获取商场商户账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetByAccountIds(long mallId, List<long> shopAccountIds)
        {
            return await _shopAccountRep.GetListAsync(x => x.MallId == mallId && shopAccountIds.Contains(x.ID) && x.ShopStatus != Enum.ShopPayAccount.ShopState.Deleted, sortExp: x => x.CreateTime, sortType: MallCoo.Framework.MongoDB.SortType.Descending);
        }

        /// <summary>
        /// 获取商户指定类型账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopAccountIds"></param>
        /// <param name="applyChannel"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetByMallIdAndAccountIds(long mallId, List<long> shopAccountIds, ApplyChannelType applyChannel)
        {
            return await _shopApplyRecordRep.GetListAsync(x => x.MallId == mallId && x.ApplyChannel == applyChannel && shopAccountIds.Contains(x.ShopAccountId));
        }

        /// <summary>
        /// 删除 shopapplyrecord 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task DelShopApplyRecordById(string id)
        {
            await _shopApplyRecordRep.DeleteOneAsync(id);
        }
        #endregion
        #endregion
    }
}
