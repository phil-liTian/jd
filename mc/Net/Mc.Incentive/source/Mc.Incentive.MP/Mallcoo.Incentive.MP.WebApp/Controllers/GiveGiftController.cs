using Mallcoo.PMS.Client;
using Mc.CouponCenter.Enum;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.Service;
using Mc.Incentive.MP.WebSite.Core;
using Mc.Incentive.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Incentive.MP.WebSite.Controllers
{
    /// <summary>
    /// 复制满赠
    /// </summary>
    public class GiveGiftController : BaseController
    {
        #region Service

        /// <summary>
        /// 查询商场货商家数据
        /// </summary>
        private static MallOrShopService msSer = new MallOrShopService();

        /// <summary>
        /// 满赠基础规则
        /// </summary>
        private static IncentiveBaseRuleService baseRuleSer = new IncentiveBaseRuleService();

        /// <summary>
        /// 高级规则
        /// </summary>
        private static IncentiveAdvancedRuleService incentiveSer = new IncentiveAdvancedRuleService();

        #endregion 

        /// <summary>
        /// 复制跳转
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="baseId">基础规则ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.Incentive_Edit)]
        [CheckMaint("YYSCIncentive")]
        public async Task<ActionResult> Edit(long mallID, long baseId)
        {
            var baseRule = await baseRuleSer.GetByID(id: baseId);

            #region 通过基础规则ID查询展示数据
            CopyIncentiveModel model = new CopyIncentiveModel();
            if (baseRule == null)
            {
                //跳转到错误页面
                return View("~/Views/Err/Index.cshtml");
            }
            model.BaseRule = baseRule;
            if (baseRule.RuleLevel == Enum.RuleLevelType.YeTai)
            {
                //已选择的业态数据
                model.ChoiceJoinYeTaiList = JsonConvert.SerializeObject(new { data = baseRule.JoinYeTaiList });
            }
            else if (baseRule.RuleLevel == Enum.RuleLevelType.Shop)
            {
                //已选择的商家
                model.ChoiceJoinShopList = JsonConvert.SerializeObject(new { data = baseRule.JoinShopList });
            }
            else if (baseRule.RuleLevel == Enum.RuleLevelType.Street)
            {
                //已选择的街区
                model.ChoiceJoinSheetList = JsonConvert.SerializeObject(new { data = baseRule.JoinStreetList });
            }

            #endregion

            #region 查询会员信息

            var memberCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = MallID
            });
            if (memberCard.Code == 1)
            {
                model.MemberCardList = memberCard.Data;
            }

            #endregion

            #region 查询商家以及业态信息
            var ShopList = await msSer.GetShopVerificationData(mallID);
            if (ShopList != null && ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null && ShopList.Item4 != null)
            {
                model.JoinJsonList = JsonConvert.SerializeObject(new { data = ShopList.Item1, data2 = ShopList.Item2, data3 = ShopList.Item3, HaveCustCommercial = Convert.ToBoolean(ShopList.Item4) });
            }
            #endregion

            ViewBag.CopyIncentiveData = model;

            return View();
        }


        #region 查询规则内容
        /// <summary>
        /// 查询规则内容
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="baseId">基础规则ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRuleList(long mallID, long baseId)
        {
            //查询高级规则列表信息
            var seniorList = new List<IncentiveAdvancedRule>();
            var baseInceList = await incentiveSer.GetList_Async(mallID: mallID, ibrId: baseId);
            if (baseInceList != null && baseInceList.Count > 0)
            {
                #region 拼接返回值
                IncentiveAdvancedRule incentiveRule;
                foreach (var item in baseInceList)
                {
                    incentiveRule = new IncentiveAdvancedRule();
                    incentiveRule.ID = item.ID;
                    incentiveRule.ConsumeMoney = item.ConsumeMoney;
                    incentiveRule.ConsumeMoneyMax = item.ConsumeMoneyMax;
                    incentiveRule.ConsumeScore = item.ConsumeScore;
                    incentiveRule.ConsumeScoreMax = item.ConsumeScoreMax;
                    incentiveRule.ConsumeNumber = item.ConsumeNumber;
                    incentiveRule.ConsumeNumberMax = item.ConsumeNumberMax;
                    incentiveRule.IsAllCardType = item.IsAllCardType;
                    incentiveRule.IsSendCoupon = item.IsSendCoupon;
                    incentiveRule.IsSendLottery = item.IsSendLottery;
                    incentiveRule.IsSendScore = item.IsSendScore;
                    incentiveRule.IsSubtractScore = item.IsSubtractScore;
                    incentiveRule.JoinCardTypeList = item.JoinCardTypeList;
                    incentiveRule.JoinCount = item.JoinCount;
                    incentiveRule.HideJoinCount = item.HideJoinCount;
                    incentiveRule.JoinCountLimit = item.JoinCountLimit;
                    incentiveRule.JoinLimitCount = item.JoinLimitCount;
                    incentiveRule.MallID = item.MallID;
                    incentiveRule.Name = item.Name;
                    incentiveRule.JoinActivityTicket = item.JoinActivityTicket;
                    incentiveRule.ReceiveLimit = item.ReceiveLimit;
                    incentiveRule.ReceiveLimitCount = item.ReceiveLimitCount;
                    incentiveRule.SendScore = item.SendScore;
                    incentiveRule.State = item.State;
                    incentiveRule.SubtractScore = item.SubtractScore;
                    incentiveRule.Rank = item.Rank;
                    seniorList.Add(incentiveRule);
                }
                #endregion
            }
            var list = await incentiveSer.GetCopyRuleContentList(mallID: mallID, ibrId: baseId);
            if (list.Count > 0)
            {
                return Json(new { success = true, data = list, seniorData = seniorList });
            }
            else
            {
                return Json(new { success = false });
            }
        }

        /// <summary>
        /// 返回数据[]
        /// </summary>
        /// <returns></returns>
        public async Task<EditIncentiveModel> ReturnData(List<IncentiveAdvancedRule> advanceRuleList)
        {
            var editIncentiveModel = new EditIncentiveModel();



            return editIncentiveModel;
        }

        #endregion

        #region 保存数据

        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> SeniorPostEdit(IncentiveBaseRule entity, List<IncentiveAdvancedRule> ruleEnList)
        {
            if (ruleEnList == null || ruleEnList.Count < 1)
            {
                return Json(new { success = false, mess = "规则内容不能为空!" });
            }

            if (!entity.IsGroup() && !entity.JoinMallList.Any())
            {
                var mallInfo = await MallService.GetInstance.GetLookupByIDAsync(entity.MallID);
                entity.JoinMallList = new List<Mc.Incentive.Entity.JoinMall>
                {
                    new Mc.Incentive.Entity.JoinMall
                    {
                        ID = entity.MallID,
                        Name = mallInfo?.Name,
                        Logo = mallInfo?.Logo
                    }
                };
            }

            entity.CreateID = entity.UpdateID = Identity.CMSUser.ID;
            entity.CreateName = entity.UpdateName = Identity.CMSUser.Name;
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
            entity.State = Enum.StateType.Normal;

            //复制剔除掉状态异常的商户
            entity.JoinShopList = await msSer.JoinShopStatusNormal(entity.JoinShopList);

            //先保存基础数据
            await baseRuleSer.Insert_Async(entity: entity);
            //然后保存高级规则数据
            var tupleItem = ChangeAdvanceRule(entity: entity, advanceRuleList: ruleEnList);
            if (!tupleItem.Item1)
            {
                await baseRuleSer.DelBaseRule(id: entity.ID);
                return Json(new { success = false, mess = tupleItem.Item2 });
            }
            var advanceRuleList = tupleItem.Item3;
            await incentiveSer.InsertBatch_Async(entitys: advanceRuleList);

            #region 找到所有需要发券的高级规则 然后投放数据 
            var advanceList = advanceRuleList.FindAll(x => x.IsSendCoupon == true);
            if (advanceList != null && advanceList.Count > 0)
            {
                var putParam = PutInCouponParam(entity: entity, ruleEnList: advanceList);
                if (putParam.AddPutInCoupon.Count > 0)
                {
                    //调用接口投放数据
                    var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param: putParam);
                    if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        //找到券数据并且修改投放ID
                        var resultData = result.Data;
                        foreach (var advanceRuleEn in advanceList)
                        {
                            foreach (var coupon in advanceRuleEn.JoinCouponList)
                            {
                                var key = advanceRuleEn.ID + coupon.GUID;
                                var returnPutEn = resultData.ItemResult[key];
                                if (returnPutEn != null)
                                {
                                    coupon.PICMID = returnPutEn.PutInID;
                                }
                            }
                            //修改数据
                            await incentiveSer.ModifyByID(id: advanceRuleEn.ID, couponList: advanceRuleEn.JoinCouponList);
                        }

                    }
                    else
                    {
                        //失败 删除新增的数据
                        await incentiveSer.DelSenior(mallId: entity.MallID, ruleId: entity.ID);
                        await baseRuleSer.DelBaseRule(id: entity.ID);
                        return Json(new { success = false, mess = result.Message });
                    }
                }
            }
            #endregion
            return Json(new { success = true, mess = "保存成功" });
        }

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="entity">基础规则</param>
        /// <param name="advanceRuleList">高级规则</param>
        /// <returns></returns>
        private Tuple<bool, string, List<IncentiveAdvancedRule>> ChangeAdvanceRule(IncentiveBaseRule entity, List<IncentiveAdvancedRule> advanceRuleList)
        {
            bool isPass = true;
            string mess = string.Empty;
            var list = new List<IncentiveAdvancedRule>();
            IncentiveAdvancedRule ruleEn;
            foreach (var item in advanceRuleList)
            {
                ruleEn = new IncentiveAdvancedRule();
                ruleEn.ConsumeMoney = item.ConsumeMoney;
                ruleEn.ConsumeMoneyMax = item.ConsumeMoneyMax;
                ruleEn.ConsumeScore = item.ConsumeScore;
                ruleEn.ConsumeScoreMax = item.ConsumeScoreMax;
                ruleEn.ConsumeNumber = item.ConsumeNumber;
                ruleEn.ConsumeNumberMax = item.ConsumeNumberMax;
                ruleEn.CreateID = ruleEn.UpdateID = Identity.CMSUser.ID;
                ruleEn.CreateName = ruleEn.UpdateName = Identity.CMSUser.Name;
                ruleEn.CreateTime = ruleEn.UpdateTime = DateTime.Now;
                ruleEn.IBRID = entity.ID;
                ruleEn.IsAllCardType = item.IsAllCardType;
                ruleEn.IsSendCoupon = item.IsSendCoupon;
                ruleEn.IsSendLottery = item.IsSendLottery;
                ruleEn.IsSendScore = item.IsSendScore;
                ruleEn.IsSubtractScore = item.IsSubtractScore;
                ruleEn.JoinCardTypeList = item.JoinCardTypeList;
                ruleEn.JoinCount = item.JoinCount;
                ruleEn.JoinCountLimit = item.JoinCountLimit;
                ruleEn.HideJoinCount = item.HideJoinCount;
                if (item.IsSendCoupon)
                {
                    foreach (var joinCoupon in item.JoinCouponList)
                    {
                        joinCoupon.GUID = Mc.Util.GUDIHelper.GetBy16();
                    }
                }
                ruleEn.JoinCouponList = item.JoinCouponList;
                ruleEn.JoinLimitCount = item.JoinLimitCount;
                ruleEn.JoinLotteryList = item.JoinLotteryList;
                ruleEn.MallID = item.MallID;
                ruleEn.GroupID = entity.GroupID;
                ruleEn.Name = item.Name;
                ruleEn.JoinActivityTicket = item.JoinActivityTicket == Enum.JoinActivityTicket.None ? Enum.JoinActivityTicket.Ticket_ActivityPeriod : item.JoinActivityTicket;
                ruleEn.ReceiveLimit = item.ReceiveLimit;
                ruleEn.ReceiveLimitCount = item.ReceiveLimitCount;
                ruleEn.SendScore = item.SendScore;
                ruleEn.State = Enum.StateType.Normal;
                ruleEn.StoreOverJoinCount = item.JoinCount;
                ruleEn.SubtractScore = item.SubtractScore;
                ruleEn.Rank = item.Rank;
                #region 消费额度/消费笔数
                if (entity.IsConsumeQuota)
                {
                    if (entity.IsConsumeMoney && item.ConsumeMoney <= 0)
                    {
                        //消费额度
                        isPass = false;
                        mess = string.Format("规则【{0}】消费额度未填写", item.Name);
                        break;
                    }
                    if (entity.IsConsumeScore && item.ConsumeScore <= 0)
                    {
                        //消费积分
                        isPass = false;
                        mess = string.Format("规则【{0}】消费额度未填写", item.Name);
                        break;
                    }
                }
                if (entity.IsConsumeNumber && item.ConsumeNumber < 1)
                {
                    //消费笔数
                    isPass = false;
                    mess = string.Format("规则【{0}】消费笔数未填写", item.Name);
                    break;
                }
                #endregion

                #region 是否开启额外参与机会
                if (!entity.IsExtraChance)
                {
                    if (item.JoinCountLimit != Enum.JoinCountLimitType.Infinite && item.JoinLimitCount == 0)
                    {
                        //参与次数
                        isPass = false;
                        mess = string.Format("不支持额外参与机会的活动，不能设置基础机会为0，请修改参与规则（{0}）后再保存", item.Name);
                        break;
                    }
                }
                #endregion

                #region 赠品
                if (item.IsSendScore && item.SendScore < 0)
                {
                    //选积分
                    isPass = false;
                    mess = string.Format("规则【{0}】赠送了积分,但未配置积分", item.Name);
                    break;
                }
                if (item.IsSendLottery && (item.JoinLotteryList == null || item.JoinLotteryList.Count < 1))
                {
                    //选抽奖
                    isPass = false;
                    mess = string.Format("规则【{0}】赠送了抽奖机会,但未配置抽奖", item.Name);
                    break;
                }
                if (item.IsSendCoupon && (item.JoinCouponList == null || item.JoinCouponList.Count < 1))
                {
                    //选券
                    isPass = false;
                    mess = string.Format("规则【{0}】赠送了券,但未配置券", item.Name);
                    break;
                }

                if (item.IsSendScore == false && item.IsSendLottery == false && item.IsSendCoupon == false)
                {
                    //选券
                    isPass = false;
                    mess = string.Format("规则【{0}】未配置赠送内容", item.Name);
                    break;
                }
                #endregion

                list.Add(ruleEn);
            }
            return new Tuple<bool, string, List<IncentiveAdvancedRule>>(isPass, mess, list);
        }

        /// <summary>
        /// 投放数据处理
        /// </summary>
        /// <param name="entity">基础规则</param>
        /// <param name="ruleEnList">高级规则</param>
        /// <returns></returns>
        public Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam PutInCouponParam(IncentiveBaseRule entity, List<IncentiveAdvancedRule> ruleEnList)
        {
            var param = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
            param.GroupID = entity.GroupID;
            param.MallID = entity.MallID;
            param.UserID = Identity.CMSUser.ID;
            param.UserName = Identity.CMSUser.Name;
            var addPutCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity putInCouponEn;
            foreach (var item in ruleEnList)
            {
                if (item.IsSendCoupon)
                {
                    foreach (var coupon in item.JoinCouponList)
                    {
                        putInCouponEn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity();
                        putInCouponEn.CardVoucherRuleID = coupon.CVRID;
                        putInCouponEn.IsEDMaxGetInfinite = true;
                        putInCouponEn.IsEPMaxGetInfinite = true;
                        putInCouponEn.PutInChannelID = entity.IsGroup() ? 31 : 14;
                        putInCouponEn.StoreCount = coupon.SendCount * item.JoinCount;
                        putInCouponEn.ThirdPartyID = item.ID;
                        putInCouponEn.ThirdPartyItemID = coupon.GUID;
                        putInCouponEn.ThirdPartyName = item.Name;
                        putInCouponEn.Type = (CardVoucherType)coupon.Type;
                        addPutCoupon.Add(putInCouponEn);
                    }
                }
            }
            param.AddPutInCoupon = addPutCoupon;
            return param;
        }

        #endregion
    }
}