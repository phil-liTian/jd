using Mc.Coupon.API.ClientCode;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.Repository;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ShoppingMall.Entity.Other;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    ///     满减/满折活动。
    /// </summary>
    public class MoneyOffBusiness
    {
        #region GetInstance

        private static Lazy<MoneyOffBusiness> _instance = new Lazy<MoneyOffBusiness>(() => new MoneyOffBusiness());
        public static MoneyOffBusiness GetInstance => _instance.Value;
        private MoneyOffBusiness()
        { }
        #endregion

        #region repo

        MoneyOffRepository MoneyOffRepository => RepositoryContainer.Resolve<MoneyOffRepository>();


        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        private MoneyOffBudgetRepository moneyOffBudgetRep => RepositoryContainer.Resolve<MoneyOffBudgetRepository>();
        #endregion

        #region api

        /// <summary>
        ///     获取满减/满拆活动列表。
        /// </summary>
        public Result<List<MoneyOff>, long> GetList(MoneyOffRequestModel request)
        {
            Result<List<MoneyOff>, long> result = new Result<List<MoneyOff>, long>();
            try
            {
                var list = MoneyOffRepository.GetList(request.MoneyOffType, request.MallID, request.Name, request.IsOnline, request.PageIndex, request.PageSize);
                var moneyOffIds = list.Select(x => x.ID).ToList();
                var moneyOffBudgetList = moneyOffBudgetRep.GetList(request.MallID, moneyOffIds);
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(list);
                result.Data = list.OrderByDescending(t => t.BeginTime).ToList();
                foreach (var item in result.Data)
                {
                    if (!item.OpenBudget) { continue; }
                    var moneyOffBudgets = moneyOffBudgetList.Where(x => x.MoneyOffID == item.ID).ToList();
                    item.RemainBudget += moneyOffBudgets.Sum(x => x.RemainBudget);
                }
                // 获取总数
                result.Data2 = MoneyOffRepository.GetCount(request.MoneyOffType, request.MallID, request.Name, request.IsOnline);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        ///     获取满减/满拆活动详情。
        /// </summary>
        public Result<MoneyOffGetListModel> GetDetail(MoneyOffGetDetailRequest request)
        {
            var result = new Result<MoneyOffGetListModel>();
            try
            {
                var entity = MoneyOffRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }
                result.Data = ModelConverter.ConvertObject<MoneyOff, MoneyOffGetListModel>(entity);
                var selectProducts = result.Data.MoneyOffDiscountList.Where(x => x.JoinMode == Enum.MoneyOffJoinMode.Product && x.JoinType == Enum.MoneyOffJoinType.ApplyProduct).SelectMany(x => x.Items).ToList();
                if (selectProducts.Count > 0)
                {
                    ShopBaseConfig groupShopBaseConfig = null;
                    var products = ProductBusiness.GetInstance.GetProductDefault(request.MallID, selectProducts.Select(x => x.ProductId).ToList(), selectProducts.Select(x => x.PropertyValueIds).ToList());
                    List<long> delProductIds = new List<long>();
                    if (products.Exists(x => x.GroupID > 0 && x.MallID != request.MallID))
                    {
                        var mallConfig = MallConfigBusiness.GetInstance.Get(request.MallID)?.Data ?? new Entity.MallConfig();
                        groupShopBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallConfig.GroupID);
                    }
                    foreach (var item in selectProducts)
                    {
                        var product = products.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                        if (product == null)
                        {
                            delProductIds.Add(item.ProductId);
                            continue;
                        }
                        item.PropertyValueNames = product.PropertyValueNames;
                        item.ProductCode = product.ProductCode;
                        item.PhotoFullUrl = product.PhotoFullUrl;
                        item.StoreCount = product.StoreCount;
                        item.SumPrice = product.SumPrice;
                        item.ProductName = product.ProductName;
                        if (product.GroupID > 0 && product.MallID != request.MallID)
                        {
                            item.ShopName = groupShopBaseConfig?.ShopName ?? item.ShopName;
                        }
                    }
                    if (delProductIds.Count > 0)
                    {
                        foreach (var item in result.Data.MoneyOffDiscountList)
                        {
                            item.Items = item.Items.Where(x => !delProductIds.Contains(x.ProductId)).ToList();
                        }
                    }
                    result.Data.ShopRemainBudget = result.Data.MoneyOffDiscountList
                        .Where(x => x.MoneyOffBudgetList != null && x.MoneyOffBudgetList.Count > 0)
                        .SelectMany(x => x.MoneyOffBudgetList)
                        .Sum(x => x.RemainBudget);
                }

                var moneyOffBudgetList = moneyOffBudgetRep.GetList(request.MallID, entity.ID);
                if (moneyOffBudgetList.Count > 0)
                {
                    result.Data.ShopRemainBudget = moneyOffBudgetList.Sum(x => x.RemainBudget);
                    foreach (var item in result.Data.MoneyOffDiscountList)
                    {
                        item.MoneyOffBudgetList = new List<MoneyOffBudgetModel>();
                        if (item.JoinMode != MoneyOffJoinMode.Shop) { continue; }
                        var budgetList = moneyOffBudgetList.Where(x => x.DiscountItemID == item.UniqueCode).ToList();
                        foreach (var budget in budgetList)
                        {
                            var model = new MoneyOffBudgetModel();
                            model.MoneyOffID = budget.MoneyOffID;
                            model.DiscountItemID = budget.DiscountItemID;
                            model.TotalBudget = budget.TotalBudget;
                            model.RemainBudget = budget.RemainBudget;
                            model.ID = budget.ID;
                            model.MallID = budget.MallID;
                            model.ShopID = budget.ShopID;
                            item.MoneyOffBudgetList.Add(model);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        ///     保存。
        /// </summary>
        public Result<MoneyOff> Save(SaveMoneyOffRequest request, long userID, string userName)
        {
            var result = new Result<MoneyOff>();
            try
            {
                var moneyoffBudgets = DataVerify(request, userID, userName);
                var entity = ModelConverter.ConvertObject<SaveMoneyOffRequest, MoneyOff>(request);
                var now = DateTime.Now;
                long allotBudget = moneyoffBudgets.Where(x => x.Status == Mc.Mall.Enum.Status.Normal).Sum(x => x.TotalBudget);
                if (entity.ID > 0)
                {
                    // 修改
                    entity = MoneyOffRepository.FindOneAndUpdate(x => x.ID == entity.ID && !x.IsOnline,
                          u => u.Set(x => x.Name, entity.Name)
                          .Set(x => x.BeginTime, entity.BeginTime)
                          .Set(x => x.EndTime, entity.EndTime)
                          .Set(x => x.MoneyOffType, entity.MoneyOffType)
                          .Set(x => x.BudgetDesc, entity.BudgetDesc)
                          .Set(x => x.TotalBudget, entity.TotalBudget)
                          .Set(x => x.RemainBudget, entity.RemainBudget)
                          .Set(x => x.OpenBudget, entity.OpenBudget)
                          .Set(x => x.AllotBudget, allotBudget)
                          .Set(x => x.MoneyOffDiscountList, entity.MoneyOffDiscountList)
                          .Set(x => x.UpdateTime, now)
                          .Set(x => x.UpdatorID, userID)
                          .Set(x => x.Updator, userName)
                          );
                    if (entity == null)
                    {
                        return Result<MoneyOff>.Error(CodeEnum.Error, "活动已上线，不可修改");
                    }
                }
                else
                {
                    entity.TotalBudget = Convert.ToInt64(request.TotalBudget);
                    entity.AllotBudget = allotBudget;
                    entity.RemainBudget = entity.TotalBudget - allotBudget;
                    entity.Status = Mc.Mall.Enum.Status.Normal;
                    entity.CreateTime = entity.UpdateTime = now;
                    entity.Creator = entity.Updator = userName;
                    entity.CreatorID = entity.UpdatorID = userID;
                    // 新增
                    MoneyOffRepository.InsertOne(entity);
                }
                foreach (var item in moneyoffBudgets)
                {
                    if (item.ID == 0)
                    {
                        item.MoneyOffID = entity.ID;
                        moneyOffBudgetRep.Insert(item);
                        continue;
                    }
                    moneyOffBudgetRep.UpdateOne(x => x.ID == item.ID, u => u
                        .Set(x => x.TotalBudget, item.TotalBudget)
                        .Set(x => x.RemainBudget, item.RemainBudget)
                        .Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.Status, item.Status)
                        .Set(x => x.Updator, userName)
                        .Set(x => x.UpdatorID, userID));
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 满减活动数据验证
        /// </summary>
        /// <param name="entity"></param>
        private List<MoneyOffBudget> DataVerify(SaveMoneyOffRequest entity, long userID, string userName)
        {
            if (entity == null)
            {
                throw new Exception("活动参数有误");
            }

            if (string.IsNullOrWhiteSpace(entity.Name))
            {
                throw new Exception("请填写活动名称");
            }

            if (entity.Name.Trim().Length > 20)
            {
                throw new Exception("活动名称限20个字");
            }

            if (entity.BeginTime == default(DateTime))
            {
                throw new Exception("请填写活动开始时间");
            }

            if (entity.EndTime == default(DateTime))
            {
                throw new Exception("请填写活动结束时间");
            }

            if (entity.BeginTime >= entity.EndTime)
            {
                throw new Exception("活动结束时间必须大于活动开始时间");
            }

            // 同一时间段，有且只有一个同类型活动。
            //var orgEntity = MoneyOffRepository.Get(t => t.MallID == entity.MallID && t.MoneyOffType == entity.MoneyOffType
            //&& (t.EndTime >= entity.BeginTime && t.BeginTime <= entity.EndTime)
            //&& t.Status == Mc.Mall.Enum.Status.Normal
            //&& t.ID != entity.ID);
            //if (orgEntity != null)
            //{
            //    throw new Exception($"该时间段已有【{entity.MoneyOffType.GetDesc()}】优惠活动，请更换其他时段");
            //}

            if (entity.MoneyOffDiscountList.Any(t => t.JoinType == Enum.MoneyOffJoinType.PartShop && (t.Items == null || t.Items.Count() == 0)))
            {
                throw new Exception("请选择参与商户");
            }
            if (entity.MoneyOffDiscountList.Any(t => t.JoinType == Enum.MoneyOffJoinType.ApplyProduct && (t.Items == null || t.Items.Count() == 0)))
            {
                throw new Exception("请选择参与商品");
            }
            // 参与商户为全部时，有且只有一组优惠规则。页面已限制，防止直接修改接口数据。
            if (entity.MoneyOffDiscountList.Any(t => t.JoinType == Enum.MoneyOffJoinType.AllShop) && entity.MoneyOffDiscountList.Count(t => t.JoinType != Enum.MoneyOffJoinType.AllShop) > 1)
            {
                throw new Exception("参与商户为全部时，有且只有一组优惠规则");
            }

            // 每一组商户优惠中，最多只能有五级优惠。页面已限制，防止直接修改接口数据。
            if (entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Count() > 5))
            {
                throw new Exception("每组最多存在五级优惠");
            }

            if (entity.MoneyOffType == Enum.MoneyOffType.FullMoney &&
                entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Any(p => GetPointDigits(p.SatisfyAmount) > 2 || p.SatisfyAmount <= 0)))
            {
                throw new Exception("优惠门槛（金额）必须大于0，最多支持两位小数");
            }

            if (entity.MoneyOffType == Enum.MoneyOffType.FullQuantity &&
                entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Any(p => !IsPositiveInteger(p.SatisfyAmount))))
            {
                throw new Exception("优惠门槛（件）必须是正整数");
            }

            if (entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountRate).Any(p => p.Discount > (decimal)0.99)))
            {
                throw new Exception("减免折扣请勿超过9.9折");
            }

            if (entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountRate).Any(p => GetPointDigits(p.Discount) > 2 || p.Discount <= 0)))
            {
                throw new Exception("减免折扣必须大于0，最多支持两位小数");
            }

            if (entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountAmount).Any(p => GetPointDigits(p.Discount) > 2 || p.Discount <= 0)))
            {
                throw new Exception("优惠金额必须大于0，最多支持两位小数");
            }

            if (entity.MoneyOffType == Enum.MoneyOffType.FullMoney && entity.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountAmount).Any(p => p.SatisfyAmount <= p.Discount)))
            {
                throw new Exception("订单优惠金额必须小于优惠门槛金额");
            }
            if (entity.MoneyOffDiscountList.Where(t => t.DiscountRuleType == Enum.DiscountRuleType.DiscountRate).Any(t => t.DiscountRuleList.FirstOrDefault(x => x.LimitAmount.HasValue && x.Discount > x.LimitAmount.Value) != null))
            {
                throw new Exception("单笔订单最高可优惠金额必须大于等于订单优惠金额");
            }
            // 高一级优惠的优惠门槛金额必须大于低一级优惠门槛金额。
            foreach (var item in entity.MoneyOffDiscountList)
            {
                if (item.JoinMode == MoneyOffJoinMode.Product)
                {
                    item.IsCrossShop = true;//默认开启
                }
                var discountAmountRuleList = item.DiscountRuleList;
                if (discountAmountRuleList.Count > 1)
                {
                    for (int i = 0; i < discountAmountRuleList.Count - 1; i++)
                    {
                        if (discountAmountRuleList[i].SatisfyAmount >= discountAmountRuleList[i + 1].SatisfyAmount)
                        {
                            throw new Exception("高一级优惠门槛（金额/件）必须大于低一级优惠门槛（金额/件）");
                        }
                    }
                }
            }
            return CheckShopBudget(entity, userID, userName);
        }

        /// <summary>
        /// 单商户预算校验
        /// </summary>
        /// <param name="openBudget"></param>
        /// <param name="totalBudget"></param>
        /// <param name="budgetList"></param>
        /// <exception cref="Exception"></exception>
        private List<MoneyOffBudget> CheckShopBudget(SaveMoneyOffRequest entity, long userID, string userName)
        {
            if (!entity.OpenBudget) { return new List<MoneyOffBudget>(); }
            long moneyOffId = entity.ID;
            long mallID = entity.MallID;
            bool openBudget = entity.OpenBudget;
            decimal totalBudget = entity.TotalBudget;
            entity.TotalBudget = entity.TotalBudget * 100;
            var moneyOff = MoneyOffRepository.Get(x => x.ID == moneyOffId);
            entity.RemainBudget = moneyOff?.RemainBudget ?? 0;
            List<MoneyOffDiscountDto> moneyOffDiscountList = entity.MoneyOffDiscountList;
            List<MoneyOffBudget> moneyOffBudgets = new List<MoneyOffBudget>();

            if (totalBudget <= 0)
            {
                throw new Exception("请输入活动总预算");
            }
            if (string.IsNullOrEmpty(entity.BudgetDesc))
            {
                throw new Exception("请输入预算说明");
            }
            var budgetList = moneyOffDiscountList.Where(x => x.BudgetList != null && x.JoinMode == MoneyOffJoinMode.Shop).SelectMany(x => x.BudgetList).ToList();
            //if (!openBudget || budgetList == null || budgetList.Count == 0) { return moneyOffBudgets; }
            var totalShopBudget = budgetList.Sum(x => x?.TotalBudget) ?? 0;

            //不能超过活动总预算
            if (totalShopBudget > totalBudget)
            {
                throw new Exception("不能超过总预算");
            }
            if (moneyOffId <= 0)
            {
                foreach (var item in moneyOffDiscountList)
                {
                    if (item.JoinMode != MoneyOffJoinMode.Shop) { continue; }
                    if (string.IsNullOrEmpty(item.UniqueCode)) { item.UniqueCode = Guid.NewGuid().ToString("n"); }
                    moneyOffBudgets.AddRange(GetMoneyOffBudgets(mallID, moneyOffId, item.UniqueCode, item.BudgetList, userID, userName));
                }
                return moneyOffBudgets;
            }
            moneyOffBudgets = moneyOffBudgetRep.GetList(mallID, moneyOffId);
            //if (moneyOffBudgets.Count == 0) { return moneyOffBudgets; }

            long _incBudget = 0;
            foreach (var item in moneyOffDiscountList)
            {
                if (item.JoinMode != MoneyOffJoinMode.Shop) { continue; }
                if (string.IsNullOrEmpty(item.UniqueCode)) { item.UniqueCode = Guid.NewGuid().ToString("n"); }
                var budgets = moneyOffBudgets.Where(x => x.DiscountItemID == item.UniqueCode).ToList();
                var budgetIds = new List<long>();
                foreach (var budget in item.BudgetList ?? new List<MoneyOffBudgetDto>())
                {
                    decimal shopTotalBudget = budget.TotalBudget ?? 0;
                    var _budget = budgets.FirstOrDefault(x => x.ShopID == budget.ShopID && x.ID == budget.ID);
                    if (_budget != null)
                    {
                        budgetIds.Add(_budget.ID);
                        //若之前有预算，后又删除则需要把剩余预算还到总预算上
                        if (!budget.TotalBudget.HasValue)
                        {
                            _incBudget += _budget.RemainBudget;
                            _budget.Status = Mc.Mall.Enum.Status.Deleted;
                            continue;
                        }
                        var incBudget = Convert.ToInt64(shopTotalBudget * 100) - _budget.TotalBudget;
                        _budget.TotalBudget += incBudget;
                        _budget.RemainBudget += incBudget;
                        if (_budget.RemainBudget < 0)
                        {
                            throw new Exception("预算调整不能超过剩余预算");
                        }
                        _incBudget -= incBudget;
                        continue;
                    }
                    if (!budget.TotalBudget.HasValue)
                    {
                        continue;
                    }

                    MoneyOffBudget moneyOffBudget = new MoneyOffBudget();
                    moneyOffBudget.Creator = moneyOffBudget.Updator = userName;
                    moneyOffBudget.CreatorID = moneyOffBudget.UpdatorID = userID;
                    moneyOffBudget.MoneyOffID = moneyOffId;
                    moneyOffBudget.DiscountItemID = item.UniqueCode;
                    moneyOffBudget.MallID = mallID;
                    moneyOffBudget.ShopID = budget.ShopID;
                    var inc_Budget = Convert.ToInt64(budget.TotalBudget.Value * 100);
                    moneyOffBudget.TotalBudget = moneyOffBudget.RemainBudget = inc_Budget;
                    _incBudget -= inc_Budget;
                    moneyOffBudgets.Add(moneyOffBudget);
                }
                var delBudgets = budgets.Where(x => !budgetIds.Contains(x.ID)).ToList();
                foreach (var _budget in delBudgets)
                {
                    _incBudget += _budget.RemainBudget;
                    _budget.Status = Mc.Mall.Enum.Status.Deleted;
                }
            }
            var remainBudget = Convert.ToInt64(totalBudget * 100) - moneyOff.TotalBudget;
            if (-remainBudget > moneyOff.RemainBudget + _incBudget)
            {
                throw new Exception("当前活动预算超过可支配预算");
            }
            entity.RemainBudget = moneyOff.RemainBudget + remainBudget + _incBudget;
            if (entity.RemainBudget < 0)
            {
                throw new Exception("当前活动预算超过可支配预算");
            }
            return moneyOffBudgets;
        }

        private List<MoneyOffBudget> GetMoneyOffBudgets(long mallId, long moneyOffId, string uniqueCode, List<MoneyOffBudgetDto> budgetLists, long userID, string userName)
        {
            List<MoneyOffBudget> moneyOffBudgets = new List<MoneyOffBudget>();
            if (budgetLists == null || budgetLists.Count == 0) { return moneyOffBudgets; }
            foreach (var item in budgetLists)
            {
                if (!item.TotalBudget.HasValue)
                {
                    continue;
                }
                MoneyOffBudget moneyOffBudget = new MoneyOffBudget();
                moneyOffBudget.Creator = moneyOffBudget.Updator = userName;
                moneyOffBudget.CreatorID = moneyOffBudget.UpdatorID = userID;
                moneyOffBudget.MoneyOffID = moneyOffId;
                moneyOffBudget.DiscountItemID = uniqueCode;
                moneyOffBudget.MallID = mallId;
                moneyOffBudget.ShopID = item.ShopID;
                moneyOffBudget.TotalBudget = moneyOffBudget.RemainBudget = Convert.ToInt64(item.TotalBudget.Value * 100);
                moneyOffBudgets.Add(moneyOffBudget);
            }
            return moneyOffBudgets;
        }

        /// <summary>
        ///     上线。
        /// </summary>
        public Result Online(MoneyOffOnlineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = MoneyOffRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已上线直接返回
                if (entity.IsOnline)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                result = CheckData(entity);
                if (result.Code != CodeEnum.Success) { return result; }
                // 上线
                MoneyOffRepository.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.IsOnline, true)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 满减活动 上线校验
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private Result CheckData(MoneyOff entity)
        {
            if (entity.EndTime <= DateTime.Now)
            {
                return Result.Error(CodeEnum.Error, "当前活动时间已失效，请检查");
            }
            if (entity.MoneyOffDiscountList.Exists(x => x.JoinType == MoneyOffJoinType.AllShop))
            {
                var model = MoneyOffRepository.Get(t => t.MallID == entity.MallID && t.IsOnline && t.Status == Mc.Mall.Enum.Status.Normal
                && t.MoneyOffType == entity.MoneyOffType && t.EndTime >= entity.BeginTime && t.BeginTime <= entity.EndTime && t.ID != entity.ID);
                if (model != null)
                {
                    return Result.Error(CodeEnum.Error, $"活动“{model.Name}”与当前活动存在冲突，请检查");
                }
            }

            var joinShopIds = entity.MoneyOffDiscountList.Where(x => x.Items != null && x.JoinMode == MoneyOffJoinMode.Shop).SelectMany(x => x.Items).Select(t => t.ShopId).ToList();
            var joinSkuIds = entity.MoneyOffDiscountList.Where(x => x.Items != null && x.JoinMode == MoneyOffJoinMode.Product).SelectMany(x => x.Items).Select(t => t.PropertyValueIds).ToList();
            var allShopIds = entity.MoneyOffDiscountList.Where(x => x.Items != null).SelectMany(x => x.Items).Select(t => t.ShopId).ToList();
            var moneyOffs = MoneyOffRepository.GetList(t => t.MallID == entity.MallID && t.IsOnline && t.Status == Mc.Mall.Enum.Status.Normal && t.MoneyOffType == entity.MoneyOffType
            && t.EndTime >= entity.BeginTime && t.BeginTime <= entity.EndTime && t.ID != entity.ID);
            foreach (var moneyOff in moneyOffs)
            {
                if (moneyOff.MoneyOffDiscountList.Exists(x => x.JoinType == MoneyOffJoinType.AllShop))
                {
                    return Result.Error(CodeEnum.Error, $"活动“{moneyOff.Name}”与当前活动存在冲突，请检查");
                }
                var items = moneyOff.MoneyOffDiscountList.SelectMany(t => t.Items).ToList();
                if (items.Exists(d => joinShopIds.Contains(d.ShopId)))
                {
                    return Result.Error(CodeEnum.Error, $"活动“{moneyOff.Name}”与当前活动存在冲突，请检查");
                }
                foreach (var item in moneyOff.MoneyOffDiscountList)
                {
                    if (item.JoinMode != MoneyOffJoinMode.Shop)
                    {
                        continue;
                    }
                    if (item.Items.Exists(t => allShopIds.Contains(t.ShopId)))
                    {
                        return Result.Error(CodeEnum.Error, $"活动“{moneyOff.Name}”与当前活动存在冲突，请检查");
                    }
                }
                if (items.Exists(d => joinSkuIds.Contains(d.PropertyValueIds)))
                {
                    return Result.Error(CodeEnum.Error, $"活动“{moneyOff.Name}”与当前活动存在冲突，请检查");
                }
            }

            return Result.Success();
        }

        /// <summary>
        ///     下线。
        /// </summary>
        public Result Offline(MoneyOffOfflineRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var entity = MoneyOffRepository.Get(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal);
                if (entity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 已下线直接返回
                if (!entity.IsOnline)
                {
                    result.Code = CodeEnum.Success;
                    return result;
                }

                // 上线
                MoneyOffRepository.FindOneAndUpdate(x => x.ID == entity.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnline == true,
                     u => u.Set(x => x.IsOnline, false)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        ///     删除
        /// </summary>
        public Result Delete(MoneyOffDeleteRequest request, long userID, string userName)
        {
            var result = new Result();
            try
            {
                var now = DateTime.Now;
                var isExist = MoneyOffRepository.Exists(t => t.MallID == request.MallID && t.ID == request.ID && t.Status == Mc.Mall.Enum.Status.Normal && t.IsOnline == false);
                if (!isExist)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "找不到数据";
                }

                // 删除，注意只有已下线才能删除
                MoneyOffRepository.FindOneAndUpdate(x => x.ID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal && x.IsOnline == false,
                     u => u.Set(x => x.Status, Mc.Mall.Enum.Status.Deleted)
                    .Set(x => x.UpdateTime, now)
                    .Set(x => x.Updator, userName)
                    .Set(x => x.UpdatorID, userID)
                    );
                moneyOffBudgetRep.UpdateMany(x => x.MoneyOffID == request.ID && x.Status == Mc.Mall.Enum.Status.Normal, t =>
                t.Set(x => x.Status, Mc.Mall.Enum.Status.Deleted)
                 .Set(x => x.UpdateTime, now)
                 .Set(x => x.Updator, userName)
                 .Set(x => x.UpdatorID, userID));
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        #endregion

        /// <summary>
        ///     获取小数位数。
        /// </summary>
        private int GetPointDigits(decimal d)
        {
            int num = (int)d;
            var diff = d - num;
            if (diff == 0)
            {
                return 0;
            }

            return diff.ToString().Length - 2;
        }

        /// <summary>
        ///     是否是正整数。
        /// </summary>
        public bool IsPositiveInteger(decimal d)
        {
            return d > 0 && GetPointDigits(d) == 0;
        }


        /// <summary>
        /// 满减活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> Export(MoneyOffRequestModel request, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.MoneyOffList;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/moneyOff/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetList(request).Data2;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }

            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;

            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetList(request);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取数据异常");
                }

                if (searchResult == null || searchResult.Data.Count == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<MoneyOff> data, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<MoneyOffExcelModel>();
            excelUtils.SetHeader();
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                var rules = GetRules(item.MoneyOffType, item.MoneyOffDiscountList);
                for (int j = 0; j < rules.Count; j++)
                {
                    MoneyOffExcelModel m = new MoneyOffExcelModel();
                    m.ActivityDate = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                    m.Name = item.Name;
                    m.ActivityRule = rules[j];
                    m.Status = item.IsOnline ? "已上线" : "已下线";
                    excelUtils.SetRow(i + 1 + j, m);
                }
                if (rules.Count > 1)
                {
                    int meargRow = i + 1;
                    excelUtils.Merge(meargRow, meargRow + rules.Count, 0, 0);
                    excelUtils.Merge(meargRow, meargRow + rules.Count, 1, 1);
                    excelUtils.Merge(meargRow, meargRow + rules.Count, 3, 3);
                }
            }

            excelUtils.WriteToFile(tempFilePath, fileName);
        }

        private List<string> GetRules(MoneyOffType moneyOffType, List<MoneyOffDiscount> moneyOffDiscounts)
        {

            var rules = new List<string>();
            foreach (var item in moneyOffDiscounts)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                if (item.DiscountRuleType == ShoppingMall.Enum.DiscountRuleType.DiscountRate)
                {
                    sb.Append("每");
                }

                foreach (var rule in item.DiscountRuleList)
                {

                    sb.Append("满");
                    if (moneyOffType == ShoppingMall.Enum.MoneyOffType.FullMoney)
                    {
                        sb.Append(rule.SatisfyAmount + "元");
                    }
                    else if (moneyOffType == ShoppingMall.Enum.MoneyOffType.FullQuantity)
                    {
                        sb.Append(((int)rule.SatisfyAmount) + "件");
                    }

                    if (rule.DiscountType == ShoppingMall.Enum.DiscountType.DiscountAmount)
                    {

                        sb.Append("减" + rule.Discount + "元");
                    }
                    else
                    {
                        // 如数据0.95折，要转成9.5折
                        sb.Append("打" + (rule.Discount * 10) + "折");
                    }
                    if (item.DiscountRuleType == ShoppingMall.Enum.DiscountRuleType.DiscountRate && rule.LimitAmount.HasValue)
                    {
                        sb.Append("（每单最多优惠" + (rule.LimitAmount.Value) + "元）");
                    }
                    sb.Append("；");
                }
                rules.Add(sb.ToString());
            }
            return rules;
        }
    }
}
