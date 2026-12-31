using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Incentive.Business;
using Mc.Incentive.Entity;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.ExtraChance;
using Mc.Incentive.Service.Repository.Record;
using Mc.Incentive.Service.Repository.Relation;
using Mc.Incentive.Service.Repository.Rule;
using Mc.Incentive.Service.Repository.SP_Mall;
using Mc.Util;
using MongoDB.Repository;

namespace Mc.Incentive.Service.Rule
{
    using M = IncentiveInfoService;

    public sealed class IncentiveInfoService
    {
        public static M Instance => LazyInstance.Value;
        private static readonly Lazy<M> LazyInstance = new Lazy<M>(() => new M());

        private IncentiveInfoService()
        {
        }

        #region { 仓储实例化 }

        /// <summary>
        /// 标准版商户-异步仓储
        /// </summary>
        private static ShopRepositoryAsync _shopRepoAsync => RepositoryContainer.Resolve<ShopRepositoryAsync>();

        /// <summary>
        /// 满赠订单-异步仓储
        /// </summary>
        private static IncentiveOrderRepositoryAsync _orderRepoAsync => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();

        /// <summary>
        /// 消费单关系表-异步仓储
        /// </summary>
        private static ConsumeRelationRepositoryAsync _crRepoAsync => RepositoryContainer.Resolve<ConsumeRelationRepositoryAsync>();

        /// <summary>
        /// 满赠基础信息-异步仓储
        /// </summary>
        private static IncentiveBaseRuleRepositoryAsync _ibrRepoAsync => RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();

        /// <summary>
        /// 满赠详细规则-异步仓储
        /// </summary>
        private static IncentiveAdvancedRuleRepositoryAsync _iarRepoAsync => RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>();

        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private static ExtraChanceInfoRepositoryAsync _extraChanceInfoRepoAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// 商场
        /// </summary>
        private static MallRepository _mallRep => RepositoryContainer.Resolve<MallRepository>();

        #endregion

        #region { 满赠列表 }

        /// <summary>
        /// 满赠活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseListResponse> GetIncentiveBaseListAsync(GetIncentiveBaseListParam request)
        {
            var ibrList = await _ibrRepoAsync.GetPageListInShowTimeAsync(request);
            return await GetIncentiveBaseListAsync(ibrList, request);
        }

        /// <summary>
        /// 满赠活动列表
        /// </summary>
        /// <param name="ibrList"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        internal async Task<GetIncentiveBaseListResponse> GetIncentiveBaseListAsync(List<IncentiveBaseRule> ibrList, GetIncentiveBaseListParam request)
        {
            var response = new GetIncentiveBaseListResponse();
            if (ibrList == null || !ibrList.Any())
            {
                return await Task.FromResult(response);
            }

            var nowTime = DateTime.Now; // TODO: 是否可以移动到子方法中（需要考虑各项判断时间一致性问题）
            response.Data = ibrList.Select(x => ConvertAndFlagIsOver(x, nowTime)).ToList();

            return await Task.FromResult(response);
        }

        /// <summary>
        /// 将IncentiveBaseRule转换成GetIncentiveBaseListModel，并标记当前是否为已结束满赠
        /// </summary>
        /// <param name="item"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private GetIncentiveBaseListModel ConvertAndFlagIsOver(IncentiveBaseRule item, DateTime nowTime)
        {
            var data = ModelConverter.ConvertObject<IncentiveBaseRule, GetIncentiveBaseListModel>(item);
            data.IsOver = data.EnableEndTime < nowTime; //当前是否为已结束满赠
            return data;
        }

        #endregion

        #region { 获取满赠基本详情 }

