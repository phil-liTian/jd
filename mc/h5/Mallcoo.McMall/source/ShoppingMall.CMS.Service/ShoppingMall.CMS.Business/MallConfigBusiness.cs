//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.Enum;
using NPOI.SS.Formula.Functions;
using ShoppingMall.General;
using ShoppingMall.CMS.BusinessModel.Request;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service;

namespace ShoppingMall.CMS.Business
{
    public class MallConfigBusiness
    {
        #region GetInstance

        private static Lazy<MallConfigBusiness> _instance = new Lazy<MallConfigBusiness>(() => new MallConfigBusiness());
        public static MallConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        MallConfigHistoryRepository MallConfigHistoryRepositoryRep
        {
            get { return RepositoryContainer.Resolve<MallConfigHistoryRepository>(); }
        }

        RebateConfigRepository RebateConfigRep
        {
            get { return RepositoryContainer.Resolve<RebateConfigRepository>(); }
        }

        AdjustBonusRateTaskRepository adjustBonusRateTaskRep => RepositoryContainer.Resolve<AdjustBonusRateTaskRepository>();


        MallHidePCLProductTaskRepository mallHidePCLProductTaskRep => RepositoryContainer.Resolve<MallHidePCLProductTaskRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 商品同步配置仓储
        /// </summary>
        private General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<General.GeneralRepository.ProductSyncConfigRepository>();

        #region 修改商户在首页展示的配置信息
        /// <summary>
        /// 修改商户在首页展示的配置信息
        /// </summary>
        ///<param name="request">接口入参</param>
        public Result UpdateShopShowSetting(UpdateShopShowSettingModel request)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            var mallconfig = MallConfigRep.GetByMallID(request.MallID);

            if (mallconfig == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请先前往基础配置页面配置商场基础信息";
                return result;
            }
            if (request.SupportMallBrokerage && request.MallBrokerageScale != mallconfig.MallBrokerageScale)
            {
                if (Convert.ToInt64(request.MallBrokerageScale * 100) != Convert.ToDecimal(request.MallBrokerageScale * 100))
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "商场统一抽佣比例必须是0到30的数,仅保留两位小数";
                    return result;
                }
            }
            #region 激活分账接收方
            bool activeResult = ActiveShareReceiver(request, mallconfig);
            if (!activeResult)
            {
                result.Code = CodeEnum.Error;
                result.Message = "激活分账收款账户异常，保存失败";
                return result;
            }
            #endregion

