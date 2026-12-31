
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Entity;
using Mc.ClientUser.Entity.Consumes;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using Raven.Message.RabbitMQ;
using Mc.ClientUser.Util;
using Mc.ClientUser.Business.MQPublish;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 会员积分服务
    /// </summary>
    public static class BonusService
    {
        #region 仓储
        //MallRepo mallrepo = UnitOfWork.Resolve<MallRepo>();
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();

            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static ActiveBonusRuleRepo activeBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ActiveBonusRuleRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        private static PreUserBonusRepo preUserBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PreUserBonusRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static ConsBonusHistoryReturnRepo consBonusHistoryReturnRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryReturnRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static UserBonusClearHistoryRepo userBonusClearHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusClearHistoryRepo>();
            }
        }
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }

        private static ConsumeSkuRepo consumeSkuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeSkuRepo>();
            }
        }
        private static BonusClearConfigRepo bonusClearConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearConfigRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }

        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        #endregion

        #region 队列

        private static IRabbitClient _mqclient;
        public static IRabbitClient mqclient
        {
            get
            {
                if (_mqclient == null)
                {
                    var config = new ClientConfiguration
                    {
                        Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                        Name = "rabbit",
                        SerializerType = SerializerType.NewtonsoftJson
                    };
                    _mqclient = ClientFactory.Create(config);
                }
                return _mqclient;
            }
        }



        #endregion

        /// <summary>
        /// 会员增减积分
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="sid">商户ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="p">积分(积分变化值)</param>
        /// <param name="co">金额（需要根据金额计算积分）</param>
        /// <param name="refid">关联业务唯一ID</param>
        /// <param name="r">原因理由</param>    
        /// <param name="bac">用户积分操作行为</param>
        /// <param name="pwd">会员卡密码</param>
        /// <returns>m|访问结果，_e|错误</returns>
        public static async Task<BonusPostResponse> ModifyVipBonus(BonusPostRequest request, bool isbatch = false)
        {
            BonusPostResponse result = new BonusPostResponse();
            //var mall = await mallrepo.GetAsync(t => t.ID == request.MallID);
            //if (mall == null)
            //{
            //    result.Code = CodeEnum.Fail.GetValue();
            //    result.Message = CodeEnum.Fail.GetDesc();
            //    return result;
            //}
            //if (mall.Status != Status.Normal)
            //{
            //    result.Code = CodeEnum.MallNotNormal.GetValue();
            //    result.Message = CodeEnum.MallNotNormal.GetDesc();
            //    return result;
            //}
            #region 参数验证

            if (request == null || string.IsNullOrEmpty(request.RefID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            if (request.BonusAction == BonusAction.Cost || request.BonusAction == BonusAction.Cost_Return)
            {
                result.Code = -1;
                result.Message = "不支持操作消费积分类型";
                return result;
            }

            //防重复提交
            bool isexist = await ClientUser.Business.UniqueIndexCache.Instance.Exist(3, string.Format("{0}{1}{2}", request.MallID, request.BonusAction.GetValue(), request.RefID));
            if (isexist)
            {
                result.Code = CodeEnum.TooFrequentSubmit.GetValue();
                result.Message = CodeEnum.TooFrequentSubmit.GetDesc();
                return result;
            }

            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(request.MallID, (BonusAction)request.BonusAction, request.isOnlyCheck);
            BonusTacticContext context = new BonusTacticContext(super);
            var res = await context.BonusTactic(request.MallID, request.ShopID, request.UserID, (BonusAction)request.BonusAction, request.RefID, request.Bonus, request.Cost, request.TradeSerialNo, request.BonusTime, request.Reason, request.CreatorID, request.Creator, request.isOnlyCheck, request.ShopCode, request.DeviceID, request.BonusChannel, request.BonusChannelName
                , request.Remark1
                , request.Remark2
                , request.Remark3
                , request.Remark4
                , request.Other
                , request.AppChannelID,
                request.AppChannelName,
                request.PayType,
                request.BusinessSourceID,
                request.BusinessSourceData,
                isBatch: isbatch,
                isAsynchronous: request.IsAsynchronous,
                bonusClearTime: request.BonusClearTime,
                kfDesc: request.KfDesc);

            return res;
        }
        /// <summary>
        /// 批量增减积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ModifyVipBonusBatchResponse> ModifyVipBonusBatch(ModifyVipBonusBatchRequest request)
        {
            ModifyVipBonusBatchResponse res = new ModifyVipBonusBatchResponse();
            res.Data = new ModifyVipBonusRCModel();
            res.Data.ReturnList = new List<ModifyVipBonusR>();
            if (request.ModifyVipBonusList != null && request.ModifyVipBonusList.Count > 0)
            {
                foreach (var mvb in request.ModifyVipBonusList)
                {
                    BonusPostRequest bpr = new BonusPostRequest()
                    {
                        AppChannelID = request.AppChannelID,
                        AppChannelName = request.AppChannelName,
                        BonusAction = mvb.BonusAction,
                        Bonus = mvb.Bonus,
                        BonusTime = mvb.BonusTime,
                        RefID = mvb.RefID,
                        UserID = mvb.UserID,
                        Reason = mvb.Reason,
                        MallID = mvb.MallID,
                        BonusClearTime = mvb.BonusClearTime
                    };
                    var remvp = await ModifyVipBonus(bpr, true);
                    if (remvp.Code == 1)
                    {
                        res.Data.ReturnList.Add(new ModifyVipBonusR()
                        {
                            MallID = mvb.MallID,
                            //Bonus = remvp.Data.Bonus,
                            //GetBonus = remvp.Data.GetBonus,
                            //TotalBonus = remvp.Data.TotalBonus,
                            RefID = bpr.RefID,
                            Code = remvp.Code,
                            Msg = remvp.Message
                        });
                    }
                    else
                    {
                        res.Data.ReturnList.Add(new ModifyVipBonusR()
                        {
                            MallID = mvb.MallID,
                            RefID = bpr.RefID,
                            Code = remvp.Code,
                            Msg = remvp.Message
                        });
                    }
                }
            }
            return res;
        }
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusGetResponse> GetBonus(BonusGetRequest request)
        {
            BonusGetResponse res = new BonusGetResponse();
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var ures = await userContext.GetMallCard(request.MallID, request.UserID);
            if (ures != null)
            {
                res.Data = new BonusCModel();
                res.Data.TotleBonus = ures.Bonus;
            }
            else
            {
                res.Data = new BonusCModel();
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
            }
            return res;
        }
        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值(目前只支持活跃积分)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetGainByBonusActionResponse> GetGainByBonusAction(GetGainByBonusActionRquest request)
        {
            GetGainByBonusActionResponse res = new GetGainByBonusActionResponse();
            DateTime now = DateTime.Now;

            var mallCard = await mallCardRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UserID && x.Status == Status.Normal && x.IsBindUser == true);

            ActiveBonusRule activebonusrule = null;
            var activebonusruleList = await activeBonusRuleRepo.GetListAsync(t => t.MallID == request.MallID && t.BonusAction == request.BonusAction && t.ExpTimeStart < now && t.ExpTimeEnd > now && t.Status == Status.Normal, sortExp: t => t.Weight, sortType: SortType.Descending);
            if (activebonusruleList != null && activebonusruleList.Count > 0)
            {
                activebonusrule = activebonusruleList.OrderByDescending(t => t.Weight).ThenByDescending(t => t.CreateTime).FirstOrDefault();
            }
            if (activebonusrule != null)
            {
                var getbonus = activebonusrule.Bonus;
                if (request.BonusAction == BonusAction.NewUser)
                {
                    getbonus = activebonusrule.Bonus;
                }
                else if (mallCard != null)
                {
                    var memberCardMBonusRule = activebonusrule.MemberCardMBonusRuleList != null ? activebonusrule.MemberCardMBonusRuleList.Where(t => t.MemberCardConfigID == mallCard.CardTypeID.Value).FirstOrDefault() : null;
                    if (memberCardMBonusRule != null)
                    {
                        getbonus = activebonusrule.Bonus * memberCardMBonusRule.Multiple;
                    }
                }
                res.Data = getbonus;
            }
            else
            {
                res.Data = 0;
                //res.Code = BonusCodeEnum.NoBobusTactic.GetValue();
                //res.Message = BonusCodeEnum.NoBobusTactic.GetDesc();
            }
            return res;
        }

        /// <summary>
        /// 获取拍照申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PosTicketBonusResponse> GetPosTicketBonus(PosTicketBonusRequest request)
        {
            PosTicketBonusResponse res = new PosTicketBonusResponse();
            res.Data = new List<PosTicketBonusCModel>();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var bonusList = await posTicketBonusRepo.GetList(request.MallID, request.UserID,pageIndex: request.PageIndex, pageSize: request.PageSize);
            if (bonusList != null && bonusList.Count > 0)
            {
                bonusList.ForEach(x =>
                {
                    res.Data.Add(new PosTicketBonusCModel()
                    {
                        PosTicketPhoto = x.PosTicketPhoto,
                        Amount = x.Amount,
                        Bonus = x.Bonus,
                        Reason = x.Reason,
                        CreateTime = x.CreateTime,
                        ApprovedTime = x.ApprovedTime,
                        Status = x.Status,
                        IsOnlyMark = x.IsOnlyMark
                    });
                });
            }
            return res;
        }

        /// <summary>
        /// 获取积分引导数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PreUserBonusResponse> GetPreUserBonus(PreUserBonusRequest request)
        {
            PreUserBonusResponse res = new PreUserBonusResponse();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //判断是否过期
            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == request.MallID, t => new { t.IsBonusGuideOpencard, t.BonusGuideOpencardDay, t.ConsumeDay });

            var entity = await preUserBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID && x.UID == request.UserID && x.Status == Status.Normal);
            if (entity != null)
            {
                int day = 0;
                if (mallconfig != null && mallconfig.IsBonusGuideOpencard)
                {
                    day = entity.BonusAction == BonusAction.Cost ? Math.Min(mallconfig.ConsumeDay, mallconfig.BonusGuideOpencardDay) : mallconfig.BonusGuideOpencardDay;
                    if (entity.BonusTime.HasValue && entity.BonusTime.Value.AddDays(day) < DateTime.Now)//过期
                    {
                        entity.ProcessStatus = ProcessStatus.Fail;
                        entity.Remark = PreUserBonusCodeEnum.OverTime.GetDesc();
                    }
                }
                else
                {
                    entity.ProcessStatus = ProcessStatus.Fail;
                    entity.Remark = PreUserBonusCodeEnum.UnSupported.GetDesc();
                }

                res.Data = new PreUserBonusCModel();
                res.Data.Amount = entity.Amount.HasValue ? entity.Amount.Value : 0;
                res.Data.ShopName = entity.ShopName;
                if (entity.BonusTime.HasValue)
                {
                    res.Data.ConsumeTime = entity.BonusTime.Value;
                }
                res.Data.BonusAction = entity.BonusAction;
                res.Data.ActionName = entity.ActionName;
                if (entity.BonusTime.HasValue)
                {
                    res.Data.BonusTime = entity.BonusTime.Value;
                }
                res.Data.Bonus = entity.Bonus.HasValue ? entity.Bonus.Value : 0;
                res.Data.ProcessStatus = entity.ProcessStatus;
                res.Data.Remark = entity.Remark;
                res.Data.LimitDays = day;

                //判断是否会员
                var mallCard = await mallCardRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UserID && x.Status == Status.Normal && x.IsBindUser == true);
                res.Data.IsOpenMallCard = mallCard != null ? true : false;

                return res;
            }
            else
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }
        }
        /// <summary>
        /// 线下消费积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateCRMConsumeBonus(UpdateCRMConsumeBonusResquest request, List<ContractModel.ConsumePromotion> consumeprolist = null, List<ContractModel.ConsumePay> consumepaylist = null, List<ContractModel.ConsumeSku> consumeSkuList = null)
        {
            ResponseModel res = new ResponseModel();

            if (request == null || request.MallID == 0 || (request.BonusAction != BonusAction.Cost && request.BonusAction != BonusAction.Cost_Return) || (request.BonusAction == BonusAction.Cost_Return && string.IsNullOrWhiteSpace(request.TradeNo)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallcard = await userContext.GetMallCard(request.MallID, mobile: request.Mobile, refID: request.CardID);

            //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.CardID && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            
            #region 商户判断
            Shop shop = null;
            //判重需要
            if (request.ShopID != 0)
            {
                shop = await shopRepo.GetAsync(t => t.ID == request.ShopID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                if (shop == null)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    return res;
                }
                request.ShopCode = shop.ShopCode;
            }
            else if (!string.IsNullOrEmpty(request.ShopCode))
            {
                shop = await shopRepo.GetAsync(t => t.ShopCode == request.ShopCode && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                if (shop != null)
                {
                    request.ShopID = shop.ID;
                }
            }
            #endregion

            //消费数据
            if (request.BonusAction == BonusAction.Cost)
            {
                //防重复提交
                bool isexist = await ClientUser.Business.UniqueIndexCache.Instance.Exist(4, request.MallID.ToString() + request.ShopID + request.Amount + request.TradeTime + request.DeviceNO + request.ConsumeTradeNo);
                if (isexist)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                //标准版商场配置
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                //判断商户是否开启强单号模式
                if (mallConfig != null
                    && request.ShopID > 0
                    && mallConfig.StrongSerialNumberShopList?.Count > 0
                    && mallConfig.StrongSerialNumberShopList.Contains(request.ShopID))
                {
                    //交易单号为空&&交易流水号有值
                    if (string.IsNullOrEmpty(request.TradeNo) && !string.IsNullOrEmpty(request.ConsumeTradeNo))
                    {
                        //交易流水号赋值到交易单号
                        request.TradeNo = request.ConsumeTradeNo;
                    }
                }

                #region 消费判断
                SerialNumberStrong serialNumberStrong = null;
                SerialNumberWeak serialNumberWeak = null;

                if (!string.IsNullOrEmpty(request.TradeNo))
                {
                    serialNumberStrong = new SerialNumberStrong()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        ShopCode = request.ShopCode,
                        TradeNo = request.TradeNo
                    };
                }
                else
                {
                    serialNumberWeak = new SerialNumberWeak()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        ShopCode = request.ShopCode,
                        Amount = request.Amount,
                        TradeTime = request.TradeTime,
                        DeviceID = request.DeviceNO,
                        TradeSerialNo = request.ConsumeTradeNo
                    };
                }

                //消费查询
                var consume = await ConsumeBonusBusiness.GetConsumeHistory(serialNumberStrong, serialNumberWeak);
                if (consume != null)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }
                #endregion

                #region 消费积分判断
                var serialNumberWeakByConsBonus = new SerialNumberWeak()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ShopCode = request.ShopCode,
                    Amount = request.Amount,
                    TradeTime = request.TradeTime,
                    DeviceID = request.DeviceNO,
                    TradeSerialNo = request.ConsumeTradeNo
                };

                var consBonushistory = await ConsumeBonusBusiness.GetConsBonusHistory(null, serialNumberWeakByConsBonus);

                if (consBonushistory != null)
                {
                    res.Code = ConsumeCodeEnum.ConsumeHasBonus.GetValue();
                    res.Message = ConsumeCodeEnum.ConsumeHasBonus.GetDesc();
                    return res;
                }
                #endregion

                //将支付方式Paytype冗余到consumepay表中
                if (request.PayType > 0)
                {
                    if (consumepaylist == null)
                    {
                        consumepaylist = new List<ContractModel.ConsumePay>();
                        var consumepay = new ContractModel.ConsumePay()
                        {
                            Amount = request.Amount,
                            PayNo = "",
                            PayType = request.PayType,
                        };
                        consumepaylist.Add(consumepay);
                    }
                    else if (consumepaylist.Any(x => x.PayType.Equals(request.PayType)) == false)
                    {
                        var consumepay = new ContractModel.ConsumePay()
                        {
                            Amount = request.Amount,
                            PayNo = "",
                            PayType = request.PayType,
                        };
                        consumepaylist.Add(consumepay);
                    }
                }

                string tradeid = "comsume_";
                tradeid += (await autoIncrementedRepo.GetIncValue(request.MallID, "Consume", "TradeID", 1, 1)).ToString();

                //2021-10-26 积分来源根据渠道转换
                ConsBonusOrigin consBonusOriginlocal = ConsumeBonusBusiness.GetConsBonusOriginByChannel(6, request.BonusChannel);

                consume = new Entity.Consumes.Consume()
                {
                    TradeID = tradeid,
                    Channel = 6,
                    Amount = request.Amount,
                    DeviceID = request.DeviceNO,
                    MallID = request.MallID,
                    UserID = mallcard.UID,
                    TradeNO = request.TradeNo,
                    TradeSerialNo = request.ConsumeTradeNo,
                    ShopID = request.ShopID,
                    ShopCode = request.ShopCode,
                    TradeTime = request.TradeTime,
                    AppChannelID = request.AppChannelID,
                    AppChannelName = request.AppChannelName,
                    PayType = request.PayType,
                    ConsBonusOrigin = consBonusOriginlocal,//ConsBonusOrigin.CRM,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                    TotalAmount = request.TotalAmount,
                    PromotionAmount = request.PromotionAmount,
                    CardTypeID = mallcard.CardTypeID ?? 0,
                    IsComplate = true,
                    Desc=request.Remark
                };

                ConsBonusHistory cbh = new ConsBonusHistory()
                {
                    Amount = request.Amount,
                    RealAmount = request.Amount,
                    Bonus = request.Bonus,
                    RealBonus = request.Bonus,
                    BonusAction = request.BonusAction,
                    ConsBonusOrigin = consBonusOriginlocal,// ConsBonusOrigin.CRM,
                    CreateTime = DateTime.Now,
                    DeviceID = request.DeviceNO,
                    MallID = request.MallID,
                    UserID = mallcard.UID,
                    CardNo = mallcard.CardNo,
                    Mobile = mallcard.Mobile,
                    TradeNo = request.TradeNo,
                    TradeSerialNo = request.ConsumeTradeNo,
                    ShopID = request.ShopID,
                    ShopCode = request.ShopCode,
                    TradeTime = request.TradeTime,
                    AppChannelID = request.AppChannelID,
                    AppChannelName = request.AppChannelName,
                    PayType = request.PayType,
                    CardTypeID = mallcard.CardTypeID ?? 0,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                    Desc = request.Remark,
                };
                if (shop != null)
                {
                    cbh.ShopName = shop.Name;
                    cbh.CommercialTypeID = shop.CommercialTypeID;
                    cbh.CommercialTypeName = shop.CommercialTypeName;
                }

                //交易编号
                cbh.TradeID = tradeid;
                await consBonusHistoryRepo.InsertAsync(cbh);

                #region 创建积分变更记录
                //会员积分历史
                var bhuModel = new BonusHistoryUser();
                bhuModel.MallID = cbh.MallID;

                bhuModel.UserID = cbh.UserID;
                bhuModel.RefID = cbh.TradeID;
                bhuModel.BonusAction = Enum.BonusAction.Cost;
                bhuModel.ActionName = Enum.BonusAction.Cost.GetDesc();
                bhuModel.Bonus = cbh.Bonus;
                bhuModel.UsableBonus = mallcard.Bonus;
                bhuModel.RealBonus = cbh.Bonus;
                bhuModel.DesiredBonus = cbh.Bonus;
                bhuModel.MallCardID = mallcard.ID;
                bhuModel.CardNo = mallcard.CardNo;
                bhuModel.OpenCardNo = mallcard.RefID;
                bhuModel.Mobile = mallcard.Mobile;
                bhuModel.BonusTime = request.TradeTime;
                bhuModel.UpdateTime = DateTime.Now;
                bhuModel.BonusChannel = cbh.ConsBonusOrigin.GetValue();
                bhuModel.BonusChannelName = cbh.ConsBonusOrigin.GetDesc();
                bhuModel.CalculateTime = request.TradeTime;
                bhuModel.AppchannelID = cbh.AppChannelID;
                bhuModel.AppchannelName = cbh.AppChannelName;

                bhuModel.BusinessSourceID = cbh.BusinessSourceID;
                bhuModel.BusinessSourceData = cbh.BusinessSourceData;
                bhuModel.Remark1 = cbh.TradeSerialNo;
                bhuModel.Remark2 = cbh.ShopName;
                bhuModel.Remark3 = cbh.Amount.ToString();
                bhuModel.Remark4 = request.TradeTime.ToString();
                bhuModel.CardTypeID = mallcard.CardTypeID ?? 0;

                bhuModel.Desc = request.Remark;

                await bonushistoryuserrep.InsertAsync(bhuModel);
                #endregion
                //数据写入消费队列
                if (!consume.IsMQ)
                {
                    ClientUser.MQ.Model.MQConsume mqconsume = new ClientUser.MQ.Model.MQConsume()
                    {
                        MallID = consume.MallID,
                        Amount = consume.Amount,
                        AppChannelID = consume.AppChannelID,
                        AppChannelName = consume.AppChannelName,
                        Channel = consume.Channel,
                        ConsBonusOrigin = consume.ConsBonusOrigin,
                        PayType = consume.PayType,
                        Desc = consume.Desc,
                        DeviceID = consume.DeviceID,
                        IsComplate = consume.IsComplate,
                        Other = consume.Other,
                        RefID = consume.RefID,
                        ShopCode = consume.ShopCode,
                        ShopID = consume.ShopID,
                        TradeID = consume.TradeID,
                        TradeNO = consume.TradeNO,
                        TradeSerialNo = consume.TradeSerialNo,
                        TradeTime = consume.TradeTime,
                        UserID = consume.UserID,
                        BusinessSourceID = consume.BusinessSourceID,
                        BusinessSourceData = consume.BusinessSourceData
                    };
                    try
                    {
                        mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsume), "userconsume", "event_exchange");
                        consume.IsMQ = true;
                    }
                    catch (Exception ex)
                    {
                        consume.IsMQ = false;
                        consume.MQErr = ex.Message;
                    }

                    //消费积分数据入队列
                    ClientUser.MQ.Model.MQConsumeBonus mqconsumebonus = new ClientUser.MQ.Model.MQConsumeBonus()
                    {
                        MallID = cbh.MallID,
                        MallName = cbh.MallName,
                        ShopID = cbh.ShopID,
                        ShopName = cbh.ShopName,
                        ShopCode = cbh.ShopCode,
                        UserID = cbh.UserID,
                        UserName = cbh.UserName,
                        CardNo = cbh.CardNo,
                        Mobile = cbh.Mobile,
                        CommercialTypeID = cbh.CommercialTypeID,
                        CommercialTypeName = cbh.CommercialTypeName,
                        Amount = cbh.Amount,
                        TradeID = cbh.TradeID,
                        TradeNo = cbh.TradeNo,
                        TradeSerialNo = cbh.TradeSerialNo,
                        DeviceID = cbh.DeviceID,
                        TradeTime = cbh.TradeTime,
                        ConsBonusOrigin = cbh.ConsBonusOrigin,
                        PayType = cbh.PayType,
                        AppChannelID = cbh.AppChannelID,
                        AppChannelName = cbh.AppChannelName,
                        BusinessSourceID = cbh.BusinessSourceID,
                        BusinessSourceData = cbh.BusinessSourceData,
                        BonusAction = cbh.BonusAction,
                        Bonus = cbh.Bonus,
                        BasicConsumeBonus = cbh.Bonus,
                        CurrentBonus = mallcard.Bonus,
                        Desc = cbh.Desc,
                        Other = cbh.Other,
                        CreatorID = cbh.CreatorID,
                        Creator = cbh.Creator,
                        UpdatorID = cbh.UpdatorID,
                        Updator = cbh.Updator,
                        CreateTime = cbh.UpdateTime,
                    };
                    if (consumepaylist?.Count > 0)
                    {
                        mqconsumebonus.ConsumePayList = ModelConverter.ConvertObject<List<ContractModel.ConsumePay>, List<MQ.Model.ConsumePay>>(consumepaylist);
                    }
                    try
                    {
                        Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsumebonus), "user.consumebonus", "user");

                    }
                    catch (Exception ex)
                    {

                    }
                }
                await consumeRepo.InsertAsync(consume);

                //消费业务成功数据
                var consBus = new ConsumeBusiness()
                {
                    ConsumeID = consume.ID,
                    MallID = consume.MallID,
                    UserID = consume.UserID,
                    BusinessType = 1,
                    BusinessStatus = true,
                    UpdateTime = DateTime.Now
                };

                await consumeBusinessRepo.InsertAsync(consBus);

                //生成支付单
                if (consumeprolist != null && consumeprolist.Count() > 0)
                {
                    foreach (var pro in consumeprolist)
                    {
                        var consumepro = new ClientUser.Entity.Consumes.ConsumePromotion()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = pro.Amount,
                            No = pro.No,
                            PromotionType = pro.PromotionType,
                            RuleNo = pro.RuleNo,
                            Desc = pro.Desc,
                        };
                        await consumePromotionRepo.InsertAsync(consumepro);
                    }
                }
                //生成优惠单
                if (consumepaylist != null && consumepaylist.Count() > 0)
                {
                    foreach (var pay in consumepaylist)
                    {
                        var consumepay = new ClientUser.Entity.Consumes.ConsumePay()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = pay.Amount,
                            PayNo = pay.PayNo,
                            PayType = pay.PayType,
                        };
                        await consumePayRepo.InsertAsync(consumepay);
                    }

                }


                //生成Sku
                if (consumeSkuList != null && consumeSkuList.Count > 0)
                {
                    foreach (var sku in consumeSkuList)
                    {
                        var consumeSku = new ClientUser.Entity.Consumes.ConsumeSku()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            ShopName = sku.ShopName,
                            ShopType = sku.ShopType,
                            ShopNumber = sku.ShopNumber,
                            SkuNumber = sku.SkuNumber,
                            ShopUnitCost = sku.ShopUnitCost,
                            ShopTotalPrice = sku.ShopTotalPrice,
                            DiscountsAmount = sku.DiscountsAmount,
                            DealWithAmount = sku.DealWithAmount,
                            Remark = sku.Remark
                        };

                        await consumeSkuRepo.InsertAsync(consumeSku);
                    }
                }

            }
            //退消费数据
            else if (request.BonusAction == BonusAction.Cost_Return)
            {
                if (!userContext.IsThirdCRM())
                {
                    res.Code = -1;
                    res.Message = "只支持第三方CRM退货";
                    return res;
                }
                if (request.ReturnAmount <= 0)
                {
                    res.Code = -1;
                    res.Message = "退货金额不能为负数";
                    return res;
                }

                //查询消费积分记录
                ConsBonusHistory consBonusHistory = null;
                if (!string.IsNullOrEmpty(request.ConsumeTradeNo))
                {
                    consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.BonusAction == BonusAction.Cost && t.MallID == request.MallID && t.UserID == mallcard.UID && (t.TradeSerialNo == request.ConsumeTradeNo));
                }
                else
                {
                    consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.BonusAction == BonusAction.Cost && t.MallID == request.MallID && t.UserID == mallcard.UID && (t.ShopID == request.ShopID || t.ShopCode == request.ShopCode) && t.Amount == request.Amount && t.TradeTime == request.TradeTime);
                }

                if (consBonusHistory == null)
                {
                    res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                    res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                    return res;
                }

                if (consBonusHistory.ConsRefundType == ConsRefundType.Refunded)
                {
                    res.Code = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetValue();
                    res.Message = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetDesc();
                    return res;
                }

                if ((decimal)consBonusHistory.Amount - (decimal)consBonusHistory.ReturnAmount < (decimal)request.ReturnAmount)
                {
                    res.Code = ConsumeCodeEnum.ReturnAmountNotEnough.GetValue();
                    res.Message = ConsumeCodeEnum.ReturnAmountNotEnough.GetDesc();
                    return res;
                }

                //CRM退货退积分同步cache MallID+ID+TradeNo
                string cacheKey = string.Format("{0}{1}{2}", consBonusHistory.MallID, consBonusHistory.ID, request.TradeNo);
                //防重复提交
                bool isexist = await ClientUser.Business.UniqueIndexCache.Instance.Exist(7, cacheKey);
                if (isexist)
                {
                    res.Code = CodeEnum.RepeatSubmit.GetValue();
                    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                    return res;
                }

                #region returnBonusHistory赋值
                Entity.ReturnBonusHistory returnBonusHistory = new Entity.ReturnBonusHistory();

                returnBonusHistory.CurrentReturnID += (await autoIncrementedRepo.GetIncValue(request.MallID, "ConsBonusHistory", "CurrentReturnID", 1, 100000000));

                var returnBonusHistoryID = await returnBonusHistoryRepo.CreateIncIDAsync();
                returnBonusHistory.ID = returnBonusHistoryID;
                returnBonusHistory.UID = mallcard.UID;
                returnBonusHistory.UserName = consBonusHistory.UserName;
                returnBonusHistory.MallID = request.MallID;
                returnBonusHistory.TradeID = consBonusHistory.TradeID;
                returnBonusHistory.TradeSerialNo = consBonusHistory.TradeSerialNo;
                returnBonusHistory.MallName = consBonusHistory.MallName;
                returnBonusHistory.ShopID = consBonusHistory.ShopID;
                returnBonusHistory.ShopName = consBonusHistory.ShopName;
                returnBonusHistory.ShopCode = consBonusHistory.ShopCode;
                returnBonusHistory.CardNo = consBonusHistory.CardNo;
                returnBonusHistory.Mobile = consBonusHistory.Mobile;
                returnBonusHistory.CommercialTypeID = consBonusHistory.CommercialTypeID;
                returnBonusHistory.CommercialTypeName = consBonusHistory.CommercialTypeName;
                returnBonusHistory.ConsumeAmount = consBonusHistory.Amount;
                returnBonusHistory.TradeTime = consBonusHistory.TradeTime;
                returnBonusHistory.ConsBonusHistoryID = consBonusHistory.ID;
                returnBonusHistory.ReturnSerialNo = "";
                returnBonusHistory.Channel = ReturnChannelType.OpenInterface;
                returnBonusHistory.ThirdPartyID = request.AppChannelID;
                returnBonusHistory.ThirdPartyName = request.AppChannelName;

                returnBonusHistory.ReturnAmount = request.ReturnAmount.Value;
                returnBonusHistory.ComsumeBonus = Math.Abs(request.Bonus);
                returnBonusHistory.RealBonus = Math.Abs(request.Bonus);
                returnBonusHistory.SyncState = SyncState.Success;
                returnBonusHistory.BonusSyncState = SyncState.Success;
                returnBonusHistory.BonusErrCode = 1;
                returnBonusHistory.Remarks = request.Remark;
                #endregion

                await returnBonusHistoryRepo.InsertAsync(returnBonusHistory);

                consBonusHistory.ReturnAmount = (double)((decimal)consBonusHistory.ReturnAmount + (decimal)request.ReturnAmount);
                consBonusHistory.RealAmount = consBonusHistory.RealAmount - request.ReturnAmount.Value;
                consBonusHistory.ReturnBonus = consBonusHistory.ReturnBonus + request.Bonus;
                consBonusHistory.RealBonus = consBonusHistory.RealBonus + request.Bonus;

                if (consBonusHistory.RealAmount < 0)
                {
                    consBonusHistory.RealAmount = 0;
                }
                if (consBonusHistory.RealAmount == 0)
                {
                    consBonusHistory.ConsRefundType = ConsRefundType.Refunded;
                }
                else
                {
                    consBonusHistory.ConsRefundType = ConsRefundType.UnRefund;
                }

                await consBonusHistoryRepo.UpdateOneAsync(t => t.ID == consBonusHistory.ID,
                    ConsBonusHistoryRepo.Update.Set("RealAmount", consBonusHistory.RealAmount)
                    .Set("ReturnAmount", consBonusHistory.ReturnAmount)
                    .Set("ReturnBonus", consBonusHistory.ReturnBonus)
                    .Set(t => t.RealBonus, consBonusHistory.RealBonus)
                    .Set(t => t.ConsRefundType, consBonusHistory.ConsRefundType)
                    .Set(t => t.UpdateTime, DateTime.Now));

                //更改用户积分记录
                var bonushistoryuser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.UserID == consBonusHistory.UserID && t.RefID == consBonusHistory.TradeID && t.BonusAction == BonusAction.Cost);
                if (bonushistoryuser != null)
                {
                    bonushistoryuser.RealBonus = (double)((decimal)bonushistoryuser.RealBonus - (decimal)consBonusHistory.RealBonus);
                    await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonushistoryuser.ID, BonusHistoryUserRepo.Update.Set("RealBonus", bonushistoryuser.RealBonus).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                }

                #region 创建积分变更记录
                //会员积分历史
                var model = new BonusHistoryUser();
                model.MallID = consBonusHistory.MallID;

                model.UserID = mallcard.UID;
                model.RefID = returnBonusHistory.CurrentReturnID.ToString();
                model.BonusAction = BonusAction.Cost_Return;
                model.ActionName = BonusAction.Cost_Return.GetDesc();
                model.Bonus = -Math.Abs(request.Bonus);
                model.UsableBonus = mallcard.Bonus;
                model.RealBonus = -Math.Abs(request.Bonus);
                model.Desc = request.Remark;
                model.Other = "";
                model.MallCardID = mallcard.ID;
                model.CardNo = mallcard.CardNo;
                model.OpenCardNo = mallcard.RefID;
                model.Mobile = mallcard.Mobile;
                model.BonusTime = DateTime.Now;
                model.UpdateTime = DateTime.Now;
                model.CalculateTime = model.UpdateTime;
                model.CardTypeID = mallcard.CardTypeID ?? 0;

                await bonusHistoryUserRepo.InsertAsync(model);
                #endregion

                #region 退货退积分发布订阅
                ClientUser.MQ.Model.MQReturnBonusHistory mqReturnBonusHistory = new MQ.Model.MQReturnBonusHistory()
                {
                    ID = 0,
                    UID = mallcard.UID,
                    UserName = "",
                    MallID = request.MallID,
                    ReturnAmount = (request.ReturnAmount.HasValue ? request.ReturnAmount.Value : 0),
                    TradeID = consBonusHistory.TradeID,
                    TradeSerialNo = request.ConsumeTradeNo,
                    MallName = consBonusHistory.MallName,
                    ShopID = request.ShopID,
                    ShopName = consBonusHistory.ShopName,
                    ShopCode = request.ShopCode,
                    CardNo = mallcard.CardNo,
                    Mobile = mallcard.Mobile,
                    ConsumeAmount = request.Amount,
                    TradeTime = request.TradeTime,
                    ConsBonusHistoryID = consBonusHistory.ID,
                    ReturnSerialNo = request.TradeNo,
                    CurrentReturnID = 0,// request.TradeNo,
                    ComsumeBonus = Math.Abs(request.Bonus),
                    RealBonus = Math.Abs(request.Bonus),
                    CreateTime = (request.ReturnTime.HasValue && request.ReturnTime.Value > DateTime.MinValue ? request.ReturnTime.Value : DateTime.Now)
                };

                try
                {
                    MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqReturnBonusHistory), "usertopic.returnbonushistory." + mqReturnBonusHistory.MallID, "usertopic");
                }
                catch { }
                #endregion

            }

            return res;
        }
        /// <summary>
        /// 线下消费积分同步,支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateCRMConsumeBonusV2(UpdateCRMConsumeBonusResquestV2 requestv2)
        {
            ResponseModel res = new ResponseModel();
            if (requestv2 != null)
            {
                UpdateCRMConsumeBonusResquest request = ModelConverter.ConvertObject<UpdateCRMConsumeBonusResquestV2, UpdateCRMConsumeBonusResquest>(requestv2);
                request.Amount = requestv2.PayAmount;
                if (requestv2.ConsumePayList != null && requestv2.ConsumePayList.Count > 0)
                {
                    request.PayType = requestv2.ConsumePayList.FirstOrDefault().PayType;
                }
                res = await UpdateCRMConsumeBonus(request, requestv2.ConsumePromotionList, requestv2.ConsumePayList, requestv2.ConsumeSkuList);
            }
            else
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
            }
            return res;
        }

        #region For 车场
        /// <summary>
        /// 车场积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusRollbackResponse> BonusRollback(BonusRollbackRequest request)
        {
            BonusRollbackResponse res = new BonusRollbackResponse();
            var context = await ThirdPartAgent.ThirdPartContext.GetUserHelper(request.MallID);
            var result = await context.BonusRollback(request.MallID, request.UID, request.TradeSerialNo, request.BonusAction);
            if (result.DStatus == 1)
            {
                res.Data = new BonusRollbackCModel();
                res.Data.Bonus = result.Bonus;
                res.Data.CurrentBonus = result.CurrentBonus;
            }
            else
            {
                res.Code = result.DStatus;
                res.Message = result.Message;
            }
            return res;
        }

        #endregion

        #region 用户过期积分
        /// <summary>
        /// 获取用户到期的积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserExpiredBounsResponse> GetUserExpiredBouns(UserExpiredBounsRequest request)
        {
            UserExpiredBounsResponse res = new UserExpiredBounsResponse();
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var bounsClearModel = await userContext.BonusClear(request.MallID, request.UserID);
            if (bounsClearModel != null)
            {
                res.Data = new UserExpiredBounsModel();
                res.Data.Bonus = bounsClearModel.ClearBonus;
                res.Data.ClearTime = bounsClearModel.ClearTime;
                res.Data.RealClearTime = bounsClearModel.RealClearTime;
                if (bounsClearModel.ExpiredBounsDetails?.Count > 0)
                {
                    res.Data.ExpiredBounsDetails = new List<ExpiredBounsDetail>();
                    bounsClearModel.ExpiredBounsDetails.ForEach(t => res.Data.ExpiredBounsDetails.Add(new ExpiredBounsDetail()
                    {
                        ClearTime = t.ClearTime,
                        Bonus = t.Bonus
                    }));
                }
            }

            return res;
        }

        ///// <summary>
        ///// 获取用户到期的积分
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<UserExpiredBounsResponse> GetUserExpiredBouns(UserExpiredBounsRequest request)
        //{
        //    UserExpiredBounsResponse res = new UserExpiredBounsResponse();
        //    res.Data = new UserExpiredBounsModel();
        //    if (request == null || request.MallID == 0 || request.UserID == 0)
        //    {
        //        res.Code = CodeEnum.ParamsError.GetValue();
        //        res.Message = CodeEnum.ParamsError.GetDesc();
        //        return res;
        //    }

        //    //获取会员卡设置
        //    var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
        //    if (mallCardSetting == null || (mallCardSetting != null && mallCardSetting.IsThirdCRM))
        //    {
        //        return res;
        //    }

        //    //是否再次计算
        //    bool IsOnceAgain = false;
        //    var bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.Status == Status.Normal, sortExp: t => t.ClearTime, sortType: MongoDB.Repository.SortType.Ascending);
        //    if (bonusClearRuleList != null && bonusClearRuleList.Count > 0)
        //    {
        //        DateTime currentTime = DateTime.Now;
        //        bonusClearRuleList.ForEach((t) =>
        //        {
        //            var days = t.ClearTime.Day;
        //            if (t.ClearTime.Month == 2 && t.ClearTime.Day == 29)
        //            {
        //                if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
        //                {

        //                }
        //                else
        //                {
        //                    days = 28;
        //                }
        //            }
        //            DateTime date = new DateTime(currentTime.Year, t.ClearTime.Month, days);
        //            t.ClearTime = date.Date;
        //        });
        //    }
        //    else {
        //        return res;
        //    }

        //    //获取积分清零规则（距离当前时间最近，且清零时间大于当前时间的一条清零规则）
        //    var bonusClearRule = bonusClearRuleList.FirstOrDefault(t => t.MallID == request.MallID && t.Status == Status.Normal && t.ClearTime > DateTime.Now);
        //    if (bonusClearRule == null)
        //    {
        //        IsOnceAgain = true;
        //        //bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(filterExp: t => t.MallID == request.MallID && t.Status == Status.Normal, sortExp: t => t.ClearTime, sortType: MongoDB.Repository.SortType.Ascending);
        //        if (bonusClearRuleList != null && bonusClearRuleList.Count > 0)
        //        {
        //            bonusClearRuleList.ForEach((t) =>
        //            {
        //                t.ClearTime = t.ClearTime.AddYears(1);
        //            });

        //            //获取积分清零规则（距离当前时间最近，且清零时间大于当前时间的一条清零规则）
        //            bonusClearRule = bonusClearRuleList.FirstOrDefault(t => t.MallID == request.MallID && t.Status == Status.Normal && t.ClearTime > DateTime.Now);
        //        }
        //    }

        //    if (bonusClearRule != null)
        //    {
        //        //获取会员卡
        //        var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal && t.IsBindUser == true);
        //        if (mallCard != null)
        //        {
        //            #region 积分清零截止日期计算

        //            DateTime currentTime = DateTime.Now;
        //            var days = bonusClearRule.ClearEndTime.Day;
        //            if (bonusClearRule.ClearEndTime.Month == 2 && bonusClearRule.ClearEndTime.Day == 29)
        //            {
        //                if ((currentTime.Year % 4 == 0 && currentTime.Year % 100 != 0) || currentTime.Year % 400 == 0)
        //                {

        //                }
        //                else
        //                {
        //                    days = 28;
        //                }
        //            }
        //            DateTime date = new DateTime(currentTime.Year, bonusClearRule.ClearEndTime.Month, days);
        //            DateTime clearEndTime = date.Date.AddYears(-(int)bonusClearRule.ClearYear);
        //            if (IsOnceAgain)
        //            {
        //                clearEndTime = clearEndTime.AddYears(1);
        //            }

        //            #endregion
        //            BonusClearRequest bcRequest = new BonusClearRequest()
        //            {
        //                MallID = mallCard.MallID,
        //                UserID = mallCard.UID,
        //                BonusClearRuleID = bonusClearRule.ID,
        //                ClearEndTime = clearEndTime,
        //                Bonus = mallCard.Bonus,
        //                IsClear = false
        //            };

        //            var bcRes = await BonusClear(bcRequest);
        //            if (bcRes.Code == CodeEnum.Success.GetValue())
        //            {
        //                res.Data.Bonus = bcRes.Bonus;
        //                res.Data.ClearTime = bonusClearRule.ClearTime;
        //            }
        //        }
        //    }


        //    return res;
        //}

        /// <summary>
        /// 积分清零的积分计算或者积分清零操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusClearResponse> BonusClear(BonusClearRequest request)
        {
            BonusClearResponse res = new BonusClearResponse();

            if (request == null || request.MallID == 0 || request.UserID == 0 || request.BonusClearRuleID == 0 || request.ClearEndTime == DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //获取用户积分清零历史记录
            var clearHistory = await userBonusClearHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID, sortExp: x => x.ClearTime, sortType: SortType.Descending);

            if (clearHistory == null || (clearHistory != null && clearHistory.ClearTime.HasValue && clearHistory.ClearTime.Value < request.ClearEndTime))
            {
                //获取会员清零截止日期之后的获得积分变更历史
                var clearRearBonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == request.UserID && t.MallID == request.MallID && t.CalculateTime >= request.ClearEndTime && t.RealBonus > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });

                double lastTotalBonus = (clearRearBonusHistoryList != null && clearRearBonusHistoryList.Count > 0 ? clearRearBonusHistoryList.Sum(t => t.RealBonus) : 0);

                //用户可用积分大于截止日期之后的获得积分
                if (request.Bonus > lastTotalBonus)
                {
                    double clearBonus = request.Bonus - lastTotalBonus;
                    res.Bonus = clearBonus;
                    if (!request.IsClear)
                    {
                        return res;
                    }
                    //if (lastTotalBonus <= 0)
                    //    clearBonus = mc.Bonus;

                    var createID = await userRepo.CreateIncIDAsync();
                    Mc.ClientUser.Service.ContractModel.BonusPostRequest bonusRequest = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UserID,
                        RefID = createID.ToString(),
                        Bonus = -clearBonus,
                        BonusAction = BonusAction.BonusClear_Redu
                    };

                    //积分（增减）变更操作
                    var result = await Mc.ClientUser.Service.BonusService.ModifyVipBonus(bonusRequest);
                    if (result.Code == CodeEnum.Success.GetValue())
                    {
                        Mc.ClientUser.Entity.Bonus.UserBonusClearHistory entity = new Mc.ClientUser.Entity.Bonus.UserBonusClearHistory()
                        {
                            ID = createID,
                            MallID = request.MallID,
                            UserID = request.UserID,
                            BCID = request.BonusClearRuleID,
                            ClearBonus = -clearBonus,
                            BeforeBonus = request.Bonus,
                            AfterBonus = result.Data != null ? result.Data.Bonus : 0,
                            ClearTime = request.ClearEndTime,
                        };
                        //生成用户积分清零历史记录
                        await userBonusClearHistoryRepo.InsertAsync(entity);
                    }
                }
            }

            return res;
        }
        #endregion

        public static async Task<CheckPTBonusIsExistResponse> CheckPosTicketBonusIsExist(CheckPTBonusIsExistRequest request)
        {
            CheckPTBonusIsExistResponse res = new CheckPTBonusIsExistResponse();
            res.Data = new CheckPTBonusIsExistCModel();
            if (request.MallID == 0 || request.UID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status != Mall.Enum.Status.Deleted);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            if (mall.Status == Mall.Enum.Status.Freezed)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }

            var user = await userRepo.GetAsync(t => t.ID == request.UID && t.Status == Mall.Enum.Status.Normal);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            if (request.ShopID.HasValue && request.Amount > 0 && request.TradeTime.HasValue)
            {
                var posTicketBonus = await posTicketBonusRepo.CheckIsExist(request.MallID, request.UID, request.ShopID, request.Amount, request.TradeTime, request.DeviceID, request.SerialNo, request.Additional1, request.Additional2, request.PayType);
                if (posTicketBonus != null)
                {
                    res.Data.IsExist = true;
                }
            }

            return res;
        }

        /// <summary>
        /// 获取商场待审核拍照积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetWaitApprovePTBonusResponse> GetWaitApprovePTBonus(GetWaitApprovePTBonusRequest request)
        {
            GetWaitApprovePTBonusResponse res = new GetWaitApprovePTBonusResponse();
            res.Data = new GetWaitApprovePTBonusCModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var createTimeStart = DateTime.Now.Date.AddMonths(-1);
            var createTimeEnd = DateTime.Now;

            try
            {
                res.Data.Count = await posTicketBonusRepo.CountAsync(t => t.MallID == request.MallID && t.Status == PosTicketBonusStatus.WaitApprove && t.CreateTime >= createTimeStart && t.CreateTime <= createTimeEnd && t.DelStatus == Status.Normal, hint: "MallID_1_Status_1_DelStatus_1_CreateTime_1");
            }
            catch (Exception ex)
            {
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>

        /// 获取商场待审核的超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(GetWaitApproveBonusLimitRequest request)
        {
            GetWaitApproveBonusLimitResponse res = new GetWaitApproveBonusLimitResponse();

            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetWaitApproveBonusLimit(request.MallID);
            return res;
        }

        /// 积分回滚
        /// </summary>
        /// <returns></returns>
        public static async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();
            if (string.IsNullOrEmpty(request.RefID) || request.MallID == 0 || request.UserID == 0 || string.IsNullOrEmpty(request.RollBackRefID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //var bhu = await bonushistoryuserrep.GetAsync(t => t.MallID == request.MallID && t.BonusAction == request.BonusAction && t.RefID == request.RefID);
            //if (bhu == null)
            //{
            //    res.Code = BonusCodeEnum.BonusRollBackNotExist.GetValue();
            //    res.Message = BonusCodeEnum.BonusRollBackNotExist.GetDesc();
            //    return res;
            //}
            //if (request.Bonus == 0)
            //{
            //    //回滚积分未传值，则整单退
            //    request.Bonus = -bhu.RealBonus;
            //}

            //防重复提交
            bool isexist = await ClientUser.Business.UniqueIndexCache.Instance.Exist(13, string.Format("{0}{1}{2}", request.MallID, request.BonusAction.GetValue(), request.RefID));
            if (isexist)
            {
                res.Code = CodeEnum.RepeatSubmit.GetValue();
                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                return res;
            }

            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(request.MallID, (BonusAction)request.BonusAction, false, true);
            BonusTacticContext context = new BonusTacticContext(super);
            var tacres = await context.BonusTactic(request.MallID, 0, request.UserID, (BonusAction)request.BonusAction, request.RefID, request.Bonus, 0, "", null, request.Reason, 0, "", false, "", "", 0, ""
                , ""
                , ""
                , ""
                , ""
                , request.Other
                , request.AppChannelID,
                request.AppChannelName,
                0,
                request.BusinessSourceID,
                request.BusinessSourceData
                , isRollback: true
                , rollBackRefID: request.RollBackRefID
                );
            res.Code = tacres.Code;
            res.Message = tacres.Message;
            return res;

        }

        /// <summary>
        /// 获取商场审核失败拍照积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetFailPosTicketBonusResponse> GetFailPosTicketBonus(GetFailPosTicketBonusRequest request)
        {
            GetFailPosTicketBonusResponse res = new GetFailPosTicketBonusResponse();
            res.Data = new GetFailPosTicketBonusCModel();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var createTimeStart = DateTime.Now.Date.AddMonths(-1);
            var createTimeEnd = DateTime.Now;

            try
            {
                res.Data.Count = await posTicketBonusRepo.CountAsync(t => t.MallID == request.MallID && t.Status == PosTicketBonusStatus.Fail && t.CreateTime >= createTimeStart && t.CreateTime <= createTimeEnd && t.DelStatus == Status.Normal, hint: "MallID_1_Status_1_DelStatus_1_CreateTime_1");
            }
            catch (Exception ex)
            {
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 获取积分清零配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBonusClearConfigResponse> GetBonusClearConfig(GetBonusClearConfigRequest request)
        {
            GetBonusClearConfigResponse res = new GetBonusClearConfigResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var bonusClearConfig = await bonusClearConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal);
            if (bonusClearConfig != null)
            {
                res.Data = new BonusClearConfigCModel();
                res.Data.MallID = bonusClearConfig.MallID;
                res.Data.DisplayMonthCount = bonusClearConfig.DisplayMonthCount;
            }

            return res;
        }

        /// <summary>
        /// 线下积分审核回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CRMBonusVerifyCallBack(CRMBonusVerifyCallBackRequest request)
        {
            ResponseModel res = new ResponseModel();
            #region 参数验证
            if (request == null
                    || request.MallID <= 0
                    || string.IsNullOrEmpty(request.RefID)
                    || request.BonusVerifyTime == DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.BonusVerifyStatus != BonusVerifyStatus.Closed
                && request.BonusVerifyStatus != BonusVerifyStatus.Verified)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            #endregion

            //商场信息
            var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.BonusAction == request.BonusAction && t.AuditStatus == BonusVerifyStatus.WaitVerify);
            if (bonusHistoryUser == null)
            {
                res.Code = BonusCodeEnum.BonusHistoryUserNotExist.GetValue();
                res.Message = BonusCodeEnum.BonusHistoryUserNotExist.GetDesc();
                return res;
            }

            //会员信息
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            //会员卡配置
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallCardSetting == null)
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
                return res;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Normal;
            DateTime? invalidTime = null;
            if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
            {
                dataStatus = DataStatus.Invalid;
                invalidTime = curTime;
            }
            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.Bonus, request.Bonus)
                 .Set(t => t.RealBonus, request.Bonus)
                 .Set(t => t.AuditStatus, request.BonusVerifyStatus)
                 .Set(t => t.AuditorTime, request.BonusVerifyTime)
                 .Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.UpdateTime, curTime));

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID && t.AuditStatus == BonusVerifyStatus.WaitVerify);
                if (consBonusHistory != null)
                {
                    await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.Bonus, request.Bonus)
                                 .Set(t => t.RealBonus, request.Bonus)
                                 .Set(t => t.AuditStatus, request.BonusVerifyStatus)
                                 .Set(t => t.AuditorTime, request.BonusVerifyTime)
                                 .Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.UpdateTime, curTime));

                    //消费积分--积分审核为通过执行发布订阅与消息中心推送
                    if (request.BonusVerifyStatus == BonusVerifyStatus.Verified)
                    {
                        #region 消费积分发布订阅
                        //消费积分数据入队列
                        ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
                        {
                            MallID = consBonusHistory.MallID,
                            MallName = consBonusHistory.MallName,
                            ShopID = consBonusHistory.ShopID,
                            ShopName = consBonusHistory.ShopName,
                            ShopCode = consBonusHistory.ShopCode,
                            UserID = consBonusHistory.UserID,
                            UserName = consBonusHistory.UserName,
                            CardNo = consBonusHistory.CardNo,
                            Mobile = consBonusHistory.Mobile,
                            CommercialTypeID = consBonusHistory.CommercialTypeID,
                            CommercialTypeName = consBonusHistory.CommercialTypeName,
                            Amount = consBonusHistory.Amount,
                            TradeID = consBonusHistory.TradeID,
                            TradeNo = consBonusHistory.TradeNo,
                            TradeSerialNo = consBonusHistory.TradeSerialNo,
                            DeviceID = consBonusHistory.DeviceID,
                            TradeTime = consBonusHistory.TradeTime,
                            ConsBonusOrigin = consBonusHistory.ConsBonusOrigin,
                            PayType = consBonusHistory.PayType,
                            AppChannelID = consBonusHistory.AppChannelID,
                            AppChannelName = consBonusHistory.AppChannelName,
                            BusinessSourceID = consBonusHistory.BusinessSourceID,
                            BusinessSourceData = consBonusHistory.BusinessSourceData,
                            BonusAction = consBonusHistory.BonusAction,
                            Bonus = request.Bonus,
                            BasicConsumeBonus = request.Bonus,
                            CurrentBonus = request.CurrentBonus,
                            Desc = consBonusHistory.Desc,
                            Other = consBonusHistory.Other,
                            CreatorID = consBonusHistory.CreatorID,
                            Creator = consBonusHistory.Creator,
                            UpdatorID = consBonusHistory.UpdatorID,
                            Updator = consBonusHistory.Updator,
                            CreateTime = curTime
                        };
                        try
                        {
                            //Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsume), "user.consumebonus", "user");
                            ConsumeBonusPub.Pub(mqconsume);
                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion

                        if (request.Bonus != 0)
                        {
                            #region 消息中心推送1.0
                            try
                            {
                                //触发积分变更推送
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("curScore", (request.CurrentBonus).ToString());
                                parameters.Add("changeScore", request.Bonus.ToString());
                                parameters.Add("changeTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                parameters.Add("money", consBonusHistory.Amount.ToString());
                                parameters.Add("shop", consBonusHistory.ShopName);
                                parameters.Add("changeRemark", consBonusHistory.Desc);
                                parameters.Add("tradeTime", (consBonusHistory.TradeTime.HasValue ? consBonusHistory.TradeTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : curTime.ToString("yyyy年MM月dd日 HH:mm:ss")));
                                MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointchange_consume",
                                    MallId = (int)request.MallID,
                                    Parameters = parameters,
                                    UserId = mallCard.UID
                                };
                                //推送消息
                                MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            #region 消息中心推送2.0
                            try
                            {
                                //触发积分变更推送
                                //消息推送参数
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("curScore", (request.CurrentBonus).ToString());
                                parameters.Add("changeScore", request.Bonus.ToString());
                                parameters.Add("changeTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                parameters.Add("money", consBonusHistory.Amount.ToString());
                                //parameters.Add("shop", consBonusHistory.ShopName);
                                parameters.Add("ShopName", consBonusHistory.ShopName);
                                parameters.Add("changeRemark", consBonusHistory.Desc);
                                parameters.Add("tradeTime", (consBonusHistory.TradeTime.HasValue ? consBonusHistory.TradeTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : curTime.ToString("yyyy年MM月dd日 HH:mm:ss")));
                                MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                {
                                    Module = "point",
                                    Event = "pointchange_consume",
                                    MallId = request.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                                };
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                        }
                    }

                    //消费积分记录相关消费信息
                    var consume = await consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID);
                    if (consume != null)
                    {
                        //如果积分审核状态为关闭修改消费数据状态为作废
                        if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
                        {
                            await consumeRepo.FindOneAndUpdateAsync(t => t.ID == consume.ID, ConsumeRepo.Update.Set(t => t.DataStatus, DataStatus.Invalid).Set(t => t.UpdateTime, curTime).Set(t => t.InvalidTime, curTime));
                        }
                        long refid = 0;
                        //消费积分来源是客服台积分或者拍照积分
                        //&&RefID有值能转换
                        if ((consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord || consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            && !string.IsNullOrEmpty(consume.RefID)
                            && long.TryParse(consume.RefID, out refid))
                        {
                            //临时增加状态处理
                            PosTicketBonusStatus csTicketBonusStatus = PosTicketBonusStatus.Approved;
                            PosTicketBonusStatus posTicketBonusStatus = PosTicketBonusStatus.Approved;
                            var desc = "";
                            var bonus = request.Bonus;
                            if (request.BonusVerifyStatus == BonusVerifyStatus.Closed)
                            {
                                posTicketBonusStatus = PosTicketBonusStatus.Reject;
                                csTicketBonusStatus = PosTicketBonusStatus.Fail;
                                desc = request.Desc;
                                bonus = 0;
                            }
                            //else if (request.BonusVerifyStatus == BonusVerifyStatus.Invalid)
                            //{
                            //    posTicketBonusStatus = PosTicketBonusStatus.Fail;
                            //}


                            //查询客服台积分表
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID && t.Status == PosTicketBonusStatus.Approving,
                                    CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.Bonus), bonus)
                                   .Set(nameof(CsTicketBonus.Status), csTicketBonusStatus)
                                   .Set(nameof(CsTicketBonus.VerifyTime), curTime)
                                   .Set(nameof(CsTicketBonus.VerifyMsg), desc));
                            }
                            //查询拍照积分表
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                var entity = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid && t.Status == PosTicketBonusStatus.Approving, PosTicketBonusRepo.Update
                                             .Set(nameof(PosTicketBonus.Bonus), bonus)
                                             .Set(nameof(PosTicketBonus.Status), posTicketBonusStatus)
                                             .Set(nameof(PosTicketBonus.IsOnlyMark), consBonusHistory.IsOnlyMark)
                                             .Set(nameof(PosTicketBonus.Reason), desc)
                                             .Set(nameof(PosTicketBonus.VerifyTime), curTime)
                                             .Set(nameof(PosTicketBonus.VerifyMsg), desc));
                                if (entity != null)
                                {
                                    if (posTicketBonusStatus == PosTicketBonusStatus.Approved)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", request.CurrentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointchecksuccess",
                                                MallId = (int)consume.MallID,
                                                Parameters = parameters,
                                                UserId = consume.UserID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", request.CurrentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointchecksuccess",
                                                MallId = consume.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = consume.UserID }
                                            };
                                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                    else if (posTicketBonusStatus == PosTicketBonusStatus.Reject)
                                    {

                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointcheckfail",
                                                MallId = (int)entity.MallID,
                                                Parameters = parameters,
                                                UserId = entity.UID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointcheckfail",
                                                MallId = entity.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = entity.UID }
                                            };
                                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                }
            }

            try
            {
                //积分变更--积分审核为通过执行发布订阅与消息中心推送
                if (request.BonusVerifyStatus == BonusVerifyStatus.Verified)
                {
                    ///当获得积分大于或者小于0时触发积分推送
                    if (request.Bonus != 0 && bonusHistoryUser.BonusAction != BonusAction.Cost)
                    {
                        #region 消息中心推送1.0
                        try
                        {
                            //触发积分变更推送
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("curScore", (request.CurrentBonus).ToString());
                            parameters.Add("changeScore", request.Bonus.ToString());
                            parameters.Add("changeTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                            parameters.Add("scoreType", bonusHistoryUser.BonusAction.GetDesc());
                            parameters.Add("changeRemark", bonusHistoryUser.Desc);
                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                            {
                                BusinessModuleId = "point",
                                BusinessNodeId = "pointchange",
                                MallId = (int)request.MallID,
                                Parameters = parameters,
                                UserId = mallCard.UID
                            };
                            //推送消息
                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion
                        #region 消息中心推送2.0
                        try
                        {
                            //触发积分变更推送
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("curScore", (request.CurrentBonus).ToString());
                            parameters.Add("changeScore", request.Bonus.ToString());
                            parameters.Add("changeTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                            parameters.Add("scoreType", bonusHistoryUser.BonusAction.GetDesc());
                            parameters.Add("changeRemark", bonusHistoryUser.Desc);
                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                            {
                                Module = "point",
                                Event = "pointchange",
                                MallId = request.MallID,
                                Parameters = parameters,
                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallCard.UID }
                            };
                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion
                    }

                    #region 积分变更事件埋点

                    //积分变更事件埋点
                    ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                    {
                        EventID = string.Format("{0}{1}{2}", mallCard.MallID, bonusHistoryUser.BonusAction, bonusHistoryUser.RefID),
                        MallID = mallCard.MallID,
                        UserID = mallCard.UID,
                        CardNo = mallCard.CardNo,
                        GetBonus = request.Bonus,
                        AfterBonus = request.CurrentBonus,
                        BonusAction = bonusHistoryUser.BonusAction,
                        Desc = bonusHistoryUser.Desc,
                        RefID = bonusHistoryUser.RefID,
                        CreateTime = curTime,
                        //BusinessSourceID = businessSourceID,
                        //BusinessSourceData = businessSourceData
                    };

                    BonusChangePub.Pub(mqBonusChange);
                    //MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");

                    #endregion
                }
                #region 积分处理结果事件发布订阅
                //积分处理结果事件发布订阅
                ClientUser.MQ.Model.MQBonusHandleResult mqBonusHandleResult = new ClientUser.MQ.Model.MQBonusHandleResult()
                {
                    BonusHistoryUserID = bonusHistoryUser.ID,
                    MallID = mallCard.MallID,
                    UserID = mallCard.UID,
                    MallCardID = mallCard.ID,
                    CardNo = mallCard.CardNo,
                    Mobile = mallCard.Mobile,
                    BonusAction = bonusHistoryUser.BonusAction,
                    TradeID = bonusHistoryUser.RefID,
                    BonusVerifyStatus = request.BonusVerifyStatus,
                    BonusVerifyTime = request.BonusVerifyTime,
                    Bonus = request.Bonus,
                    DesiredBonus = bonusHistoryUser.DesiredBonus,
                    BonusTime = bonusHistoryUser.BonusTime,
                    Desc = request.Desc,
                    CreateTime = curTime
                };
                if (consBonusHistory != null)
                {
                    mqBonusHandleResult.ShopID = consBonusHistory.ShopID;
                    mqBonusHandleResult.ShopName = consBonusHistory.ShopName;
                    mqBonusHandleResult.ShopCode = consBonusHistory.ShopCode;
                    mqBonusHandleResult.Amount = consBonusHistory.Amount;
                    mqBonusHandleResult.TradeNo = consBonusHistory.TradeNo;
                    mqBonusHandleResult.TradeSerialNo = consBonusHistory.TradeSerialNo;
                    mqBonusHandleResult.TradeTime = consBonusHistory.TradeTime;
                }
                #endregion

                try
                {
                    BonusHandlerPub.Pub(mqBonusHandleResult);
                    //MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusHandleResult), "usertopic.bonushandleresult." + mall.ID, "usertopic");
                }
                catch (Exception)
                {
                }

            }
            catch (Exception ex)
            {
            }

            return res;
        }

        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetClearBonusDetailResponse> GetClearBonusDetail(GetClearBonusDetailRequest request)
        {
            GetClearBonusDetailResponse res = new GetClearBonusDetailResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal && t.IsBindUser);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetClearBonusDetail(request.MallID, mallcard, pageSize: request.PageSize);
            return res;
        }

        /// <summary>
        /// 线下积分作废回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CRMBonusInvalidCallBack(CRMBonusInvalidCallBackRequest request)
        {
            ResponseModel res = new ResponseModel();
            #region 参数验证
            if (request == null
                    || request.MallID <= 0
                    || string.IsNullOrEmpty(request.RefID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            #endregion

            //商场信息
            var mall = await mallrepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.BonusAction == request.BonusAction);
            if (bonusHistoryUser == null)
            {
                res.Code = BonusCodeEnum.BonusHistoryUserNotExist.GetValue();
                res.Message = BonusCodeEnum.BonusHistoryUserNotExist.GetDesc();
                return res;
            }

            //会员信息
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Invalid;
            DateTime invalidTime = curTime;
            var invalidDesc = request.Desc;

            await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.InvalidDesc, invalidDesc)
                 .Set(t => t.UpdateTime, curTime));

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID);
                if (consBonusHistory != null)
                {
                    await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.InvalidDesc, invalidDesc)
                                 .Set(t => t.UpdateTime, curTime));

                    //消费积分记录相关消费信息作废
                    var consume = await consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID);
                    if (consume != null)
                    {
                        await consumeRepo.FindOneAndUpdateAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID,
                            ConsumeRepo.Update.Set(t => t.DataStatus, dataStatus)
                            .Set(t => t.InvalidTime, invalidTime)
                            .Set(t => t.UpdateTime, curTime));
                    }

                    //退货退积分记录作废
                    await returnBonusHistoryRepo.UpdateManyAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.Status == Status.Normal, ReturnBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                  .Set(t => t.InvalidTime, invalidTime)
                                  .Set(t => t.UpdateTime, curTime));
                }
            }

            #region 积分作废事件发布订阅
            //积分作废事件发布订阅
            ClientUser.MQ.Model.MQBonusInvalid mqBonusInvalid = new ClientUser.MQ.Model.MQBonusInvalid()
            {
                MallID = mallCard.MallID,
                BonusAction = bonusHistoryUser.BonusAction,
                RefID = bonusHistoryUser.RefID,
                Bonus = bonusHistoryUser.Bonus,
                InvalidTime = invalidTime,
                InvalidDesc = invalidDesc
            };

            if (consBonusHistory != null)
            {
                mqBonusInvalid.ShopID = consBonusHistory.ShopID;
                mqBonusInvalid.ShopName = consBonusHistory.ShopName;
                mqBonusInvalid.ShopCode = consBonusHistory.ShopCode;
                mqBonusInvalid.Amount = consBonusHistory.Amount;
                mqBonusInvalid.TradeNo = consBonusHistory.TradeNo;
                mqBonusInvalid.TradeSerialNo = consBonusHistory.TradeSerialNo;
                mqBonusInvalid.TradeTime = consBonusHistory.TradeTime;
                mqBonusInvalid.TradeID = consBonusHistory.TradeID;
            }

            try
            {
                BonusInvalidPub.Pub(mqBonusInvalid);
                //MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusInvalid), "usertopic.bonusinvalid." + mall.ID, "usertopic");
            }
            catch (Exception)
            {
            }
            #endregion

            return res;
        }

        /// <summary>
        /// 获取用户积分清零计划查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(UserExpiredBounsPlanRequest request)
        {
            UserExpiredBounsPlanResponse res = new UserExpiredBounsPlanResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //获取会员卡
            var mallCard = await mallCardRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);

            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetUserExpiredBounsPlan(request.MallID, request.UserID, mallCard.RefID, request.ClearTime, request.ClearPlanType);
            return res;
        }

        /// <summary>
        /// 积分变动查询支持分页接口(开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBonusListForOpenResponse> GetBonusListForOpen(GetBonusListForOpenRequest request)
        {
            GetBonusListForOpenResponse res = new GetBonusListForOpenResponse();
            res.Data = new GetBonusListForOpen();
            res.Data.List = new List<GetBonusListForOpenModel>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;//默认十条
            //分页数据单页获取最大量不超过20条
            if (request.PageSize > 50)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "单页获取最大量不超过50条";
                return res;
            }

            //时间参数校验
            //request的时间范围校验
            bool hasBonusRange = request.BonusStartTime.HasValue && request.BonusEndTime.HasValue;
            bool hasCreateRange = request.CreateStartTime.HasValue && request.CreateEndTime.HasValue;

            // 必须至少设置一个时间范围
            if (!hasBonusRange && !hasCreateRange)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "必须设置积分变动时间或积分录入时间范围";
                return res;
            }

            // 校验积分变动时间范围
            if (hasBonusRange)
            {
                // 检查开始时间是否晚于结束时间
                if (request.BonusStartTime.Value > request.BonusEndTime.Value)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "积分变动的开始时间不能晚于结束时间";
                    return res;
                }

                // 检查时间范围是否在24小时内（含24小时）
                if (request.BonusStartTime.Value.AddHours(24) > request.BonusEndTime.Value)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "积分变动时间范围不能超过24小时";
                    return res;
                }
            }

            // 校验积分录入时间范围
            if (hasCreateRange)
            {
                // 检查开始时间是否晚于结束时间
                if (request.CreateStartTime.Value > request.CreateEndTime.Value)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "积分创建的开始时间不能晚于结束时间";
                    return res;
                }

                // 检查时间范围是否在24小时内（含24小时）
                if (request.CreateStartTime.Value.AddHours(24) > request.CreateEndTime.Value)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = "积分创建时间范围不能超过24小时";
                    return res;
                }
            }

            //以pageIngID排序
            long? id = null;
            if (request.PagingID > 0)
                id = request.PagingID;

            var list = await bonushistoryuserrep.GetListWebForOpen(request.MallID, request.BonusStartTime, request.BonusEndTime, request.CreateStartTime, request.CreateEndTime, id, request.PageSize);
            res.Data.Count = await bonushistoryuserrep.GetCountWebForOpen(request.MallID, request.BonusStartTime, request.BonusEndTime, request.CreateStartTime, request.CreateEndTime, id);
            if (list == null || list.Count == 0)
            {
                return res;
            }
            res.Data.PagingID = list[list.Count - 1].ID;


            res.Data.List = ModelConverter.ConvertObject<List<BonusHistoryUser>, List<GetBonusListForOpenModel>>(list);

            return res;

        }

        /// <summary>
        /// 获取拍照申请记录列表V2（返回更多信息）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PosTicketBonusResponseV2> GetPosTicketBonusV2(PosTicketBonusRequestV2 request)
        {
            PosTicketBonusResponseV2 res = new PosTicketBonusResponseV2();
            res.Data = new List<PosTicketBonusCModelV2>();
            //因为要冗余退货信息，为避免对数据库造成太大压力，分页限制多多十条数据
            if (request == null || request.MallID == 0 || request.UserID == 0 || request.PageSize > 10)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //todo 使用ES进行查询
            var posTicketBonuList = await posTicketBonusRepo.GetList(request.MallID, request.UserID,request.CreateTimeStart,request.CreateTimeEnd,Status.Normal, request.PageIndex, request.PageSize);
            if (posTicketBonuList != null && posTicketBonuList.Count > 0)
            {
                var idList = posTicketBonuList.Select(x => x.ID.ToString()).ToList();

                //1、查找消费
                var consumeList = await consumeRepo.GetListAsync(t => t.MallID == request.MallID && idList.Contains(t.RefID) && t.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus && t.DataStatus != DataStatus.Invalid);
                var tradeIds= consumeList!=null && consumeList.Count>0? consumeList.Select(x=>x.TradeID).ToList(): null;

                //2、查找消费积分记录
                var consBonusHistoryList = tradeIds==null?new List<ConsBonusHistory>(): await consBonusHistoryRepo.GetListAsync(t => t.MallID == request.MallID && tradeIds.Contains(t.TradeID));
                var consBonusIDs= consBonusHistoryList.Count()<=0?null: consBonusHistoryList.Select(x=>x.ID).ToList();

                //3、根据消费积分记录查询退货单
                var returnBonuList = consBonusIDs==null?new List<ReturnBonusHistory>(): await returnBonusHistoryRepo.GetListAsync(t => t.MallID == request.MallID && consBonusIDs.Contains(t.ConsBonusHistoryID));

                posTicketBonuList.ForEach(x =>
                {
                    var consume = consumeList.FirstOrDefault(t => t.RefID == x.ID.ToString());

                    var consBonusHistory= consume==null?null: consBonusHistoryList.FirstOrDefault(t=>t.TradeID == consume.TradeID.ToString());

                    var returnBonus = consBonusHistory ==null?null: returnBonuList.Where(t =>  t.ConsBonusHistoryID == consBonusHistory.ID).ToList();

                    var itemData=new PosTicketBonusCModelV2()
                    {
                        ID= x.ID,
                        PosTicketPhoto = x.PosTicketPhoto,
                        PosTicketPhotoList=x.PosTicketPhotoList,
                        Amount = x.Amount,
                        Bonus = x.Bonus,
                        Reason = x.Reason,
                        Desc = x.Desc,
                        OpDesc= x.OpDesc,
                        CreateTime = x.CreateTime,
                        ApprovedTime = x.ApprovedTime,
                        Status = x.Status,
                        IsOnlyMark = x.IsOnlyMark,
                        TradeTime = x.TradeTime,

                        ShopName = consBonusHistory == null ? "" : consBonusHistory.ShopName,
                        ReturnHistoryList = new List<ReturnBonusHistorySimpleModel>()
                    };

                    if (returnBonus != null && returnBonus.Count > 0)
                    {
                        returnBonus.ForEach(t => itemData.ReturnHistoryList.Add(new ContractModel.ReturnBonusHistorySimpleModel()
                        {
                            ReturnSerialNo = t.ReturnSerialNo,
                            ReturnTime = t.CreateTime,
                            ReturnAmount = t.ReturnAmount,
                            ComsumeBonus = t.ComsumeBonus,
                            RealBonus = t.RealBonus,
                            BonusAmountDifference = t.BonusAmountDifference,
                            Remarks = t.Remarks
                        }));
                    }

                    res.Data.Add(itemData);
                });
            }
            return res;
        }

        /// <summary>
        ///  获取拍照申请记录详情(含消费单的退货信息)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetPosTicketBonusDetailsResponse> GetPosTicketBonusDetails(GetPosTicketBonusDetailsRequest request)
        {
            GetPosTicketBonusDetailsResponse res = new GetPosTicketBonusDetailsResponse();
            res.Data = new PosTicketBonusCModelV2();
            if (request == null || request.ID <=0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var posTicketBonus = await posTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID && x.UID == request.UserID);
            if (posTicketBonus == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            //1、查找消费
            var consume = await consumeRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == posTicketBonus.ID.ToString() && t.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus && t.DataStatus != DataStatus.Invalid);

            //2、查找消费积分记录
            var consBonusHistory = consume == null ? null : await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == consume.TradeID);

            //3、根据消费积分记录查询退货单
            var returnBonuList = consBonusHistory == null ? new List<ReturnBonusHistory>() :
                await returnBonusHistoryRepo.GetListAsync(t => t.MallID == request.MallID && t.ConsBonusHistoryID == consBonusHistory.ID);


            var itemData = new PosTicketBonusCModelV2()
            {
                ID = posTicketBonus.ID,
                PosTicketPhoto = posTicketBonus.PosTicketPhoto,
                PosTicketPhotoList = posTicketBonus.PosTicketPhotoList,
                Amount = posTicketBonus.Amount,
                Bonus = posTicketBonus.Bonus,
                Reason = posTicketBonus.Reason,
                CreateTime = posTicketBonus.CreateTime,
                ApprovedTime = posTicketBonus.ApprovedTime,
                Status = posTicketBonus.Status,
                IsOnlyMark = posTicketBonus.IsOnlyMark,
                TradeTime = posTicketBonus.TradeTime,

                ShopName = consBonusHistory == null ? "" : consBonusHistory.ShopName,
                ReturnHistoryList = new List<ReturnBonusHistorySimpleModel>()
            };

            if (returnBonuList != null && returnBonuList.Count > 0)
            {
                returnBonuList.ForEach(t => itemData.ReturnHistoryList.Add(new ContractModel.ReturnBonusHistorySimpleModel()
                {
                    ReturnSerialNo = t.ReturnSerialNo,
                    ReturnTime = t.CreateTime,
                    ReturnAmount = t.ReturnAmount,
                    ComsumeBonus = t.ComsumeBonus,
                    RealBonus = t.RealBonus,
                    BonusAmountDifference = t.BonusAmountDifference,
                    Remarks = t.Remarks
                }));
            }

            res.Data = itemData;

            return res;
        }

        /// <summary>
        /// 获取客服台积分列表(指定审核人版，提供给猫管家)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetCsTicketBonusResponseForMG> GetCsTicketBonusListForMG(GetCsTicketBonusListRequestForMG request)
        {
            GetCsTicketBonusResponseForMG res = new GetCsTicketBonusResponseForMG();
            res.Data = new CsTicketBonusCModelForMG();
            res.Data.csTicketBonusModelForMG = new List<CsTicketBonusModelForMG>();
            if (request == null || request.MallID == 0 || request.ApproverID<=0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;//默认十条

            //分页数据单页获取最大量不超过20条
            if (request.PageSize > 20)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "单页获取最大量不超过20条";
                return res;
            }

            //分页游标
            long? id = request.PagingID > 0 ? request.PagingID: null;

            var list = await csTicketBonusRepo.GetListForMg(request.MallID, request.ApproverID, request.CardNo, request.Mobile, id, request.PageSize);
            if (list == null || list.Count == 0)
            {
                return res;
            }
            res.Data.PagingID = list[list.Count - 1].ID;

            foreach (var item in list)
            {
                res.Data.csTicketBonusModelForMG.Add(new CsTicketBonusModelForMG()
                {
                    ID = item.ID,
                    ShopID = item.ShopID.HasValue ? item.ShopID.Value : 0,
                    PayType = item.PayType,
                    ShopName = item.ShopName, 
                    Amount = item.Amount, 
                    CsTicketPhoto = item.CsTicketPhoto,
                    CsTicketPhotoList = item.CsTicketPhotoList,
                    Currency = item.Currency, 
                    ApprovedTime = item.ApprovedTime, 
                    CreateTime = item.CreateTime, 
                    UserID = item.UID, 
                    CardNo = item.CardNo,
                    Mobile = item.Mobile,
                    Bonus = item.Bonus,
                    TradeTime = item.TradeTime,
                });
            }

            return res;

        }

        /// <summary>
        ///  获取客服台积分详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetCsTicketBonusDetailResponseForMG> GetCsTicketBonusDetailForMG(GetCsTicketBonusDetailRequestForMG request)
        {
            GetCsTicketBonusDetailResponseForMG res = new GetCsTicketBonusDetailResponseForMG();
            res.Data = new CsTicketBonusModelForMG();
            if (request == null || request.ID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var item = await csTicketBonusRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID && x.ApproverID == request.ApproverID);
            if (item == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            var data = new CsTicketBonusModelForMG()
            {
                ID = item.ID,
                ShopID = item.ShopID.HasValue ? item.ShopID.Value : 0,
                PayType = item.PayType,
                ShopName = item.ShopName,
                Amount = item.Amount,
                CsTicketPhoto = item.CsTicketPhoto,
                CsTicketPhotoList = item.CsTicketPhotoList,
                Currency = item.Currency,
                ApprovedTime = item.ApprovedTime,
                CreateTime = item.CreateTime,
                UserID = item.UID,
                CardNo = item.CardNo,
                Mobile = item.Mobile,
                Bonus = item.Bonus,
                TradeTime = item.TradeTime,
            };

            res.Data = data;

            return res;
        }
    }
}