        /// <summary>
        /// 获取满赠基本详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseInfoByIDResponse> GetIncentiveBaseInfoByIDAsync(GetIncentiveBaseInfoByIDParam request)
        {
            var response = new GetIncentiveBaseInfoByIDResponse();
            var ibrModel = await _ibrRepoAsync.GetByID(request.MallID, request.IBRID);
            if (ibrModel == null)
            {
                response.SetParamError();
                return response;
            }

            response.Data = ModelConverter.ConvertObject<IncentiveBaseRule, GetIncentiveBaseInfoByIDModel>(ibrModel);

            response.Data.JoinMallList = response.Data.JoinMallList?.OrderByDescending(x => x.ID == request.MallID).ToList() ?? new List<JoinMallEntity>();
            #region 参与商场/业态/商户处理

            switch (ibrModel.RuleLevel)
            {
                case Enum.RuleLevelType.Mall: //商场层（不做处理）
                    break;
                case Enum.RuleLevelType.YeTai: //业态层
                    // 商场名称赋值
                    if (response.Data?.JoinYeTaiList?.Count > 0)
                    {
                        foreach (var joinYeTai in response.Data.JoinYeTaiList)
                        {
                            joinYeTai.MallName = response.Data?.JoinMallList?.FirstOrDefault(x => x.ID == joinYeTai.MallID)?.Name ?? string.Empty;
                        }
                    }
                    break;
                case Enum.RuleLevelType.Shop: //商户层
                    var shopIDList = ibrModel.JoinShopList.Select(x => x.ID);
                    //获取其对应的所有业态信息
                    var shopCTypeList = await _shopRepoAsync.GetCTypeListByIDsAndNormal(shopIDList);
                    if (shopCTypeList == null || !shopCTypeList.Any())
                    {
                        break;
                    }

                    var shopCTypeDictionary = shopCTypeList.OrderByDescending(x => x.MallID == request.MallID)
                        .GroupBy(x => new { x.MallID, x.CommercialTypeName })
                        .ToDictionary(x => x.Key);
                    response.Data.JoinShopList = new List<JoinShopJoinYetaiEntity>();
                    foreach (var cTypeKey in shopCTypeDictionary.Keys)
                    {
                        var joinShopJoinYetaiModel = new JoinShopJoinYetaiEntity()
                        {
                            MallID = cTypeKey.MallID,
                            MallName = response.Data?.JoinMallList?.FirstOrDefault(x => x.ID == cTypeKey.MallID)?.Name ?? string.Empty,
                            YeTaiName = cTypeKey.CommercialTypeName,
                            ShopNameList = new List<string>()
                        };
                        var shopValues = shopCTypeDictionary[cTypeKey];
                        foreach (var shopItem in shopValues)
                        {
                            joinShopJoinYetaiModel.ShopNameList.Add(shopItem.Name);
                        }

                        response.Data.JoinShopList.Add(joinShopJoinYetaiModel);
                    }

                    break;
                case Enum.RuleLevelType.Street:
                    response.Data.JoinStreetList = new List<JoinStreetEntity>();
                    var blockList = (await _mallRep.GetAsync(x => x.ID == request.MallID))?.BlockList ?? new List<Mall.Entity.Block>();
                    foreach (var item in ibrModel.JoinStreetList)
                    {
                        foreach (var block in blockList)
                        {
                            if (block.ID == item.ID)
                            {
                                response.Data.JoinStreetList.Add(new JoinStreetEntity
                                {
                                    ID = item.ID,
                                    Name = block.Name
                                });
                                break;
                            }
                        }
                    }
                    break;
            }

            #endregion 参与商场/业态/商户处理

            return response;
        }

        #endregion

        #region {获取满足满赠活动条件的消费数据（聚合计算值）}

        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMeetConditionByIBRIDResponse> GetMeetConditionByIBRID(GetMeetConditionByIBRIDParam request)
        {
            GetMeetConditionByIBRIDResponse response = new GetMeetConditionByIBRIDResponse();
            //获取当前满赠基础主体
            var ibrModel = await _ibrRepoAsync.GetByID(request.MallID, request.IBRID);
            if (ibrModel == null)
            {
                response.SetParamError();
                return response;
            }

            //获取当前用户所有可用的消费记录（按照满赠基础规则完全剔除后的结果集）
            var cbhParam = new GetCBHListParam()
            {
                //MallID = request.MallID,
                MallIDList = ibrModel.JoinMallList.Select(x => x.ID).ToList(),
                UserID = request.UserID,
                IBRModel = ModelConverter.ConvertObject<IncentiveBaseRule, IncentiveBaseRuleEntity>(ibrModel)
            };
            var cbhList_Full = await GetCBHList(cbhParam);
            if (cbhList_Full == null || !cbhList_Full.Any())
            {
                response.SetDataIsNull("01");
                return response;
            }

            var cbhList = cbhList_Full.Where(x => x.CBHState == 1);
            if (cbhList == null || !cbhList.Any())
            {
                response.SetDataIsNull("02");
                return response;
            }

            //按照计算规则和计算方式聚合运算
            response.Data = await GetTotalByRule(ibrModel, cbhList);

            return response;
        }

        #endregion

        #region { GetTotalByRule }