            if (request.CanConfigRebate && request.IsOpenRebate)
            {
                //注：有许多商场只打开开关，没有账号，经确认后将此两列设置为非必填
                //if (!request.JDSendPostFeeAccount.HasValue || !request.PlatformAccount.HasValue)
                //{
                //    result.Code = CodeEnum.ParamError;
                //    result.Message = "开启分账开关，需要先完成账号配置";
                //    return result;
                //}

                RebateConfig pclRebateConfigOnMall = RebateConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == BusinessConfig.VirtulShopID);
                if (pclRebateConfigOnMall == null)
                {
                    #region 新增一条RebateConfig数据

                    RebateConfig rebateConfig = new RebateConfig()
                    {
                        MallID = request.MallID,
                        ShopID = BusinessConfig.VirtulShopID,
                        RebateRateList = new List<RebateRate>()
                        {
                            new RebateRate(){
                                AccountID=request.PlatformAccount.Value,
                                AccountName="平台账号",
                                IsMainAccount=true,
                                Rate=100
                            }
                        }
                    };

                    RebateConfigRep.Insert(rebateConfig);

                    #endregion
                }
                else
                {
                    #region 同步平台账号

                    pclRebateConfigOnMall.RebateRateList.ForEach(x =>
                    {
                        if (x.IsMainAccount)
                        {
                            x.AccountID = request.PlatformAccount.HasValue ? request.PlatformAccount.Value : 0;
                        }
                    });

                    RebateConfigRep.UpdateOne(x => x.ID == pclRebateConfigOnMall.ID, u => u.Set(r => r.RebateRateList, pclRebateConfigOnMall.RebateRateList));

                    #endregion
                }

            }
            #endregion

            //若修改了商场统一抽佣比例，则更新商场下所有商户的抽佣比例
            if (request.SupportMallBrokerage && request.MallBrokerageScale != mallconfig.MallBrokerageScale)
            {
                ShopShowConfigRep.UpdateBrokerageScaleByMallID(request.MallID, request.MallBrokerageScale);
            }

            MallConfigRep.UpdateShopShowSetting(request.MallID, request.IsShowShopList, request.ShowShopTitle, request.CanConfigRebate, request.IsOpenRebate, request.JDSendPostFeeAccount, request.PlatformAccount,
                request.SupportMallBrokerage, request.MallBrokerageAccount, request.MallBrokerageScale);

            return result;
        }

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallConfig">商场配置</param>
        /// <returns></returns>
        private bool ActiveShareReceiver(UpdateShopShowSettingModel request, MallConfig mallConfig)
        {
            //未开启分账时，不用去激活
            if (!request.IsOpenRebate)
            {
                return true;
            }

            //配置时才需要激活（平台收款账号）
            if (mallConfig.IsUsePCL && (request.PlatformAccount.HasValue && request.PlatformAccount > 0))
            {
                //修改分账账号
                bool updateResult = CallAddSharePayAccount(request.MallID, request.PlatformAccount.Value, request.UpdaterID, request.Updater);
                if (!updateResult)
                {
                    return false;
                }
                //激活分账账号
                bool activityResult = CallActiveShareReceiver(request.MallID, request.PlatformAccount.Value);
                if (!activityResult)
                {
                    return false;
                }
            }

            //配置时才需要激活（商场收款账号）
            if (request.SupportMallBrokerage)
            {
                if (!string.IsNullOrWhiteSpace(request.MallBrokerageAccount))
                {
                    //修改分账账号
                    bool updateResult = CallAddSharePayAccount(request.MallID, long.Parse(request.MallBrokerageAccount), request.UpdaterID, request.Updater);
                    if (!updateResult)
                    {
                        return false;
                    }
                    //激活分账账号
                    bool activityResult = CallActiveShareReceiver(request.MallID, long.Parse(request.MallBrokerageAccount));
                    if (!activityResult)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 调用支付中心编辑分账账号接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="account"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        private bool CallAddSharePayAccount(long mallID, long account, long updateID, string updateName)
        {
            var updateRequest = new Mc.PayCenter.Protocol.AddShopPayAccountRequest()
            {
                MallId = mallID,
                MchId = account,
                Channel = 33, //电商收付通固定传33,
                PayTarget = 8, //积分商城默认填8
                AccountType = Mc.PayCenter.Enum.MerchantAccountType.Shop,
                Body = "{\"Type\":1,\"MchNo\":\"\",\"MchName\":\"\",\"RelationType\":\"2\"}",
                UpdatorId = updateID,
                Updator = updateName
            };

            var updateResponse = Mc.PayCenter.Client.PayService.Instance.AddSharePayAccount(updateRequest);
            if (updateResponse.Code != 1 || updateResponse.Data == null || updateResponse.Data.MchId <= 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 调用支付中心激活分账接收方接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        private bool CallActiveShareReceiver(long mallID, long account)
        {
            var activityRequest = new Mc.PayCenter.Protocol.ActiveShareReceiverRequest()
            {
                Channel = 33, //电商收付通固定传33
                MallId = mallID,
                MchId = account
            };

            var activityResponse = Mc.PayCenter.Client.PayService.Instance.ActiveShareReceiver(activityRequest);
            if (activityResponse.Code != 1 || activityResponse.Data == null || !activityResponse.Data.IsSuccess)
            {
                return false;
            }
            return true;
        }

        #endregion

        public Result<MallConfig> Get(long mallID)
        {
            var result = new Result<MallConfig>() { };
            var entity = this.MallConfigRep.Get(r => r.MallID == mallID);
            result.Data = entity;
            return result;
        }

        /// <summary>
        /// 获取商场基础配置 以及 积分金额换算比率调整记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Result<MallConfigVm>> GetMallConfig(long mallID)
        {
            var result = new Result<MallConfigVm>() { Data = new MallConfigVm() };
            var entity = this.MallConfigRep.Get(r => r.MallID == mallID);
            result.Data.mallConfig = entity;
            result.Data.adjustBonusRateRecord = adjustBonusRateTaskRep.Get(o => o.MallID == mallID && o.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: o => o.AdjustTime, sortType: MongoDB.Repository.SortType.Descending);
            var res = await GetMallAuthorizeService.GetInstance.Execute(new ThirdParty.Service.Impl.EnterpriseWX.Request.EnterpriceWXBaseRequest { MallID = mallID }, mallID, mallID.ToString());
            result.Data.OpenQyWx = res.BizCode == 1;
            return result;
        }

        public Result AddUpdate(MallConfig model, CMSUserSModel user)
        {
            var result = new Result();
            model.ReminderText = model.ReminderText?.Trim() ?? "";
            var entity = this.MallConfigRep.Get(r => r.MallID == model.MallID);
            if (!model.IsSupportInvoice) { model.IsSupportVAT = false; }
            if (!model.IsVipOnly.HasValue || !model.IsVipOnly.Value) { model.AllMemberLimit = false; }
            model.MallCardLevels = model.MallCardLevels ?? new List<long>();
            model.VIPCardLevels = model.VIPCardLevels ?? new List<long>();
            if (!model.AllMemberLimit)
            {
                model.MallCardLevels = new List<long>();
                model.VIPCardLevels = new List<long>();
            }
            if (model.AllMemberLimit && (model.MallCardLevels.Count == 0 && model.VIPCardLevels.Count == 0))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择会员等级";
                return result;
            }
            if (entity == null)
            {
                model.IsPointMall = true;
                model.Creator = user.Name;
                model.CreatorID = user.ID;
                this.MallConfigRep.Insert(model);

                //添加相关常规渠道
                SkuSyncBusiness.GetInstance.AddAppointSyncConifgByMall(model.MallID);

                //同步 公共库 相关信息
                string syncMessage = PCLSyncBusiness.GetInstance.ConductMall(model);

                var history = new MallConfigHistory()
                {
                    MallConfig = model,
                    Creator = user.Name,
                    CreatorID = user.ID,
                    SyncMessage = syncMessage
                };
                this.MallConfigHistoryRepositoryRep.Insert(history);

                SetPromotion(model.MallID, user, model);
            }
            else
            {
                var history = new MallConfigHistory()
                {
                    MallConfig = entity,
                    Creator = user.Name,
                    CreatorID = user.ID
                };
                this.MallConfigHistoryRepositoryRep.Insert(history);
                this.MallConfigRep.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.Updater, user.Name)
                .Set(t => t.UpdaterID, user.ID)
                .Set(t => t.IsAllowOfflineReturn, model.IsAllowOfflineReturn)
                .Set(t => t.IsNoticeCustomer, model.IsNoticeCustomer)
                .Set(t => t.IsVipOnly, model.IsVipOnly)
                .Set(t => t.IsProductChangeOnSale, model.IsProductChangeOnSale)
                .Set(t => t.NoticeCustomerSmsTemplate, model.NoticeCustomerSmsTemplate)
                .Set(t => t.OrderNoPrefix, model.OrderNoPrefix)
                .Set(t => t.OrderReturnPhone, model.OrderReturnPhone)
                .Set(t => t.OrderReturnSmsTemplate, model.OrderReturnSmsTemplate)
                .Set(t => t.Freight, model.Freight)
                .Set(t => t.Rate, model.Rate)
                .Set(t => t.RedeemCodeText, model.RedeemCodeText)
                .Set(t => t.BonusText, model.BonusText)
                .Set(t => t.MallCode, model.MallCode)
                .Set(t => t.RefundText, model.RefundText)
                .Set(t => t.IsStopService, model.IsStopService)
                .Set(t => t.QiyukfCode, model.QiyukfCode)
                .Set(t => t.QiyukfCode2, model.QiyukfCode2)
                //.Set(t => t.IsPointMall, model.IsPointMall)
                .Set(t => t.CustServiceStatus, model.CustServiceStatus)
                .Set(t => t.ProductMoney, model.ProductMoney)
                .Set(t => t.ProductBonus, model.ProductBonus)
                .Set(t => t.MallCustomName, model.MallCustomName)
                .Set(t => t.IsUsePCL, model.IsUsePCL)
                .Set(t => t.ReminderText, model.ReminderText)
                .Set(t => t.NoticeText, model.NoticeText)
                .Set(t => t.IsSupportPointDeduction, model.IsSupportPointDeduction)
                .Set(t => t.IsSupportInvoice, model.IsSupportInvoice)
                .Set(t => t.HidePCL, model.HidePCL)
                .Set(t => t.IsSupportVAT, model.IsSupportVAT)
                .Set(t => t.AllMemberLimit, model.AllMemberLimit)
                .Set(t => t.MallCardLevels, model.MallCardLevels)
                .Set(t => t.VIPCardLevels, model.VIPCardLevels)
                .Set(t => t.SearchDefault, model.SearchDefault)
                .Set(t => t.TakeOutProduct, model.TakeOutProduct)
                .Set(t => t.HideMarkPrice, model.HideMarkPrice)
                .Set(t => t.OpenWxMiniExpress, model.OpenWxMiniExpress)
                .Set(t => t.WxMiniAppID, model.WxMiniAppID)
                );
                if (!entity.IsOpenPointDeduction)
                {
                    model.ID = entity.ID;
                    model.IsOpenPointDeduction = entity.IsOpenPointDeduction;
                    model.IsOpenPromotion = entity.IsOpenPromotion;
                    model.IsOpenMoneyOff = entity.IsOpenMoneyOff;
                    SetPromotion(model.MallID, user, model);
                }
                //与旧值不相等时，需要任务刷数据
                if (model.HidePCL != entity.HidePCL && entity.IsUsePCL)
                {
                    entity.HidePCL = model.HidePCL;
                    SaveHidePCLTask(entity, user);
                }

                //如果原先是不使用公共库，现在改成了使用，则需要处理对应的第三方商品渠道同步配置
                if (!entity.IsUsePCL && model.IsUsePCL)
                {
                    SkuSyncBusiness.GetInstance.AddAppointSyncConifgByMall(model.MallID);
                }
            }

            bool isProductChangeOnSale = model.IsProductChangeOnSale ?? false;
            ShopShowConfigBusiness.GetInstance.UpdateConfigByMallID(model.MallID, isProductChangeOnSale, user);
            return result;
        }

        /// <summary>
        /// 添加隐藏公共商品库商品任务表
        /// </summary>
        /// <param name="config"></param>
        /// <param name="user"></param>
        private void SaveHidePCLTask(MallConfig config, CMSUserSModel user)
        {
            var entity = new MallHidePCLProductTask();
            entity.MallId = config.MallID;
            entity.HidePCL = config.HidePCL;
            entity.Creator = user.Name;
            entity.CreatorID = user.ID;

            mallHidePCLProductTaskRep.Insert(entity);
        }

        /// <summary>
        /// 添加是否开启优惠券配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <param name="IsOpenPromotion"></param>
        /// <returns></returns>
        public Result<bool> IsOpenPromotion(long mallID, CMSUserSModel user, MallConfig mallConfig = null)
        {
            MallConfig info = mallConfig;
            if (info == null)
            {
                info = this.MallConfigRep.Get(r => r.MallID == mallID);
            }
            var result = new Result<bool>();
            result.Data = false;

            if (info != null && (!info.IsOpenPromotion || !info.IsOpenMoneyOff || !info.IsOpenPointDeduction || !info.IsOpenMedal))
            {
                info.IsOpenMoneyOff = info.IsOpenPromotion = info.IsOpenMedal = true;
                var history = new MallConfigHistory()
                {
                    MallConfig = info,
                    Creator = user.Name,
                    CreatorID = user.ID
                };
                this.MallConfigHistoryRepositoryRep.Insert(history);
                this.MallConfigRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.IsOpenMoneyOff, true).Set(t => t.IsOpenPromotion, true).Set(t => t.IsOpenPointDeduction, true).Set(t => t.IsOpenMedal, true));
                result.Data = true;
            }
            return result;
        }

        /// <summary>
        /// 判断 优惠规则是否已经建立互斥关系
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<bool> IsSetPromotionRules(long mallID, CMSUserSModel user, MallConfig mallConfig = null)
        {
            var info = mallConfig;
            if (info == null) info = this.MallConfigRep.Get(r => r.MallID == mallID);
            var result = new Result<bool>();
            result.Data = false;
            //1000 表示积分抵扣
            bool isSetRules = info == null || info.Rules == null || !info.Rules.Contains((int)PromotionCatetory.Promotion) || !info.Rules.Contains((int)PromotionCatetory.MoneyOff) || !info.Rules.Contains(1000) || !info.Rules.Contains((int)PromotionCatetory.Medal);

            if (isSetRules && info != null)
            {
                info.Rules = info.Rules ?? new List<int>();
                info.Rules.Add((int)PromotionCatetory.MoneyOff);
                info.Rules.Add((int)PromotionCatetory.Promotion);
                info.Rules.Add((int)PromotionCatetory.Medal);
                info.Rules.Add(1000);//积分抵扣
                info.Rules = info.Rules.Distinct().ToList();

                var history = new MallConfigHistory()
                {
                    MallConfig = info,
                    Creator = user.Name,
                    CreatorID = user.ID
                };
                this.MallConfigHistoryRepositoryRep.Insert(history);
                this.MallConfigRep.UpdateOne(o => o.ID == info.ID, o => o.Set(t => t.Rules, info.Rules));
            }
            result.Data = isSetRules;
            return result;
        }

        /// <summary>
        /// 添加积分金额调整记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result AdjustBonusRate(AdjustBonusRateRequest request, CMSUserSModel user)
        {

            var result = new Result();
            try
            {
                if (request.MallID == 0 || request.ProductBonus == 0)
                {
                    throw new Exception("参数不正确");
                }

                var mallConfig = this.MallConfigRep.Get(r => r.MallID == request.MallID);
                var entity = adjustBonusRateTaskRep.Get(o => o.MallID == request.MallID && o.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: o => o.AdjustTime, sortType: MongoDB.Repository.SortType.Descending);
                if (mallConfig == null)
                {
                    throw new Exception("请先保持配置再操作");
                }
                if (mallConfig != null)
                {
                    if (entity != null && entity.ProductBonus == request.ProductBonus)
                    {
                        throw new Exception("请勿重复调整");
                    }
                    else if (mallConfig.ProductBonus == request.ProductBonus)
                    {
                        throw new Exception("当前调整值与原值一致");
                    }

                }
                else if (mallConfig == null && request.ProductBonus == 100.00M)
                {
                    throw new Exception("当前调整值与原值一致");
                }

                if (entity != null)
                {
                    adjustBonusRateTaskRep.UpdateOne(o => o.ID == entity.ID, x => x.Set(t => t.ProductBonus, request.ProductBonus)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, user.Name)
                    .Set(t => t.UpdatorID, user.ID)
                    .Set(t => t.AdjustTime, GetAdjustTime()));
                }
                else
                {
                    entity = new AdjustBonusRateTask();
                    entity.ProductBonus = request.ProductBonus;
                    entity.MallID = request.MallID;
                    entity.UpdatorID = user.ID;
                    entity.Updator = user.Name;
                    entity.CreatorID = user.ID;
                    entity.Creator = user.Name;
                    entity.AdjustTime = GetAdjustTime();
                    adjustBonusRateTaskRep.Insert(entity);
                }


            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }
        /// <summary>
        /// 获取积分金额换算比率调整任务执行时间
        /// </summary>
        /// <returns></returns>
        private DateTime GetAdjustTime()
        {
            var now = DateTime.Now;
            return Convert.ToDateTime(now.AddDays(1).ToString("yyyy-MM-dd 04:00:00"));
        }

        /// <summary>
        /// 开启优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <param name="mallConfig"></param>
        public void SetPromotion(long mallID, CMSUserSModel user, MallConfig mallConfig = null)
        {
            try
            {
                var result = MallConfigBusiness.GetInstance.IsOpenPromotion(mallID, user, mallConfig);
                if (result.Code == CodeEnum.Success && result.Data)
                {
                    PromotionCouponBusiness.GetInstance.UpdatePromotionSetting(mallID);
                }

                var res = MallConfigBusiness.GetInstance.IsSetPromotionRules(mallID, user, mallConfig);
                if (res.Code == CodeEnum.Success && res.Data)
                {
                    PromotionCouponBusiness.GetInstance.SetPromotionmulti(mallID);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// 根据商场id集合获取商场配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public Result<List<MallConfig>> GetList(List<long> mallIds)
        {
            var result = new Result<List<MallConfig>>();
            var entity = this.MallConfigRep.GetList(r => mallIds.Contains(r.MallID));
            result.Data = entity;
            return result;
        }

        /// <summary>
        /// 设置评论是否隐藏
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="isHideCommont"></param>
        /// <returns></returns>
        public Result SetCommontConfig(long mallId, bool isHideCommont, CMSUserSModel user)
        {
            var result = new Result();
            this.MallConfigRep.UpdateOne(x => x.MallID == mallId, x => x.Set(t => t.IsHideCommont, isHideCommont).Set(t => t.Updater, user.Name).Set(t => t.UpdaterID, user.ID));
            return result;
        }

        /// <summary>
        /// 重置积分金额调整记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result ResetBonusRate(AdjustBonusRateRequest request, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                if (request.MallID == 0)
                {
                    throw new Exception("参数不正确");
                }

                var mallConfig = this.MallConfigRep.Get(r => r.MallID == request.MallID);
                var entity = adjustBonusRateTaskRep.Get(o => o.MallID == request.MallID && o.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: o => o.AdjustTime, sortType: MongoDB.Repository.SortType.Descending);
                if (mallConfig == null)
                {
                    throw new Exception("请先保持配置再操作");
                }
                adjustBonusRateTaskRep.UpdateOne(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal,
                    x => x.Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name)
                        .Set(t => t.UpdatorID, user.ID).Set(t => t.Message, "调整重置"));
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }

        /// <summary>
        /// 保存专属客服 企业微信配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveQyWxConfig(SaveQyWxConfigRequest request, CMSUserSModel user)
        {
            var model = MallConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID, x => x.Set(t => t.QyWxConfigID, request.QyWxConfigID)
            );
            if (model == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到指定配置");
            }

            var history = new MallConfigHistory()
            {
                MallConfig = model,
                Creator = user.Name,
                CreatorID = user.ID,
                SyncMessage = ""
            };
            this.MallConfigHistoryRepositoryRep.Insert(history);

            return Result.Success();
        }

        #region 刷数据

        private List<long> _mallIds = new List<long>() {
        10024,
10008,
10060,
10439,
10540,
10658,
10708,
10685,
10754,
10673,
10752,
10653,
10679,
10681,
10692,
10696,
10803,
10813,
10809,
10815,
10817,
10866,
10663,
10011,
10218,
10633,
11211,
11115,
11278,
10017,
10018,
11266,
10863,
11117,
11196,
11209,
11204,
11263,
11198,
10015,
10286,
11421,
10915,
10064,
10923,
11168,
11424,
11427,
10535,
11392,
10879,
10592,
10590,
11257,
10780,
11419,
10886,
11258,
11255,
11230,
10911,
11393,
11414,
11433,
11431,
11436,
10764,
10833,
11429,
10469,
10778,
10743,
10724,
11289,
11137,
11226,
11240,
11200,
11441,
11105,
10745,
11027,
11131,
10014,
10985,
10016,
11452,
10965,
10969,
10971,
11248,
10819,
11247,
10720,
11526,
10645,
11219,
11155,
11509,
11530,
10054,
11221,
11646,
11856,
10248,
11529,
11924,
11617,
11921,
11537,
11657,
11944,
10950,
12009,
11619,
11566,
12000,
11345,
12001,
11999,
11896,
11577,
10345,
11850,
10979,
12064,
10895,
12181,
12179,
11731,
11315,
10862,
11355,
11330,
11000,
10987,
12182,
12183,
12177,
12245,
12240,
11742,
11187,
12022,
12206,
12309,
12065,
11351,
12453,
11362,
11375,
12322,
11339,
12297,
12079,
11337,
12075,
11359,
11869,
12112,
11341,
11353,
11369,
11319,
11732,
11325,
11741,
12325,
12375,
11311,
12323,
11738,
11740,
11377,
12493,
12291,
12335
        };
        /// <summary>
        /// 更新商户是否商品上架审核字段
        /// </summary>
        public void FlushProductChangeOnSale()
        {
            ShopShowConfigRep.UpdateMany(x => x.MallID > 1000, x => x.Set(t => t.IsProductChangeOnSale, false));
            var filter = MallConfigRepository.Filter.Where(x => _mallIds.Contains(x.MallID));
            var mallIds = MallConfigRep.GetList(filter: filter).Select(x => x.MallID).ToList();
            ShopShowConfigRep.UpdateMany(x => mallIds.Contains(x.MallID), x => x.Set(t => t.IsProductChangeOnSale, true));
        }
        #endregion

        /// <summary>
        /// 获取商场楼层信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<List<string>> GetMallFloors(long mallID)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = mallID
            });
            var floors = res.Data?.FloorList ?? new List<Mc.Mall.Service.ContractModel.Floor>();
            var result = new Result<List<string>>();
            result.Data = floors.Select(x => x.Name).ToList();
            return result;
        }


        /// <summary>
        /// 设置营销活动是否叠加
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result SavePromotionFold(SavePromotionFoldRequest request, CMSUserSModel user)
        {
            var config = MallConfigRep.FindOneAndUpdate(x => x.MallID == request.MallID, x => x
            .Set(t => t.CouponAndMoneyOff, request.CouponAndMoneyOff)
            .Set(t => t.Updater, user.NickName)
            .Set(t => t.UpdaterID, user.ID));
            if (config == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return Result.Success("保存成功");
        }
    }
}
