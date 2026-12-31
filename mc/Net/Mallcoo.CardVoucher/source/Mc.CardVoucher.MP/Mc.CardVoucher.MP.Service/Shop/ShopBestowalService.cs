using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.ShopBestowal;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Shop
{
    public class ShopBestowalService
    {
        #region GetInstance
        private static Lazy<ShopBestowalService> _lazy = new Lazy<ShopBestowalService>(() => { return new ShopBestowalService(); });
        public static ShopBestowalService GetInstance => _lazy.Value;
        private ShopBestowalService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券规则Service
        /// </summary>
        private readonly CardVoucherRuleService CVRService = new CardVoucherRuleService();

        /// <summary>
        /// 券模板仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync ruleRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        #region 商家券模板赠与商场列表（支持分页）
        /// <summary>
        /// 商家券模板赠与商场列表（支持分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result<List<BestowalRuleModel>>> BestowalRulePage(BestowalRulePageRequest request)
        {
            Result<List<BestowalRuleModel>> response = new Result<List<BestowalRuleModel>>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ShopID <= 0
                || request.PageIndex <= 0 || request.PageSize <= 0)
            {
                response.Code = Enum.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            response.Data = await GetBestowalRulePage(request);
            return response;
        }

        /// <summary>
        /// 获取分页实体
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<BestowalRuleModel>> GetBestowalRulePage(BestowalRulePageRequest request)
        {
            //获取本页的受赠模板集合
            List<CardVoucherRule> ruleList = await ruleRepAsync.GetBestowalPage(request);
            if (ruleList.Count == 0)
            {
                return new List<BestowalRuleModel>();
            }
            //获取其对应的商户模板
            List<CardVoucherRule> shopRuleList = await ruleRepAsync.GetStoreListByIDs(ruleList.Select(x => x.ShopRuleID));


            List<BestowalRuleModel> bestowalList = new List<BestowalRuleModel>(ruleList.Count);
            foreach (var rule in ruleList)
            {
                //组装受赠模板Model
                BestowalRuleModel bestowal = PackageBestowalRuleModel(rule, shopRuleList);
                bestowalList.Add(bestowal);
            }

            return bestowalList;
        }

        #region 组装受赠模板Model
        /// <summary>
        /// 组装受赠模板Model
        /// </summary>
        /// <param name="rule">券模板ID</param>
        /// <param name="shopRuleList">对应商户券模板集合</param>
        /// <returns></returns>
        private BestowalRuleModel PackageBestowalRuleModel(CardVoucherRule rule, List<CardVoucherRule> shopRuleList)
        {
            BestowalRuleModel bestowal = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, BestowalRuleModel>(rule);

            #region 其对应的商户模板信息
            CardVoucherRule shopRule = shopRuleList.First(x => x.ID == rule.ShopRuleID);
            bestowal.ShopStoreOverCount = shopRule.StoreOverCount;
            #endregion

            //类别描述
            bestowal.TypeDesc = CouponBusiness.GetTypeDesc2(rule.Type);
            //券有效期描述
            bestowal.IndateDesc = CouponBusiness.GetUseSpanDsc(rule.IndateType, rule.FixedDateBegin, rule.FixedDateEnd, rule.DelayEffectiveDays
                , rule.DelayEffectiveTime, rule.EffectiveDays, rule.EffectiveTime, rule.DateCycleType);

            return bestowal;
        }
        #endregion

        #endregion

        #region 确认赠与（支持批量赠与）
        /// <summary>
        /// 确认赠与（支持批量赠与）
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        public async Task<Result<List<BestowalModel>>> Bestowal(BestowalRequest request, long operateID, string operateName)
        {
            #region 基础入参校验
            Result<List<BestowalModel>> response = BestowalRequestCheck(request);
            if (response.Code != Code.Success)
            {
                return response;
            }
            #endregion

            //获取要赠与的券模板数据
            IEnumerable<long> ruleIDs = request.Details.Select(x => x.RuleID);
            List<CardVoucherRule> ruleList = await ruleRepAsync.GetListByCVRIDAndMallID(ruleIDs, request.MallID, shopID: request.ShopID);
            if (ruleList.Count == 0 || ruleList.Count < ruleIDs.Count())
            {
                response.Code = Enum.Code.DataError;
                response.Message = response.Code.Description();
                return response;
            }

            //获取要赠与的券模板中，已经赠与过的券模板数据
            List<CardVoucherRule> bestowalRuleList = await ruleRepAsync.GetBestowalByShopRuleIDs(ruleIDs, request.MallID, request.ShopID);

            //保存分配
            response.Data = await BestowalHandle(request, ruleList, bestowalRuleList, operateID, operateName);

            return response;
        }

        #region 赠与处理
        /// <summary>
        /// 赠与处理
        /// </summary>
        /// <param name="request">接口请求入参</param>
        /// <param name="ruleList">准备赠与的券模板集合</param>
        /// <param name="bestowalRuleList">对应的已经受赠过的券模板集合</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<List<BestowalModel>> BestowalHandle(BestowalRequest request, List<CardVoucherRule> ruleList, List<CardVoucherRule> bestowalRuleList
            , long operateID, string operateName)
        {
            List<BestowalModel> modelList = new List<BestowalModel>();

            foreach (var detail in request.Details)
            {
                #region 获取要赠与的券模板
                Tuple<BestowalModel, CardVoucherRule> getAndCheckRuleTuple = GetAndCheckRule(detail, ruleList);
                if (getAndCheckRuleTuple.Item1.Code != Code.Success)
                {
                    modelList.Add(getAndCheckRuleTuple.Item1);
                    continue;
                }
                CardVoucherRule rule = getAndCheckRuleTuple.Item2;
                #endregion

                //获取对应赠与过的券模板
                CardVoucherRule bestowalRule = bestowalRuleList.FirstOrDefault(x => x.ShopRuleID == detail.RuleID);

                //开始做赠与操作
                modelList.Add(await BestowalSave(detail, rule, bestowalRule, operateID, operateName));
            }

            return modelList;
        }
        #endregion

        #region 获取当前要赠与的券模板并做校验
        /// <summary>
        /// 获取当前要赠与的券模板并做校验
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="ruleList"></param>
        /// <returns></returns>
        private Tuple<BestowalModel, CardVoucherRule> GetAndCheckRule(BestowalDetailModel detail, List<CardVoucherRule> ruleList)
        {
            CardVoucherRule rule = ruleList.FirstOrDefault(x => x.ID == detail.RuleID);
            if (rule == null)
            {
                return GetAndCheckRuleTuple(detail, rule, Code.DataEmpty);
            }

            if (rule.State != State.Normal)
            {
                return GetAndCheckRuleTuple(detail, rule, Code.DataError, "券模板状态异常，请确认后再赠与");
            }

            if (rule.StoreOverCount < detail.Count)
            {
                return GetAndCheckRuleTuple(detail, rule, Code.StockNotEnough, "要赠与的券模板可用库存不足");
            }

            return GetAndCheckRuleTuple(detail, rule, Code.Success);
        }

        /// <summary>
        /// 获取券模板并校验的结果集
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="rule"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private Tuple<BestowalModel, CardVoucherRule> GetAndCheckRuleTuple(BestowalDetailModel detail, CardVoucherRule rule, Code code, string msg = "")
        {
            if (string.IsNullOrEmpty(msg))
            {
                msg = code.Description();
            }

            return new Tuple<BestowalModel, CardVoucherRule>(new BestowalModel()
            {
                RuleID = detail.RuleID,
                RuleName = rule?.Name,
                Code = code,
                Msg = msg
            }, rule);
        }

        #endregion

        /// <summary>
        /// 开始保存赠与
        /// </summary>
        /// <param name="detail">请求赠与明细</param>
        /// <param name="rule">准备赠与的券模板实体</param>
        /// <param name="bestowalRule">受赠的券模板实体</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<BestowalModel> BestowalSave(BestowalDetailModel detail, CardVoucherRule rule, CardVoucherRule bestowalRule, long operateID, string operateName)
        {
            #region 先扣除准备赠与的券模板库存
            rule = await ruleRepAsync.OperatingStoreOverGount(rule.ID, -detail.Count, rule.MallID, 0, operateID, operateName);
            if (rule == null)
            {
                return new BestowalModel() { RuleID = detail.RuleID, RuleName = rule.Name, Code = Code.StockNotEnough, Msg = "券可用库存不足，无法进行赠与操作" };
            }
            #endregion

            if (bestowalRule == null)
            {
                //新增赠与
                return await BestowalAdd(detail, rule, operateID, operateName);
            }
            else
            {
                //修改赠与
                return await BestowalUpdate(detail, bestowalRule, operateID, operateName);
            }
        }

        #region 新增赠与
        /// <summary>
        /// 新增赠与
        /// </summary>
        /// <param name="detail">请求赠与明细</param>
        /// <param name="rule">准备赠与的券模板实体</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<BestowalModel> BestowalAdd(BestowalDetailModel detail, CardVoucherRule rule, long operateID, string operateName)
        {
            //开始赠与操作
            CardVoucherRule bestowalRule = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, CardVoucherRule>(rule);
            bestowalRule.ShopRuleID = rule.ID;
            bestowalRule.ShopRuleNo = rule.RuleNo;
            bestowalRule.CreateLevelType = CreateLevelType.Distribution;
            bestowalRule.StoreCount = bestowalRule.StoreOverCount = detail.Count;
            Result addResult = await CVRService.Add(bestowalRule, 5, operateID, operateName);
            #region 添加失败处理
            if (addResult.Code != Code.Success)
            {
                //库存还原
                rule = await ruleRepAsync.OperatingStoreOverGount(rule.ID, detail.Count, rule.MallID, 0, operateID, operateName);
                return new BestowalModel() { RuleID = detail.RuleID, RuleName = rule.Name, Code = addResult.Code, Msg = addResult.Message };
            }
            #endregion

            return new BestowalModel() { RuleID = detail.RuleID, ReRuleID = bestowalRule.ID, RuleName = rule.Name, Code = Code.Success };
        }
        #endregion

        #region 修改赠与（已经赠与过的券模板直接增加库存）
        /// <summary>
        /// 修改赠与（已经赠与过的券模板直接增加库存）
        /// </summary>
        /// <param name="detail">请求赠与明细</param>
        /// <param name="bestowalRule">受赠的券模板实体</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<BestowalModel> BestowalUpdate(BestowalDetailModel detail, CardVoucherRule bestowalRule
            , long operateID, string operateName)
        {
            //给受赠券模板增加库存
            await ruleRepAsync.OperatingStoreCount(bestowalRule.ID, detail.Count, bestowalRule.MallID, 0, operateID, operateName);

            return new BestowalModel() { RuleID = detail.RuleID, ReRuleID = bestowalRule.ID, RuleName = bestowalRule.Name, Code = Code.Success };
        }
        #endregion

        #region 确认赠与 基础入参校验
        /// <summary>
        /// 确认赠与 基础入参校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<List<BestowalModel>> BestowalRequestCheck(BestowalRequest request)
        {
            Result<List<BestowalModel>> response = new Result<List<BestowalModel>>();

            if (request == null || request.MallID <= 0 || request.ShopID <= 0)
            {
                response.Code = Enum.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }

            if (request.Details == null || request.Details.Count == 0 || request.Details.Count > 20)
            {
                response.Code = Enum.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }

            var detail = request.Details.FirstOrDefault(x => x.Count <= 0 || x.RuleID <= 0);
            if (detail != null)
            {
                response.Code = Enum.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }

            return response;
        }
        #endregion

        #endregion

        #region 修改赠与库存
        /// <summary>
        /// 修改赠与库存
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        public async Task<Result> BestowalStoreUpdate(BestowalStoreUpdateRequest request, long operateID, string operateName)
        {
            Result response = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ShopID <= 0 || request.RuleID <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            //获取当前要操作的券模板数据
            CardVoucherRule bestowalRule = await ruleRepAsync.GetByCVRIDAndMallID(request.RuleID, request.MallID, 0, request.ShopID);
            //要操作的数据校验
            response = await StoreUpdateCheck(request, bestowalRule);
            if (response.Code != Code.Success)
            {
                return response;
            }

            //操作库存
            response = await StoreUpdate(request, bestowalRule.ShopRuleID, operateID, operateName);

            return response;
        }

        #region 赠与调整库存数据校验
        /// <summary>
        /// 赠与调整库存数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="bestowalRule"></param>
        /// <returns></returns>
        private async Task<Result> StoreUpdateCheck(BestowalStoreUpdateRequest request, CardVoucherRule bestowalRule)
        {
            if (bestowalRule == null)
            {
                return new Result() { Code = Code.DataEmpty, Message = Code.DataEmpty.Description() };
            }

            if (bestowalRule.State != State.Normal || bestowalRule.LevelType != LevelType.Shop || bestowalRule.CreateLevelType != CreateLevelType.Distribution)
            {
                return new Result() { Code = Code.DataError, Message = Code.DataError.Description() };
            }

            //获取此受赠对应的商户券模板
            CardVoucherRule shopRule = await ruleRepAsync.GetByCVRIDAndMallID(bestowalRule.ShopRuleID, request.MallID, 0, request.ShopID);
            if (shopRule == null)
            {
                return new Result() { Code = Code.DataError, Message = Code.DataError.Description() };
            }

            if (shopRule.State != State.Normal || shopRule.LevelType != LevelType.Shop || shopRule.CreateLevelType != CreateLevelType.OneSelf)
            {
                return new Result() { Code = Code.DataError, Message = Code.DataError.Description() };
            }

            if (request.Count > 0) //增加赠送的库存
            {
                if (shopRule.StoreOverCount < request.Count)
                {
                    return new Result() { Code = Code.StockNotEnough, Message = Code.StockNotEnough.Description() };
                }
            }

            return new Result();
        }
        #endregion

        #region 修改库存
        /// <summary>
        /// 修改库存
        /// </summary>
        /// <param name="request">接口请求入参</param>
        /// <param name="shopRuleID">商户券模板ID</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<Result> StoreUpdate(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, string operateName)
        {
            //增加赠与库存
            if (request.Count > 0)
            {
                return await StoreIncrease(request, shopRuleID, operateID, operateName);
            }
            else //减少赠与库存
            {
                return await StoreReduce(request, shopRuleID, operateID, operateName);
            }
        }

        #region 增加受赠券模板库存
        /// <summary>
        /// 增加受赠券模板库存
        /// </summary>
        /// <param name="request">接口请求入参</param>
        /// <param name="shopRuleID">商户券模板ID</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<Result> StoreIncrease(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, string operateName)
        {
            //先扣除准备赠与的券模板库存
            CardVoucherRule rule = await ruleRepAsync.OperatingStoreOverGount(shopRuleID, -request.Count, request.MallID, 0, operateID, operateName);
            if (rule == null)
            {
                return new Result() { Code = Code.StockNotEnough, Message = "券可用库存不足，无法赠与更多库存" };
            }

            //增加受赠的券模板库存
            await ruleRepAsync.OperatingStoreCount(request.RuleID, request.Count, request.MallID, 0, operateID, operateName);

            return new Result();
        }
        #endregion

        #region 减少受赠券模板库存
        /// <summary>
        /// 减少受赠券模板库存
        /// </summary>
        /// <param name="request">接口请求入参</param>
        /// <param name="shopRuleID">商户券模板ID</param>
        /// <param name="operateID">操作人ID</param>
        /// <param name="operateName">操作人名称</param>
        /// <returns></returns>
        private async Task<Result> StoreReduce(BestowalStoreUpdateRequest request, long shopRuleID, long operateID, string operateName)
        {
            //先扣除受赠券模板的库存
            CardVoucherRule rule = await ruleRepAsync.OperatingStoreCount(request.RuleID, request.Count, request.MallID, 0, operateID, operateName);
            if (rule == null)
            {
                return new Result() { Code = Code.StockNotEnough, Message = "券可用库存不足，无法减少指定库存量" };
            }

            //增加其对应商户券模板库存
            await ruleRepAsync.OperatingStoreOverGount(shopRuleID, -request.Count, request.MallID, 0, operateID, operateName);

            return new Result();
        }
        #endregion

        #endregion

        #endregion
    }
}