        /// <summary>
        /// 传入指定消费小票集合，按照满赠基础规则获取对应的总消费（内部方法统计使用）
        /// </summary>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="cbhList">消费小票集合</param>
        /// <returns></returns>
        private async Task<GetMeetConditionByIBRIDModel> GetTotalByRule(IncentiveBaseRule ibrModel, IEnumerable<GetCBHListModel> cbhList)
        {
            GetMeetConditionByIBRIDModel meetModel = ModelConverter.ConvertObject<IncentiveBaseRule, GetMeetConditionByIBRIDModel>(ibrModel);

            #region 单笔消费

            if (ibrModel.IsSingleConsume) //单笔消费
            {
                meetModel.SmallTicketIDList = new List<long>();
                //注：单笔消费无需处理计算方式中的“按消费笔数”
                meetModel.ConsumeNumber = 1;
                //按消费金额
                if (ibrModel.IsConsumeQuota && ibrModel.IsConsumeMoney)
                {
                    var cbhAmount = cbhList.OrderByDescending(x => x.RealAmount).FirstOrDefault();
                    if (cbhAmount != null)
                    {
                        meetModel.ConsumeMoney = cbhAmount.RealAmount;
                        meetModel.SmallTicketIDList.Add(cbhAmount.ID);
                    }
                }

                //按消费积分
                if (ibrModel.IsConsumeQuota && ibrModel.IsConsumeScore)
                {
                    var cbhBonus = cbhList.OrderByDescending(x => x.RealBonus).FirstOrDefault();
                    if (cbhBonus != null)
                    {
                        meetModel.ConsumeScore = cbhBonus.RealBonus;
                        meetModel.SmallTicketIDList.Add(cbhBonus.ID);
                    }
                }
            }

            #endregion

            #region 每日累计消费

            if (ibrModel.IsEverydayHeapConsume) //每日累计消费
            {
                //按照每日的日期聚合，取某一天的最高值（金额/积分/笔数 由计算方式决定）
                var cbh_Dic = cbhList.GroupBy(x => x.TradeTime.Date).ToDictionary(x => x.Key);
                //按消费额度
                if (ibrModel.IsConsumeQuota)
                {
                    //按消费金额
                    if (ibrModel.IsConsumeMoney)
                    {
                        foreach (var cbhListBydic in cbh_Dic.Values)
                        {
                            var sumAmount = cbhListBydic.Sum(x => x.RealAmount);
                            if (sumAmount > meetModel.ConsumeMoney)
                            {
                                meetModel.ConsumeMoney = sumAmount;
                                meetModel.SmallTicketIDList = cbhListBydic.Select(x => x.ID).ToList();
                            }
                        }
                    }

                    //按消费积分
                    if (ibrModel.IsConsumeScore)
                    {
                        foreach (var cbhListBydic in cbh_Dic.Values)
                        {
                            var sumBonus = cbhListBydic.Sum(x => x.RealBonus);
                            if (sumBonus > meetModel.ConsumeScore)
                            {
                                meetModel.ConsumeScore = sumBonus;
                                meetModel.SmallTicketIDList = cbhListBydic.Select(x => x.ID).ToList();
                            }
                        }
                    }
                }

                //按消费笔数
                if (ibrModel.IsConsumeNumber)
                {
                    foreach (var cbhListBydic in cbh_Dic.Values)
                    {
                        var sumCount = cbhListBydic.Count();
                        if (sumCount > meetModel.ConsumeNumber)
                        {
                            meetModel.ConsumeNumber = sumCount;
                            meetModel.SmallTicketIDList = cbhListBydic.Select(x => x.ID).ToList();
                        }
                    }
                }
            }

            #endregion

            #region 活动期间累计消费

            if (ibrModel.IsActivityHeapConsume) //活动期间累计消费
            {
                //按消费额度
                if (ibrModel.IsConsumeQuota)
                {
                    //按消费金额
                    if (ibrModel.IsConsumeMoney)
                    {
                        meetModel.ConsumeMoney = cbhList.Sum(x => x.RealAmount);
                    }

                    //按消费积分
                    if (ibrModel.IsConsumeScore)
                    {
                        meetModel.ConsumeScore = cbhList.Sum(x => x.RealBonus);
                    }
                }

                //按消费笔数
                if (ibrModel.IsConsumeNumber)
                {
                    meetModel.ConsumeNumber = cbhList.Count();
                }

                meetModel.SmallTicketIDList = cbhList.Select(x => x.ID).ToList();
            }

            #endregion

            #region 是否存在仅限当日消费的活动规则

            //获取当前满赠对应的所有活动规则
            var iarList = await _iarRepoAsync.GetListByIBRID(ibrModel.ID);
            if (iarList == null || !iarList.Any())
            {
                return meetModel;
            }

            var specifiedIARList = iarList.Where(x => x.JoinActivityTicket == Enum.JoinActivityTicket.Ticket_CurrentDay).ToList();

            meetModel.HasCurrentDayLimitAdvenceRule = specifiedIARList.Count > 0;

            #endregion

            #region 结果集处理
            //多余小数位数处理
            meetModel.ConsumeMoney = Math.Round(meetModel.ConsumeMoney, 2);
            meetModel.ConsumeScore = Math.Round(meetModel.ConsumeScore, 2);
            #endregion

            return meetModel;
        }

