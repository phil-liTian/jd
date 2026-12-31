using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.PayAccount;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Const;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson.Serialization;
using SkyWalking.NetworkProtocol.V3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IShopPayAccountService))]
    public class ShopPayAccountService : IShopPayAccountService
    {

        private IShopPayAccountRepository _shopPayAccountRepository;
        private IPlatformAccountRepository _PlatformAccountRepository;

        private IShopAccountRepository _ShopAccountRepository;

        private IShopApplyRecordRepository _shopApplyRecordRep;

        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;

        private IApplyAccountConfigRepository _applyAccountConfigRep;

        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        //商户进件材料仓储
        private IShopApplymentDataRepository _shopApplymentDataRep;

        //商场支付渠道基础配置
        private IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;

        //缓存服务
        private ICacheService _cacheService;

        //
        private IPayChannelRepository _channelRepository;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public ShopPayAccountService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {

            services = _services;

            _shopPayAccountRepository = ObjectFactory.GetInstance<IShopPayAccountRepository>(_services);
            _PlatformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);

            _ShopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);

            _shopApplyRecordRep = ObjectFactory.GetInstance<IShopApplyRecordRepository>(_services);

            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);

            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);

            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            //商户进件材料仓储
            _shopApplymentDataRep = ObjectFactory.GetInstance<IShopApplymentDataRepository>(_services);

            //商场支付渠道基础配置
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);

            //缓存服务
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            //
            _channelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }

        /// <summary>
        /// 获取商户收款账号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopPayAccountQueryResult>> GetShopPayAccounts(ShopPayAccountQueryRequest request)
        {
            PayResponse<ShopPayAccountQueryResult> result = new PayResponse<ShopPayAccountQueryResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ShopPayAccountQueryResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }
            //获取商户账号列表
            var shopAccountList = await _ShopAccountRepository.GetShopAccountByShopIds(request.ShopIds);
            List<ShopPayAccountQueryModel> shopPayAccountQueryModelList = new List<ShopPayAccountQueryModel>();
            ShopPayAccountQueryModel model = new ShopPayAccountQueryModel();

            if (shopAccountList != null && shopAccountList.Count > 0)
            {
                List<long> mchIds = shopAccountList.Select(p => p.ID).ToList();

                var allChannelPayAcocounts = await _channelPayAccountConfigRep.GetListByMchIds(mchIds);
                //获取商户进件记录列表
                var allShopApplyRecords = await _shopApplyRecordRep.QueryListByMchIds(mchIds);

                var mallIds = shopAccountList.Select(p => p.MallId).Distinct().ToList();
                //获取商场支付渠道基础配置
                var allShopMallPayChannelConfigs = await _shopMallPayChannelConfigRep.GetEnabledListByMallIds(mallIds);

                foreach (var item in shopAccountList)
                {
                    model = new ShopPayAccountQueryModel()
                    {
                        ShopId = item.ShopID,
                        CanUse = false,
                        ChannelPayAccounts = new List<ChannelPayAccountDetail>()
                    };
                    //获取本商场支付渠道基础
                    var mallPayChannelConfigs = allShopMallPayChannelConfigs.Where(p => p.MallId == item.MallId).ToList();

                    //判断业务支付状态以及该商场的支付渠道基础配置
                    if (mallPayChannelConfigs != null && mallPayChannelConfigs.Count > 0 && item.PayBusinessStatus == PayBusinessStatus.Normal)
                    {
                        var shopChannelPayAccounts = allChannelPayAcocounts.Where(x => x.ShopAccountId == item.ID).ToList();

                        var shopApplyRecords = allShopApplyRecords.Where(x => x.ShopAccountId == item.ID).ToList();

                        if (!request.DataSource.HasValue)
                        {
                            ChannelPayAccountDetail channelPayAccount;
                            foreach (var ItemAccount in shopApplyRecords)
                            {
                                //判断商场该渠道是否启用
                                var enabled = CheckPayChannelConfigEnabled(mallPayChannelConfigs, ItemAccount.ApplyChannel, request.PayTarget);
                                //判断是否进件成功
                                if (enabled && ItemAccount != null && ItemAccount.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                                {
                                    channelPayAccount = new ChannelPayAccountDetail()
                                    {
                                        ApplyChannel = ItemAccount.ApplyChannel,
                                        ApplyChannelName = ItemAccount.ApplyChannel.Description()
                                    };
                                    model.ChannelPayAccounts.Add(channelPayAccount);
                                }
                            }
                        }
                        else
                        {
                            //微信小程序
                            if (request.DataSource == 1)
                            {
                                //判断商场电商收付通是否启用
                                var enabled = CheckPayChannelConfigEnabled(mallPayChannelConfigs, ApplyChannelType.WxPayNew, request.PayTarget);

                                //获取电商收付通进件记录
                                var wxBusinessRecord = shopApplyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();

                                if (enabled && wxBusinessRecord != null && wxBusinessRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                                {
                                    var wxChannelAccount = new ChannelPayAccountDetail()
                                    {
                                        ApplyChannel = ApplyChannelType.WxPayNew,
                                        ApplyChannelName = ApplyChannelType.WxPayNew.Description()
                                    };
                                    model.ChannelPayAccounts.Add(wxChannelAccount);
                                }

                                //判断商场商圈收付通是否启用
                                var wxbCircleEnabled = CheckPayChannelConfigEnabled(mallPayChannelConfigs, ApplyChannelType.WxBusinessCirclePay, request.PayTarget);

                                //获取商圈收付通进件记录
                                var wxbCircleRecord = shopApplyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();

                                if (wxbCircleEnabled && wxbCircleRecord != null && wxbCircleRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                                {
                                    var wxbCircleChannelAccount = new ChannelPayAccountDetail()
                                    {
                                        ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                                        ApplyChannelName = ApplyChannelType.WxBusinessCirclePay.Description()
                                    };
                                    model.ChannelPayAccounts.Add(wxbCircleChannelAccount);
                                }

                                //判断商场四方聚合是否启用
                                var jdaWhiteBillEnabled = CheckPayChannelConfigEnabled(mallPayChannelConfigs, ApplyChannelType.JdaWhiteBill, request.PayTarget);

                                //获取白条进件记录
                                var jdaWhiteBillRecord = shopApplyRecords.Where(p => p.ApplyChannel == ApplyChannelType.JdaWhiteBill).FirstOrDefault();

                                if (jdaWhiteBillEnabled && jdaWhiteBillRecord != null && jdaWhiteBillRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                                {
                                    var jdChannelAccount = new ChannelPayAccountDetail()
                                    {
                                        ApplyChannel = ApplyChannelType.JdaWhiteBill,
                                        ApplyChannelName = ApplyChannelType.JdaWhiteBill.Description()
                                    };
                                    model.ChannelPayAccounts.Add(jdChannelAccount);
                                }
                            }
                            //H5
                            else if (request.DataSource == 2)
                            {

                                //判断商场四方聚合是否启用
                                var jdaQrEnabled = CheckPayChannelConfigEnabled(mallPayChannelConfigs, ApplyChannelType.JdaHeLiQrPay, request.PayTarget);

                                //获取码付进件记录
                                var jdaQrRecord = shopApplyRecords.Where(p => p.ApplyChannel == ApplyChannelType.JdaHeLiQrPay).FirstOrDefault();

                                if (jdaQrEnabled && jdaQrRecord != null && jdaQrRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                                {
                                    var jdChannelAccount = new ChannelPayAccountDetail()
                                    {
                                        ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                                        ApplyChannelName = ApplyChannelType.JdaHeLiQrPay.Description()
                                    };
                                    model.ChannelPayAccounts.Add(jdChannelAccount);
                                }

                            }
                        }
                        //判断是否可以正常使用
                        model.CanUse = model.ChannelPayAccounts.Count > 0 ? true : false;
                    }
                    shopPayAccountQueryModelList.Add(model);
                }
            }
            //验证账号
            if (shopPayAccountQueryModelList.Count <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                result.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                return result;
            }
            result.Data.ShopPayAccountsDetail = shopPayAccountQueryModelList;
            return result;
        }

        /// <summary>
        /// 根据渠道获取商户支付账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="accounts"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private TAccount GetShopTAccount<TAccount>(List<SettleAccount> accounts, int channel) where TAccount : SettleAccount
        {
            TAccount result = null;
            result = accounts?.FirstOrDefault(a => a.Channel == channel) as TAccount;
            return result;
        }
        /// <summary>
        /// 同步获取支付账号（迁移数据使用）
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="shopAccount"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public TAccount GetApplyAccountInfoSync<TAccount>(ShopPayAccount shopAccount, int channel) where TAccount : SettleAccount
        {
            var result = GetShopTAccount<TAccount>(shopAccount?.AccountGroup.Accounts, channel);
            return result;
        }

        /// <summary>
        /// 获取商户支付账号(迁移数据使用)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetShopPayAccountById(long Id)
        {
            return await _shopPayAccountRepository.GetAsync(Id);
        }

        #region 支付账号底层重构


        #region 商户账号相关
        /// <summary>
        /// 获取商户账号(不关心店铺状态)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShopAccount> QueryShopAccountById(long Id)
        {
            return await _ShopAccountRepository.GetAsync(Id);
        }

        /// <summary>
        /// 获取商户账号
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetNormalShopAccountById(long Id)
        {
            return await _ShopAccountRepository.GetShopAccountById(Id);
        }
        /// <summary>
        /// 根据ShopId获取商户账号
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetNormalShopAccountByShopId(long shopId)
        {
            return await _ShopAccountRepository.GetAccountByShopId(shopId);
        }


        /// <summary>
        /// 进件成功，更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> SuccessDoSetShopAccount(long shopAccountId)
        {
            return await _ShopAccountRepository.SuccessDoSetShopAccount(shopAccountId);
        }

        /// <summary>
        /// 更新商户账号
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOneShopAccount(ShopAccount entity)
        {
            return await _ShopAccountRepository.UpdateOneShopAccount(entity);
        }

        /// <summary>
        /// 更新或者插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOneOrInsertShopAccount(ShopAccount entity)
        {
            return await _ShopAccountRepository.UpdateOneOrInsertShopAccount(entity);
        }

        #endregion


        #region 进件记录相关

        /// <summary>
        /// 更新渠道进件记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateChannelApplyRecord(ShopApplyRecord record)
        {
            return await _shopApplyRecordRep.InsertOrUpdateChannelApplyRecord(record, true);
        }


        #endregion


        /// <summary>
        /// 根据Id获取进件记录
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShopApplyRecord> GetShopApplyRecordById(string Id)
        {
            return await _shopApplyRecordRep.GetApplyRecordById(Id);
        }

        /// <summary>
        /// 获取进件记录列表
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetShopApplyRecordByMchId(long mchId)
        {
            return await _shopApplyRecordRep.GetShopApplyRecordByMchId(mchId);
        }

        /// <summary>
        /// 更新进件记录
        /// </summary>
        /// <param name="recored"></param>
        /// <returns></returns>
        public async Task UpdateApplyRecord(ShopApplyRecord recored)
        {
            await _shopApplyRecordRep.InsertOrUpdateAsync(recored);
        }
        /// <summary>
        /// 进件记录成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> SuccessDoSetApplyRecord(string id, string channelMchId)
        {
            return await _shopApplyRecordRep.SuccessDoSetApplyRecord(id, channelMchId);
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<bool> SetMerchantInfo(ShopApplyRecord record)
        {
            return await _shopApplyRecordRep.SetMerchantInfo(record);
        }

        /// <summary>
        /// 获取商户渠道支付账号配置列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetChannelPayAccountConfigsByMchId(long mchId)
        {
            return await _channelPayAccountConfigRep.GetChannelPayAccountConfigsByMchId(mchId);
        }

        /// <summary>
        /// 更新渠道支付账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> UpdateShopChannelPayAccountConfig(ShopChannelPayAccountConfig config)
        {
            return await _channelPayAccountConfigRep.InsertOrUpdateApplyAccountConfig(config);
        }
        /// <summary>
        /// 更新进件账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task InsertOrUpdateApplyAccountConfig(ApplyAccountConfig config)
        {
            await _applyAccountConfigRep.InsertOrUpdateApplyAccountConfig(config);
        }
        /// <summary>
        /// 获取进件账号配置
        /// </summary>
        /// <param name="merchantNum"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<ApplyAccountConfig> GetApplyAccountConfig(string merchantNum, ApplyCategories type)
        {
            return await _applyAccountConfigRep.GetApplyAccountConfig(merchantNum, type);
        }
        /// <summary>
        ///更新商户进件配置关联
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task InsertOrUpdateShopApplyConfigRelation(ShopApplyConfigRelation entity)
        {
            await _shopApplyConfigRelationRep.InsertOrUpdateShopApplyConfigRelation(entity);
        }


        /// <summary>
        /// 获取配置关联列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetApplyConfigRelationListByMchId(long mchId)
        {
            return await _shopApplyConfigRelationRep.GetListByMchId(mchId);
        }


        /// <summary>
        /// 根据ConfigId和类型获取关联关系
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyConfigRelation>> GetListByConfigIdAndCategories(long configId, ApplyCategories categories)
        {
            return await _shopApplyConfigRelationRep.GetListByConfigIdAndCategories(configId, categories);
        }

        /// <summary>
        /// 获取配置关联关系
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<ShopApplyConfigRelation> QueryApplyConfigRelationById(string id)
        {
            return await _shopApplyConfigRelationRep.GetAsync(id);
        }


        /// <summary>
        /// 查询商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ShopAccount> QueryShopAccountByShopNum(int payChannel, string mchId, string shopNum, long shopId)
        {
            if (shopId > 0)
            {
                return await _ShopAccountRepository.GetAccountByShopId(shopId);
            }
            else
            {
                //获取商户支付账号配置
                var data = await _channelPayAccountConfigRep.QueryShopChannelAccountByShopNum(payChannel, mchId, shopNum);

                if (data != null && data.ShopAccountId > 0)
                {
                    return await _ShopAccountRepository.GetShopAccountById(data.ShopAccountId);
                }
            }
            return null;
        }
        /// <summary>
        /// 获取渠道支付账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopChannelPayAccountConfig> GetChannelPayAccountConfigById(string id)
        {
            return await _channelPayAccountConfigRep.GetAsync(id);
        }




        #endregion



        #region 进件材料相关

        /// <summary>
        /// 获取进件材料
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplymentData> GetShopApplymentDataById(string id)
        {
            return await _shopApplymentDataRep.GetAsync(id);
        }

        #endregion


        #region  通用

        /// <summary>
        /// 验证商场进件渠道是否开通
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="applyChannel"></param>
        /// <returns></returns>
        private bool CheckPayChannelConfigEnabled(List<ShopMallPayChannelConfig> mallPayChannelConfigs, ApplyChannelType applyChannel, int payTarget)
        {
            bool result = false;

            switch (applyChannel)
            {
                case ApplyChannelType.WxPayNew:
                    //return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusiness);
                    var wxPayNewConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (payTarget > 0)
                    {
                        if (wxPayNewConfig != null && wxPayNewConfig.Extend != null)
                        {
                            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);
                            //已选中的应用
                            if (wxPayNewExt != null && wxPayNewExt.AppIds != null && wxPayNewExt.AppIds.Count > 0 && wxPayNewExt.AppIds.Contains(payTarget))
                            {
                                result = true;
                            }
                        }
                    }
                    else
                    {
                        result = wxPayNewConfig != null;
                    }
                    return result;
                case ApplyChannelType.WxBusinessCirclePay:
                    //return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusinessCircle);
                    var wxbCircleConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (payTarget > 0)
                    {
                        if (wxbCircleConfig != null && wxbCircleConfig.Extend != null)
                        {
                            var wxbCircleExtend = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCircleConfig.Extend);

                            if (wxbCircleExtend != null)
                            {
                                //已选中的应用
                                if (wxbCircleExtend.AppIds != null && wxbCircleExtend.AppIds.Count > 0 && wxbCircleExtend.AppIds.Contains(payTarget))
                                {
                                    result = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        result = wxbCircleConfig != null;
                    }
                    return result;
                case ApplyChannelType.JdaWhiteBill:
                case ApplyChannelType.JdaHeLiQrPay:
                case ApplyChannelType.JdaHeLiPosPay:
                    //return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.JdAggregate);
                    //聚合支付配置
                    var jdAggregateConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (payTarget > 0)
                    {
                        if (jdAggregateConfig != null && jdAggregateConfig.Extend != null)
                        {
                            JdAggregatePayBaseExt jdAggregateExt = BsonSerializer.Deserialize<JdAggregatePayBaseExt>(jdAggregateConfig.Extend);
                            if (jdAggregateExt != null)
                            {
                                //已选中的应用
                                if (jdAggregateExt.AppIds != null && jdAggregateExt.AppIds.Count > 0 && jdAggregateExt.AppIds.Contains(payTarget))
                                {
                                    result = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        result = jdAggregateConfig != null;
                    }
                    return result;

                default:
                    return true;
            }
        }

        /// <summary>
        /// 验证商场平台渠道是否开通
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        private bool CheckPayChannelConfigEnabledByPayChannel(List<ShopMallPayChannelConfig> mallPayChannelConfigs, int payChannel)
        {
            switch (payChannel)
            {

                case (int)PayChannel.WxPayNew:
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusiness);
                case (int)PayChannel.WxBusinessCirclePay:
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.WxBusinessCircle);
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaHeLiPosPay:
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaUmsPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaWhiteBill:
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.JdAggregate);
                case (int)PayChannel.AllInSharing:
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.AllInSharing);
                default:
                    return true;
            }
        }

        /// <summary>
        /// 根据支付渠道获取适用的应用列表
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        private List<int> GetAllowedPayTargetListByPayChannel(List<ShopMallPayChannelConfig> mallPayChannelConfigs, int payChannel)
        {
            List<int> payTargetList = new List<int>();
            switch (payChannel)
            {
                case (int)PayChannel.WxPayNew:
                    var wxPayNewConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();
                    if (wxPayNewConfig != null && wxPayNewConfig.Extend != null)
                    {
                        WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);
                        //已选中的应用
                        if (wxPayNewExt != null && wxPayNewExt.AppIds != null && wxPayNewExt.AppIds.Count > 0)
                        {
                            payTargetList.AddRange(wxPayNewExt.AppIds);
                        }
                    }
                    return payTargetList;
                case (int)PayChannel.WxBusinessCirclePay:
                    var wxbCircleConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                    if (wxbCircleConfig != null && wxbCircleConfig.Extend != null)
                    {
                        var wxbCircleExtend = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCircleConfig.Extend);

                        if (wxbCircleExtend != null)
                        {
                            //已选中的应用
                            if (wxbCircleExtend.AppIds != null && wxbCircleExtend.AppIds.Count > 0)
                            {
                                payTargetList.AddRange(wxbCircleExtend.AppIds);
                            }
                        }
                    }
                    return payTargetList;
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaHeLiPosPay:
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaUmsPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaWhiteBill:
                    //聚合支付配置
                    var jdAggregateConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    if (jdAggregateConfig != null && jdAggregateConfig.Extend != null)
                    {
                        JdAggregatePayBaseExt jdAggregateExt = BsonSerializer.Deserialize<JdAggregatePayBaseExt>(jdAggregateConfig.Extend);
                        if (jdAggregateExt != null)
                        {
                            //已选中的应用
                            if (jdAggregateExt.AppIds != null && jdAggregateExt.AppIds.Count > 0)
                            {
                                payTargetList.AddRange(jdAggregateExt.AppIds);
                            }
                        }
                    }
                    return payTargetList;
                case (int)PayChannel.AllInSharing:
                    //通联支付配置
                    var allInConfig = mallPayChannelConfigs.Where(p => p.ApplyCategories == ApplyCategories.AllInSharing).FirstOrDefault();
                    if (allInConfig != null && allInConfig.Extend != null)
                    {
                        AllInBaseExt allInExt = BsonSerializer.Deserialize<AllInBaseExt>(allInConfig.Extend);
                        if (allInExt != null)
                        {
                            //已选中的应用
                            if (allInExt.AppIds != null && allInExt.AppIds.Count > 0)
                            {
                                payTargetList.AddRange(allInExt.AppIds);
                            }
                        }
                    }
                    return payTargetList;
                default:
                    return payTargetList;
            }
        }
        #endregion




        /// <summary>
        /// 添加商户账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AddShopAccountResponse>> AddShopAccount(AddShopAccountRequest request)
        {
            PayResponse<AddShopAccountResponse> result = new PayResponse<AddShopAccountResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new AddShopAccountResponse()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }

            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = "AddShopAccount-" + request.MallId + "-" + request.ShopId;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 5);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }
                ShopAccount shopAccount;
                //获取商户账号列表
                shopAccount = await _ShopAccountRepository.GetAccountByShopId(request.ShopId);
                if (shopAccount != null && shopAccount.ID > 0)
                {
                    return result;
                }
                var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                {
                    MallID = request.MallId,
                    ShopID = request.ShopId,
                    IsIgoredStatus = false
                });

                if (shopResult != null && shopResult.Code == 1 && shopResult.Data != null)
                {
                    var shop = shopResult.Data;
                    shopAccount = new ShopAccount();
                    shopAccount.MallId = shop.MallID;
                    shopAccount.MallName = shop.MallName;
                    shopAccount.ShopID = shop.ShopID;
                    shopAccount.ShopName = shop.ShopName;
                    shopAccount.Version = 0;
                    shopAccount.AccountType = MerchantAccountType.Shop;
                    shopAccount.CreateTime = DateTime.Now;
                    shopAccount.ShopStatus = GetShopState(shop.Status);
                    shopAccount.PayBusinessStatus = PayBusinessStatus.WaitActive;
                    shopAccount.UpdateTime = DateTime.Now;
                    if (await _ShopAccountRepository.InsertAsync(shopAccount))
                    {
                        return result;
                    }
                    else
                    {
                        result.Code = (int)ResponseCode.AddShopAccountFail;
                        result.Message = ResponseCode.AddShopAccountFail.Description();
                        return result;
                    }
                }
                else
                {
                    result.Code = (int)ResponseCode.ShopIsNotExist;
                    result.Message = ResponseCode.ShopIsNotExist.Description();
                    return result;
                }
            }
        }


        /// <summary>
        /// 获取商户状态
        /// </summary>
        /// <param name="shopStatus"></param>
        /// <returns></returns>
        private Enum.ShopPayAccount.ShopState GetShopState(Mc.Mall.Service.ContractModel.ShopStatus shopStatus)
        {
            switch (shopStatus)
            {
                case Mall.Service.ContractModel.ShopStatus.Normal:
                    return Enum.ShopPayAccount.ShopState.Normal;
                //case ShopStatus.Freezed:
                case Mall.Service.ContractModel.ShopStatus.Freezed:
                    return Enum.ShopPayAccount.ShopState.Freezed;
                default:
                    return Enum.ShopPayAccount.ShopState.Deleted;
            }
        }


        /// <summary>
        /// 根据shopIds获取商户支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayPlatformShopPayAccountQueryResult>> GetShopPayAccountsByShopIds(PayPlatformShopPayAccountQueryRequest request)
        {
            PayResponse<PayPlatformShopPayAccountQueryResult> result = new PayResponse<PayPlatformShopPayAccountQueryResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new PayPlatformShopPayAccountQueryResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }
            //获取商户账号列表
            var shopAccountList = await _ShopAccountRepository.GetShopAccountByShopIds(request.ShopIds);
            List<PayPlatformShopPayAccountQueryModel> shopPayAccountQueryModelList = new List<PayPlatformShopPayAccountQueryModel>();
            PayPlatformShopPayAccountQueryModel model = new PayPlatformShopPayAccountQueryModel();

            if (shopAccountList != null && shopAccountList.Count > 0)
            {
                List<long> mchIds = shopAccountList.Select(p => p.ID).ToList();

                var allChannelPayAcocounts = await _channelPayAccountConfigRep.GetListByMchIds(mchIds);
                //获取商户进件记录列表
                var allShopApplyRecords = await _shopApplyRecordRep.QueryListByMchIds(mchIds);

                var mallIds = shopAccountList.Select(p => p.MallId).Distinct().ToList();
                //获取商场支付渠道基础配置
                var allShopMallPayChannelConfigs = await _shopMallPayChannelConfigRep.GetEnabledListByMallIds(mallIds);
                //查询支持合单支付得订单
                var channels = await _channelRepository.GetListAsync(p => p.SupportCombine);

                foreach (var item in shopAccountList)
                {
                    model = new PayPlatformShopPayAccountQueryModel()
                    {
                        ShopId = item.ShopID,
                        PayPlatformPayAccounts = new List<PlatformShopChannelPayAcccount>()
                    };
                    //获取本商场支付渠道基础
                    var mallPayChannelConfigs = allShopMallPayChannelConfigs.Where(p => p.MallId == item.MallId).ToList();

                    //判断业务支付状态以及该商场的支付渠道基础配置
                    if (mallPayChannelConfigs != null && mallPayChannelConfigs.Count > 0 && item.PayBusinessStatus == PayBusinessStatus.Normal)
                    {
                        var shopChannelPayAccounts = allChannelPayAcocounts.Where(x => x.ShopAccountId == item.ID).ToList();


                        foreach (var ItemAccount in shopChannelPayAccounts)
                        {
                            //判断商场进件大类是否启用
                            var applyCategoriesEnabled = CheckPayChannelConfigEnabledByPayChannel(mallPayChannelConfigs, ItemAccount.Channel);
                            var channelInfo = channels.Where(p => p.EnumValue == ItemAccount.Channel).FirstOrDefault();
                            if (applyCategoriesEnabled && channelInfo != null)
                            {
                                var platformShopChannelPayAccount = new PlatformShopChannelPayAcccount()
                                {
                                    DataSource = channelInfo.AllowPlatforms.ToList(),
                                    PayPlatform = new List<int>(),
                                    Channel = ItemAccount.Channel,
                                    PayTargetList = GetAllowedPayTargetListByPayChannel(mallPayChannelConfigs, ItemAccount.Channel)
                                };

                                bool isSupport = false;
                                foreach (var itemDict in PayPlatformAbilityRelationConst.PlatformPayAbilityRelationDict)
                                {
                                    //判断商场渠道是否启用
                                    var channelEnabled = channelInfo.AllowPlatforms.Intersect(itemDict.Value.ToArray()).Any();
                                    //判断是否支持
                                    if (channelEnabled)
                                    {
                                        isSupport = true;
                                        platformShopChannelPayAccount.PayPlatform.Add(itemDict.Key);
                                    }
                                }
                                if (isSupport)
                                {
                                    model.PayPlatformPayAccounts.Add(platformShopChannelPayAccount);
                                }
                            }
                        }

                    }
                    shopPayAccountQueryModelList.Add(model);
                }
            }
            //验证账号
            if (shopPayAccountQueryModelList.Count <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                result.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                return result;
            }
            result.Data.ShopPayAccountsDetail = shopPayAccountQueryModelList;
            return result;
        }



        /// <summary>
        /// 获取平台商场收款账号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PlatformMallPayAccountResult>> GetPlatformMallPayAccounts(PlatformMallPayAccountRequest request)
        {
            PayResponse<PlatformMallPayAccountResult> result = new PayResponse<PlatformMallPayAccountResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new PlatformMallPayAccountResult()
                {
                    MallId = request.MallId,
                    MallPayAccounts = new List<PlatformMallPayAccountModel>()
                }
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }

            PlatformMallPayAccountResult model = new PlatformMallPayAccountResult()
            {
                MallId = request.MallId,
                MallPayAccounts = new List<PlatformMallPayAccountModel>()
            };

            if (request.Type == (int)PaymentAccountType.UnifiedPayment)
            {
                #region 商圈统一收款商户号
                //商圈统一收款商户号
                var shopPaymentAccounts = await _shopApplyRecordRep.GetRecordByChannelAndType(ApplyChannelType.WxBusinessCirclePay, MerchantAccountType.Mall, request.MallId);

                string wxbCircleConfigId = $"{request.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                //获取商场支付渠道配置
                var mallWxbCircleConfig = await _shopMallPayChannelConfigRep.GetAsync(wxbCircleConfigId);

                if (mallWxbCircleConfig != null && mallWxbCircleConfig.Enabled)
                {
                    var wxCircleChannelConfig = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(mallWxbCircleConfig.Extend);
                    if (wxCircleChannelConfig.MchId <= 0)
                    {
                        result.Code = (int)ResponseCode.MallPayChannelConfigIsNotSet;
                        result.Message = ResponseCode.MallPayChannelConfigIsNotSet.Description();
                        return result;
                    }

                    List<long> mchIdList = shopPaymentAccounts.Select(p => p.ShopAccountId).ToList();
                    if (mchIdList == null || mchIdList.Count <= 0)
                    {
                        result.Code = (int)ResponseCode.PayAccountIsNotExist;
                        result.Message = ResponseCode.PayAccountIsNotExist.Description();
                        return result;
                    }
                    var shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIdList);

                    foreach (var itemAccount in shopPaymentAccounts)
                    {
                        //过滤商场收款账号
                        if (itemAccount.ShopAccountId <= 0 || string.IsNullOrEmpty(itemAccount.ChannelMchId) || itemAccount.ShopAccountId == wxCircleChannelConfig.MchId)
                        {
                            continue;
                        }

                        var shopAccount = shopAccountList.Where(x => x.ID == itemAccount.ShopAccountId).FirstOrDefault();
                        //过滤账号支付业务状态异常或者账号异常的
                        if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                        {
                            continue;
                        }
                        model.MallPayAccounts.Add(new PlatformMallPayAccountModel
                        {
                            MchId = itemAccount.ShopAccountId,
                            ChannelMchNo = itemAccount.ChannelMchId,
                            Channel = (int)PayChannel.WxBusinessCirclePay,
                            ApplyChannel = (int)ApplyChannelType.WxBusinessCirclePay
                        });
                    }
                }
                #endregion

                #region 通联统一收款商户号
                //通联统一收款商户号
                var allInShopPaymentAccounts = await _shopApplyRecordRep.GetRecordByChannelAndType(ApplyChannelType.AllInSharing, MerchantAccountType.Mall, request.MallId);

                string allInConfigId = $"{request.MallId}_{(int)ApplyCategories.AllInSharing}";
                //获取商场支付渠道配置
                var mallAllInConfig = await _shopMallPayChannelConfigRep.GetAsync(allInConfigId);
                if (mallAllInConfig != null && mallAllInConfig.Enabled)
                {
                    List<long> mchIdList = allInShopPaymentAccounts.Select(p => p.ShopAccountId).ToList();
                    if (mchIdList == null || mchIdList.Count <= 0)
                    {
                        result.Code = (int)ResponseCode.PayAccountIsNotExist;
                        result.Message = ResponseCode.PayAccountIsNotExist.Description();
                        return result;
                    }
                    var shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIdList);

                    foreach (var itemAccount in allInShopPaymentAccounts)
                    {
                        //过滤商场收款账号
                        if (itemAccount.ShopAccountId <= 0 || string.IsNullOrEmpty(itemAccount.ChannelMchId))
                        {
                            continue;
                        }

                        var shopAccount = shopAccountList.Where(x => x.ID == itemAccount.ShopAccountId).FirstOrDefault();
                        //过滤账号支付业务状态异常或者账号异常的
                        if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                        {
                            continue;
                        }
                        model.MallPayAccounts.Add(new PlatformMallPayAccountModel
                        {
                            MchId = itemAccount.ShopAccountId,
                            ChannelMchNo = itemAccount.ChannelMchId,
                            Channel = (int)PayChannel.AllInSharing,
                            ApplyChannel = (int)ApplyChannelType.AllInSharing
                        });
                    }
                }
                #endregion
            }

            //验证账号
            if (model.MallPayAccounts == null || model.MallPayAccounts.Count <= 0)
            {
                result.Code = (int)ResponseCode.PayAccountIsNotExist;
                result.Message = ResponseCode.PayAccountIsNotExist.Description();
                return result;
            }
            result.Data = model;
            return result;
        }



        /// <summary>
        /// 获取商场平台支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<MallPlatformPayChannelResult>> GetMallPlatformPayChannel(MallPlatformPayChannelRequest request)
        {
            PayResponse<MallPlatformPayChannelResult> result = new PayResponse<MallPlatformPayChannelResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new MallPlatformPayChannelResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }

            List<MallPlatformPayChannelModel> platformMallPayAccountModelList = new List<MallPlatformPayChannelModel>();
            MallPlatformPayChannelModel model = null;

            List<int> platFormPayChannelList = new List<int>();
            platFormPayChannelList.Add((int)PayChannel.WxBusinessCirclePay);
            platFormPayChannelList.Add((int)PayChannel.WxPayNew);
            platFormPayChannelList.Add((int)PayChannel.AllInSharing);

            if (platFormPayChannelList != null && platFormPayChannelList.Count > 0)
            {
                //获取本商场支付渠道基础
                var mallPayChannelConfigs = await _shopMallPayChannelConfigRep.GetEnabledConfigByMallId(request.MallId);
                //查询支持合单支付得订单
                var channels = await _channelRepository.GetListAsync(p => p.SupportCombine);

                foreach (var platFormPayChannel in platFormPayChannelList)
                {
                    //判断业务支付状态以及该商场的支付渠道基础配置
                    if (mallPayChannelConfigs != null && mallPayChannelConfigs.Count > 0)
                    {
                        //判断商场进件大类是否启用
                        var applyCategoriesEnabled = CheckPayChannelConfigEnabledByPayChannel(mallPayChannelConfigs, platFormPayChannel);
                        var channelInfo = channels.Where(p => p.EnumValue == platFormPayChannel).FirstOrDefault();
                        if (applyCategoriesEnabled && channelInfo != null)
                        {
                            model = new MallPlatformPayChannelModel()
                            {
                                DataSource = channelInfo.AllowPlatforms.ToList(),
                                PayPlatform = new List<int>(),
                                Channel = platFormPayChannel,
                                PayTargetList = GetAllowedPayTargetListByPayChannel(mallPayChannelConfigs, platFormPayChannel)
                            };

                            bool isSupport = false;
                            foreach (var itemDict in PayPlatformAbilityRelationConst.PlatformPayAbilityRelationDict)
                            {
                                //判断商场渠道是否启用
                                var channelEnabled = channelInfo.AllowPlatforms.Intersect(itemDict.Value.ToArray()).Any();
                                //判断是否支持
                                if (channelEnabled)
                                {
                                    isSupport = true;
                                    model.PayPlatform.Add(itemDict.Key);
                                }
                            }
                            if (isSupport)
                            {
                                platformMallPayAccountModelList.Add(model);
                            }
                        }
                    }
                }
            }
            //验证账号
            if (platformMallPayAccountModelList.Count <= 0)
            {
                result.Code = (int)ResponseCode.MallPayChannelConfigIsNotSet;
                result.Message = ResponseCode.MallPayChannelConfigIsNotSet.Description();
                return result;
            }
            result.Data.PlatformPayChannelList = platformMallPayAccountModelList;
            return result;
        }


        /// <summary>
        /// 获取分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetSharePayAccountResponse>> GetSharePayAccount(GetSharePayAccountRequest request)
        {
            PayResponse<GetSharePayAccountResponse> result = new PayResponse<GetSharePayAccountResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetSharePayAccountResponse()
                {
                    SharePayAccounts = new List<SharePayAccountModel>(),
                }
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }

            GetSharePayAccountResponse model = new GetSharePayAccountResponse()
            {
                SharePayAccounts = new List<SharePayAccountModel>()
            };

            List<ShopApplyRecord> shopPaymentAccounts = new List<ShopApplyRecord>();
            ApplyChannelType applyChannel = ApplyChannelType.None;
            ApplyCategories applyCategories = ApplyCategories.None;
            if (request.Channel == (int)PayChannel.WxPayNew)
            {
                applyChannel = ApplyChannelType.WxPayNew;
                applyCategories = ApplyCategories.WxBusiness;
            }
            else if (request.Channel == (int)PayChannel.WxBusinessCirclePay)
            {
                applyChannel = ApplyChannelType.WxBusinessCirclePay;
                applyCategories = ApplyCategories.WxBusinessCircle;
            }
            else
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }


            string configId = $"{request.MallId}_{(int)applyCategories}";
            //获取商场支付渠道配置
            var mallPayConfig = await _shopMallPayChannelConfigRep.GetAsync(configId);
            if (mallPayConfig == null || !mallPayConfig.Enabled)
            {
                result.Code = (int)ResponseCode.MallPayChannelConfigIsNotSet;
                result.Message = ResponseCode.MallPayChannelConfigIsNotSet.Description();
                return result;
            }

            if (request.AccountType == (int)MerchantAccountType.None)
            {
                shopPaymentAccounts = await _shopApplyRecordRep.GetApplyRecordList(applyChannel, request.MallId,request.Name);
                var platformAccounts = await _shopApplyRecordRep.GetApplyRecordList(applyChannel, 0,request.Name, (MerchantAccountType)request.AccountType);
                if (platformAccounts != null && platformAccounts.Count > 0)
                {
                    shopPaymentAccounts.AddRange(platformAccounts);
                }
            }
            else
            {
                long mallId = request.MallId;
                if (request.AccountType == (int)MerchantAccountType.MallcooPlatform)
                {
                    mallId = 0;
                }
                shopPaymentAccounts = await _shopApplyRecordRep.GetApplyRecordList(applyChannel, mallId,request.Name,(MerchantAccountType)request.AccountType);
            }
            List<long> mchIdList = shopPaymentAccounts.Select(p => p.ShopAccountId).ToList();
            if (mchIdList == null || mchIdList.Count <= 0)
            {
                result.Code = (int)ResponseCode.PayAccountIsNotExist;
                result.Message = ResponseCode.PayAccountIsNotExist.Description();
                return result;
            }

            var shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIdList);


            foreach (var itemAccount in shopPaymentAccounts)
            {
                //过滤商场收款账号
                if (itemAccount.ShopAccountId <= 0 || string.IsNullOrEmpty(itemAccount.ChannelMchId))
                {
                    continue;
                }
                var shopAccount = shopAccountList.Where(x => x.ID == itemAccount.ShopAccountId).FirstOrDefault();
                //过滤账号支付业务状态异常或者账号异常的
                if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal || shopAccount.ShopStatus != Enum.ShopPayAccount.ShopState.Normal)
                {
                    continue;
                }
                model.SharePayAccounts.Add(new SharePayAccountModel
                {
                    MchId = itemAccount.ShopAccountId,
                    ChannelMchNo = itemAccount.ChannelMchId,
                    ShopId=shopAccount.ShopID,
                    Name=itemAccount.Name,
                    AccountType=(int)itemAccount.AccountType,
                    MallId = shopAccount.MallId,
                    Channel = request.Channel
                });
            }
            //验证账号
            if (model.SharePayAccounts == null || model.SharePayAccounts.Count <= 0)
            {
                result.Code = (int)ResponseCode.PayAccountIsNotExist;
                result.Message = ResponseCode.PayAccountIsNotExist.Description();
                return result;
            }
            result.Data = model;
            return result;
        }
    }
}