        #endregion

        #region { 小票消费记录相关 }

        /// <summary>
        /// 获取该用户所有可以使用的小票消费记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        internal async Task<List<GetCBHListModel>> GetCBHList(GetCBHListParam request)
        {
            List<GetCBHListModel> cbhModelList = null;
            //当前时间
            var nowTime = DateTime.Now;

            //获取当前用户已经参加过该满赠的所有线上小票ID
            List<long> stuIDs = await GetUseIDsForRule(request);

            #region 获取当前用户可能使用的所有小票（多步剔除）

            #region 小票数据源获取
            var cbhList = await GetRawCBHList(request);
            if (cbhList == null || !cbhList.Any())
            {
                return null;
            }
            #endregion

            #region 1. 标识已经使用过的小票

            #region 1.1 标识已经在线上使用过的小票
            cbhModelList = MarkForRule(stuIDs, cbhList);
            #endregion

            #region 1.2.1 获取已经在线下使用过的小票
            var tradeIDs = cbhModelList.Select(x => x.TradeID);
            IEnumerable<string> tradeIDs_In = null;
            var crList = await _crRepoAsync.GetListByTradeIDs(request.MallIDList, tradeIDs);
            if (crList != null && crList.Count > 0)
            {
                tradeIDs_In = crList.Select(x => x.TradeID);
            }
            #endregion

            #endregion

            //标识所有不可用情况
            await MarkAll(request, cbhModelList, tradeIDs_In);

            #endregion

            return cbhModelList;
        }

        /// <summary>
        /// 标识所有不可用情况
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cbhModelList"></param>
        /// <param name="tradeIDs_In"></param>
        /// <returns></returns>
        private async Task MarkAll(GetCBHListParam request, List<GetCBHListModel> cbhModelList, IEnumerable<string> tradeIDs_In)
        {
            var shopIDs = cbhModelList.Select(x => x.ShopID);
            var shopList = await _shopRepoAsync.GetCTypeListByIDs(shopIDs);
            var shop_Dic = shopList.ToDictionary(x => x.ID);
            foreach (var cbhModel in cbhModelList)
            {
                #region 1.2.2 标识已经在线下使用过的小票
                if (tradeIDs_In != null)
                {
                    if (tradeIDs_In.Contains(cbhModel.TradeID))
                    {
                        cbhModel.CBHState = 2;
                    }
                }
                #endregion

                //已参与的不在此处再次处理
                if (cbhModel.CBHState == 2)
                {
                    continue;
                }

                #region 小票商户信息验证

                if (!shop_Dic.ContainsKey(cbhModel.ShopID))
                {
                    //商户信息异常
                    cbhModel.CBHState = 4;
                    continue;
                }

                var shop = shop_Dic[cbhModel.ShopID];
                cbhModel.ShopName = shop.Name;
                cbhModel.CommercialTypeName = shop.CommercialTypeName;

                #endregion

                #region 2. 标识不在具体参与时段的小票（每日参与时段规则）

                if (request.IBRModel.IsSetDPTList)
                {
                    var result = false;
                    var tradeOfDay = cbhModel.TradeTime.TimeOfDay;
                    foreach (var dpt in request.IBRModel.DPTList)
                    {
                        if (tradeOfDay >= dpt.TimeBegin && tradeOfDay <= dpt.TimeEnd)
                        {
                            result = true;
                            break;
                        }
                    }

                    if (!result)
                    {
                        cbhModel.CBHState = 3;
                        continue;
                    }
                }

                #endregion

                #region 3. 标识不在具体参与时段的小票（星期规则）

                if (request.IBRModel.WeekList != null && request.IBRModel.WeekList.Any())
                {
                    var cbh_weekInt = CommonBusiness.GetDayOfWeek(cbhModel.TradeTime.DayOfWeek);
                    var weekInt = request.IBRModel.WeekList.FirstOrDefault(x => x == cbh_weekInt);
                    if (weekInt == 0)
                    {
                        cbhModel.CBHState = 3;
                        continue;
                    }
                }

                #endregion

                #region 4. 标识不在指定 商户 下的小票

                if (request.IBRModel.RuleLevel == Enum.RuleLevelType.Shop)
                {
                    var cbh_shop = request.IBRModel.JoinShopList.FirstOrDefault(x => x.ID == cbhModel.ShopID);
                    if (cbh_shop == null)
                    {
                        cbhModel.CBHState = 3;
                        continue;
                    }
                }

                #endregion

                #region 5. 标识不在指定 业态 下的小票

                if (request.IBRModel.RuleLevel == Enum.RuleLevelType.YeTai)
                {
                    var cbh_yetai = request.IBRModel.JoinYeTaiList.FirstOrDefault(x => x.ID == cbhModel.CommercialTypeID);
                    if (cbh_yetai == null)
                    {
                        cbhModel.CBHState = 3;
                        continue;
                    }
                }

                #endregion

                #region 6.标识不在指定街区下得小票
                if (request.IBRModel.RuleLevel == Enum.RuleLevelType.Street)
                {
                    //获取商户下的街区
                    if (shop_Dic.ContainsKey(cbhModel.ShopID))
                    {
                        cbhModel.BlockID = shop_Dic[cbhModel.ShopID].BlockID;
                    }
                    var cbh_street = request.IBRModel.JoinStreetList?.FirstOrDefault(x => x.ID == cbhModel.BlockID);
                    if (cbh_street == null)
                    {
                        cbhModel.CBHState = 3;
                        continue;
                    }
                }
                #endregion

                #region 7. 标识不满足满赠要求的小票
                bool checkSingleConsumeQuotaResult = CheckSingleConsumeQuota(request, cbhModel);
                if (!checkSingleConsumeQuotaResult) { continue; }
                #endregion

                #region 7. 参与活动小票判断是否满足[活动期间小票|当日小票]

                //当日小票时，仅可控选择当日小票
                if (request.IARModel != null && request.IARModel.JoinActivityTicket == Enum.JoinActivityTicket.Ticket_CurrentDay)
                {
                    var datenow = System.DateTime.Now.ToLongDateString();
                    var datecompare = cbhModel.TradeTime.ToLongDateString();
                    if (datenow != datecompare)
                    {
                        cbhModel.CBHState = 3;
                    }
                }

                #endregion
            }
        }

        /// <summary>
        /// 1.1 标识已经在线上使用过的小票
        /// </summary>
        /// <param name="stuIDs"></param>
        /// <param name="cbhList"></param>
        /// <returns></returns>
        private static List<GetCBHListModel> MarkForRule(List<long> stuIDs, List<ConsBonusHistoryEntity> cbhList)
        {
            var cbh_big_dic = cbhList.ToDictionary(x => x.ID, x => ModelConverter.ConvertObject<ConsBonusHistoryEntity, GetCBHListModel>(x));
            if (stuIDs != null)
            {
                var cbhIDs_except = cbh_big_dic.Keys.Intersect(stuIDs);
                if (cbhIDs_except != null && cbhIDs_except.Any())
                {
                    foreach (var cbhID in cbhIDs_except)
                    {
                        cbh_big_dic[cbhID].CBHState = 2;
                    }
                }
            }

            return cbh_big_dic.Values.ToList();
        }

        /// <summary>
        /// 获取当前用户已经参加过该满赠的所有线上小票ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<long>> GetUseIDsForRule(GetCBHListParam request)
        {
            //获取使用消费小票的订单
            List<IncentiveOrder> orderSTUList = await GetOrderStuList(request);

            List<long> stuIDs = null;
            if (orderSTUList != null && orderSTUList.Any())
            {
                stuIDs = new List<long>();
                foreach (var item in orderSTUList)
                {
                    stuIDs.AddRange(item.SmallTicketList.Select(x => x.InnerID));
                }
            }

            return stuIDs;
        }

        /// <summary>
        /// 获取使用消费小票的订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<IncentiveOrder>> GetOrderStuList(GetCBHListParam request)
        {
            //获取活动配置
            IncentiveConfig config = await ConfigService.GetInstance.GetConfigByMall(request.IBRModel.MallID);

            List<IncentiveOrder> orderSTUList;
            //集团层走老玩法（不受叠加开关限制）、或者支持叠加
            if (request.IBRModel.LevelType == Enum.LevelType.Group || !config.CantStackConsume)
            {
                orderSTUList = await _orderRepoAsync.GetSTUseListByMallAndIBR(request.UserID, request.MallIDList, request.IBRModel.ID);
            }
            else
            {
                orderSTUList = await _orderRepoAsync.GetSTUseListByUser(request.UserID);
            }

            return orderSTUList;
        }

        #region 获取原始小票记录集合
        /// <summary>
        /// 获取原始小票记录集合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        private async Task<List<ConsBonusHistoryEntity>> GetRawCBHList(GetCBHListParam request)
        {
            var cbhList = new List<ConsBonusHistoryEntity>();
            if (request.ConsBonusHistoryList == null || !request.ConsBonusHistoryList.Any())
            {
                var getGroupConsumeBonusModelRequest = new GetGroupConsumeBonusModelRequest()
                {
                    MallIDList = request.MallIDList,
                    UserID = request.UserID,
                    ConsumeStartTime = request.IBRModel.EnableBeginTime,
                    ConsumeEndTime = request.IBRModel.EnableEndTime
                };

                var cbhList_Client = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGroupConsumeBonusListAsync(getGroupConsumeBonusModelRequest);
                if (cbhList_Client.Code == (int)ServiceCode.Success && cbhList_Client.Data != null)
                {
                    var cbhList_Model = cbhList_Client.Data.ConsBonusDetailList.Where(x => x.RealAmount > 0 && x.ShopID.HasValue && x.CommercialTypeID.HasValue && x.ConsRefundType == ClientUser.Enum.ConsRefundType.UnRefund);
                    cbhList = cbhList_Model.Select(x => ModelConverter.ConvertObject<ConsumeBonusDetail, ConsBonusHistoryEntity>(x)).ToList();
                }
            }
            else
            {
                cbhList = request.ConsBonusHistoryList;
            }

            return cbhList;
        }
        #endregion

        #region 如果要求是单笔消费且需要判断是否满赠，则标识是否满足
        /// <summary>
        /// 如果要求是单笔消费且需要判断是否满赠，则标识是否满足
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="cbhModel">当前小票实体对象</param>
        /// <returns></returns>
        private bool CheckSingleConsumeQuota(GetCBHListParam request, GetCBHListModel cbhModel)
        {
            if (request.IARModel == null) { return true; }

            #region 单笔消费的消费额度 判断（下限判断）
            if (request.IBRModel.IsSingleConsume && request.IBRModel.IsConsumeQuota)
            {
                if (request.IBRModel.IsConsumeMoney)
                {
                    //小票消费金额不能小于要求的最小金额
                    if (cbhModel.RealAmount < request.IARModel.ConsumeMoney)
                    {
                        cbhModel.CBHState = 3;
                        return false;
                    }
                }

                if (request.IBRModel.IsConsumeScore)
                {
                    //小票消费积分不能小于要求的最小积分
                    if (cbhModel.RealBonus < request.IARModel.ConsumeScore)
                    {
                        cbhModel.CBHState = 3;
                        return false;
                    }
                }
            }
            #endregion

            #region 消费额度判断（上限判断）
            if (request.IBRModel.IsConsumeQuota)
            {
                if (request.IBRModel.IsConsumeMoney)
                {
                    //小票消费金额不能大于要求的最大金额（前提是配置了最大金额要求）
                    if (request.IARModel.ConsumeMoneyMax > 0 && cbhModel.RealAmount > request.IARModel.ConsumeMoneyMax)
                    {
                        cbhModel.CBHState = 3;
                        return false;
                    }
                }

                if (request.IBRModel.IsConsumeScore)
                {
                    //小票消费积分不能大于要求的最大积分（前提是配置了最大积分要求）
                    if (request.IARModel.ConsumeScoreMax > 0 && cbhModel.RealBonus > request.IARModel.ConsumeScoreMax)
                    {
                        cbhModel.CBHState = 3;
                        return false;
                    }
                }
            }
            #endregion

            return true;
        }
        #endregion

        #endregion

        #region { 获取该满赠对应的活动规则列表 }

        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARListByIBRIDListResponse> GetIARListByIBRID(GetIARListByIBRIDParam request)
        {
            GetIARListByIBRIDListResponse response = new GetIARListByIBRIDListResponse();

            #region 获取满赠相关规则信息

            //获取当前满赠基础主体
            var ibrModel = await _ibrRepoAsync.GetByID(request.MallID, request.IBRID);
            if (ibrModel == null)
            {
                response.SetParamError();
                return response;
            }

            //获取当前满赠对应的所有活动规则
            var iarList = await _iarRepoAsync.GetListByIBRID(request.IBRID);
            if (iarList == null || !iarList.Any())
            {
                return response;
            }

            #endregion

            #region 按照规则排序并分页
            //按照规则排序并分页的数据集合
            List<IncentiveAdvancedRule> iarList_page = IARListPageForDetail(request, ibrModel, iarList);
            #endregion

            //获取子规则对应的券模板集合
            List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel> ruleModelList = await GetRuleModelList(iarList_page);


            #region 结果集赋值

            response.Data = iarList_page.Select(x => ModelConverter.ConvertObject<IncentiveAdvancedRule, GetIARListByIBRIDModel>(x)).ToList();
            var nowTime = DateTime.Now;
            foreach (var data in response.Data)
            {
                data.NowTime = nowTime;

                #region 满赠基础规则设置赋值

                data.IsActivityHeapConsume = ibrModel.IsActivityHeapConsume;
                data.IsEverydayHeapConsume = ibrModel.IsEverydayHeapConsume;
                data.IsSingleConsume = ibrModel.IsSingleConsume;
                data.WeekList = ibrModel.WeekList;
                data.IsSetDPTList = ibrModel.IsSetDPTList;
                data.DPTList = ibrModel.DPTList.Select(ModelConverter.ConvertObject<DailyPartTime, DailyPartTimeEntity>).ToList();
                data.IsConsumeQuota = ibrModel.IsConsumeQuota;
                data.IsConsumeMoney = ibrModel.IsConsumeMoney;
                data.IsConsumeScore = ibrModel.IsConsumeScore;
                data.IsConsumeNumber = ibrModel.IsConsumeNumber;
                data.EnableBeginTime = ibrModel.EnableBeginTime;
                data.EnableEndTime = ibrModel.EnableEndTime;

                #endregion

                #region 星期和每日使用时段赋值

                data.WeekDesc = CommonBusiness.GetWeekString(data.WeekList);
                if (data.IsSetDPTList)
                {
                    data.DPTDesc = CommonBusiness.GetDPTString(ibrModel.DPTList);
                }

                #endregion

                #region 会员卡等级限制的中文描述

                //有会员卡等级限制
                if (data.JoinCardTypeList != null && data.JoinCardTypeList.Any())
                {
                    if (data.IsAllCardType)
                    {
                        data.JoinCardTypeDesc = "全部会员均可参与";
                    }
                    else
                    {
                        var joinCardNameList = data.JoinCardTypeList.Select(x => x.Name);
                        data.JoinCardTypeDesc = "仅限" + string.Join("、", joinCardNameList);
                    }
                }

                #endregion

                #region 参与活动小票的中文描述

                if (data.JoinActivityTicket == Enum.JoinActivityTicket.Ticket_CurrentDay)
                {
                    data.JoinActivityTicketDes = "仅限当日消费";
                }

                #endregion

                #region 满赠子规则剩余额外参与机会赋值

                if (ibrModel.IsExtraChance)
                {
                    data.StoreOverExtraChanceCount = await ExtraChanceService.GetInstance.GetExtraChanceCountByIARID(ibrModel.GroupID, request.MallID, request.UserID, request.IBRID, data.ID);
                }

                #endregion

                #region 如果赠品是券，则实时获取券名称赋值
                if (data.JoinCouponList != null && data.JoinCouponList.Count > 0)
                {
                    foreach (var joinCoupon in data.JoinCouponList)
                    {
                        var ruleModel = ruleModelList.FirstOrDefault(x => x.RuleID == joinCoupon.CVRID);
                        if (ruleModel != null)
                        {
                            joinCoupon.Name = ruleModel.Name;
                        }
                    }
                }
                #endregion

                //是否还有库存
                if (data.StoreOverJoinCount <= 0 && data.StoreOverExtraChanceCount <= 0)
                {
                    data.OutOfStock = true;
                }
            }

            #endregion

            return response;
        }

        /// <summary>
        /// 获取一批子规则对应的券模板信息
        /// </summary>
        /// <param name="iarList_page"></param>
        /// <returns></returns>
        private static async Task<List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel>> GetRuleModelList(List<IncentiveAdvancedRule> iarList_page)
        {
            List<long> ruleIDList = new List<long>();
            foreach (var iar in iarList_page)
            {
                if (iar.JoinCouponList != null && iar.JoinCouponList.Count > 0)
                {
                    ruleIDList.AddRange(iar.JoinCouponList.Select(x => x.CVRID));
                }
            }
            List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel> ruleModelList = new List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel>();
            if (ruleIDList.Count > 0)
            {
                var getRuleListRequest = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsParam()
                {
                    RuleIDs = ruleIDList
                };
                var getRuleListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleListByIDsAsync(getRuleListRequest);
                if (getRuleListResponse.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel>();
                }
                if (getRuleListResponse.Data == null)
                {
                    return new List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel>();
                }

                return getRuleListResponse.Data;
            }

            return new List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsModel>();
        }

        #region 满赠活动对应的高级规则列表排序分页
        /// <summary>
        /// 满赠活动对应的高级规则列表排序分页
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="ibrModel">满赠基础规则</param>
        /// <param name="iarList">满赠高级规则</param>
        /// <returns></returns>
        private List<IncentiveAdvancedRule> IARListPageForDetail(GetIARListByIBRIDParam request, IncentiveBaseRule ibrModel
            , List<IncentiveAdvancedRule> iarList)
        {
            #region 获取分页的跳转数量

            var skipCount = (request.PageIndex - 1) * request.PageSize;
            if (skipCount > iarList.Count())
            {
                skipCount = iarList.Count();
            }

            #endregion

            //按照规则排序并分页的数据集合
            List<IncentiveAdvancedRule> iarList_page = null;
            if (request.UserID > 0 && !ibrModel.UseRank) //已登陆且不需要按照权重排序（智能排序）
            {
                //符合要求的排序集合
                IEnumerable<IncentiveAdvancedRule> iarList_Sort = null;
                //注：按照当前满足活动条件的消费来排序分页

                #region 按消费笔数

                if (ibrModel.IsConsumeNumber)
                {
                    iarList_Sort = iarList.Where(x => x.ConsumeNumber <= request.ConsumeNumber).OrderByDescending(x => x.ConsumeNumber);
                }

                #endregion

                #region 按消费额度排序

                if (ibrModel.IsConsumeQuota)
                {
                    #region 按消费金额

                    if (ibrModel.IsConsumeMoney)
                    {
                        if (iarList_Sort != null)
                        {
                            iarList_Sort = iarList_Sort.Where(x => x.ConsumeMoney <= request.ConsumeMoney).OrderByDescending(x => x.ConsumeMoney);
                        }
                        else
                        {
                            iarList_Sort = iarList.Where(x => x.ConsumeMoney <= request.ConsumeMoney).OrderByDescending(x => x.ConsumeMoney);
                        }
                    }

                    #endregion

                    #region 按消费积分

                    if (ibrModel.IsConsumeScore)
                    {
                        if (iarList_Sort != null)
                        {
                            iarList_Sort = iarList_Sort.Where(x => x.ConsumeScore <= request.ConsumeScore).OrderByDescending(x => x.ConsumeScore);
                        }
                        else
                        {
                            iarList_Sort = iarList.Where(x => x.ConsumeScore <= request.ConsumeScore).OrderByDescending(x => x.ConsumeScore);
                        }
                    }

                    #endregion
                }

                #endregion

                if (iarList_Sort != null && iarList_Sort.Any())
                {
                    //余下不符合要求的按照默认排序（添加顺序）
                    var iarList_Sort_Except = iarList.Except(iarList_Sort);
                    if (iarList_Sort_Except == null || !iarList_Sort_Except.Any())
                    {
                        iarList_page = iarList_Sort.ToList();
                    }
                    else
                    {
                        iarList_page = new List<IncentiveAdvancedRule>();
                        iarList_page.AddRange(iarList_Sort);
                        iarList_page.AddRange(iarList_Sort_Except);
                    }
                }
                else
                {
                    iarList_page = iarList;
                }

                iarList_page = iarList_page.Skip(skipCount).Take(request.PageSize).ToList();
            }
            else //未登陆（按照后台配置权重排序）
            {
                iarList_page = iarList.Skip(skipCount).Take(request.PageSize).ToList();
            }

            return iarList_page;
        }
        #endregion

        #endregion
    }
}