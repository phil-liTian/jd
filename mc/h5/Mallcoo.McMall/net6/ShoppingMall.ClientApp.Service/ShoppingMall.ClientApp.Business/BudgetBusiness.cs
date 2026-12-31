using MongoDB.Driver;
using Org.BouncyCastle.Ocsp;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.MemberPromotion;
using ShoppingMall.Entity;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 预算相关
    /// </summary>
    public class BudgetBusiness
    {

        #region GetInstance

        private static Lazy<BudgetBusiness> _instance = new Lazy<BudgetBusiness>(() => new BudgetBusiness());
        public static BudgetBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储


        /// <summary>
        /// 满减预算扣减记录
        /// </summary>
        private MoneyOffBudgetRecordRepository moneyOffBudgetRecordRep => RepositoryContainer.Resolve<MoneyOffBudgetRecordRepository>();

        /// <summary>
        /// 满减活动
        /// </summary>
        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();


        /// <summary>
        /// 满减预算
        /// </summary>
        private MoneyOffBudgetRepository moneyOffBudgetRep => RepositoryContainer.Resolve<MoneyOffBudgetRepository>();


        private MemberBudgetRecordRepository memberBudgetRecordRep => RepositoryContainer.Resolve<MemberBudgetRecordRepository>();

        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        #endregion

        /// <summary>
        /// 预算扣减
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result DeductBudget(long mallID, string orderTradeNo, List<OrderPromotionDetail> orderPromotionDetailList)
        {
            var result = new Result();
            var moneyOffPromotionList = orderPromotionDetailList.Where(x => x.PromotionItems != null && x.PromotionItems.Count > 0).SelectMany(x => x.PromotionItems).Where(x => x.OpenBudget && (x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity)).ToList();

            var res = DeductMoneyOffBudget(mallID, orderTradeNo, moneyOffPromotionList);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            var memberPromotionList = orderPromotionDetailList.Where(x => x.PromotionItems != null && x.PromotionItems.Count > 0).SelectMany(x => x.PromotionItems).Where(x => x.OpenBudget && x.Type == Enum.PromotionType.MemberPromotion).ToList();
            res = DeductMemberBudget(mallID, orderTradeNo, memberPromotionList);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 预算扣减
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="memberPromotionList"></param>
        /// <returns></returns>
        private Result DeductMemberBudget(long mallID, string orderTradeNo, List<PromotionItem> memberPromotionList)
        {
            if (memberPromotionList.Count == 0) { return new Result(); }
            var group = (from a in memberPromotionList
                         group a by new { a.RefId } into gp
                         select new
                         {
                             RefId = gp.Key.RefId,
                             Budget = gp.Sum(x => x.PromotionPrice)
                         }).ToList();
            List<MemberBudgetRecord> records = new List<MemberBudgetRecord>();
            bool isError = false;
            foreach (var item in group)
            {
                var budget = Convert.ToInt64(item.Budget * 100);

                var moneyOffBudget = memberActivityRep.FindOneAndUpdate(x => x.ID == item.RefId && x.RemainBudget >= budget
                           , x => x.Inc(t => t.RemainBudget, -budget)
                           .Inc(t => t.UsedBudget, budget)
                           .Set(t => t.UpdateTime, DateTime.Now));
                if (moneyOffBudget == null)
                {
                    isError = true;
                    break;
                }
                records.Add(new MemberBudgetRecord(mallID, orderTradeNo, item.RefId, budget));
            }

            if (records.Count > 0)
            {
                memberBudgetRecordRep.InsertBatch(records);
            }
            if (isError)
            {
                return new Result() { Code = CodeEnum.Error, Message = "扣除预算失败，请重试" };
            }
            return new Result();
        }

        /// <summary>
        /// 满减预算扣除
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="moneyOffPromotionList"></param>
        /// <returns></returns>
        private Result DeductMoneyOffBudget(long mallID, string orderTradeNo, List<PromotionItem> moneyOffPromotionList)
        {
            if (moneyOffPromotionList.Count == 0) { return new Result(); }
            var group = (from a in moneyOffPromotionList
                         group a by new { a.RefId, a.RefItemId } into gp
                         select new
                         {
                             RefId = gp.Key.RefId,
                             RefItemId = gp.Key.RefItemId,
                             Budget = gp.Sum(x => x.PromotionPrice)
                         }).ToList();
            List<MoneyOffBudgetRecord> records = new List<MoneyOffBudgetRecord>();
            bool isError = false;
            foreach (var item in group)
            {
                var budget = Convert.ToInt64(item.Budget * 100);
                //表示扣除总预算
                if (item.RefItemId == 0)
                {
                    var moneyOff = moneyOffRep.FindOneAndUpdate(x => x.ID == item.RefId && x.RemainBudget >= budget, x => x
                                 .Inc(t => t.RemainBudget, -budget).Set(t => t.UpdateTime, DateTime.Now));
                    if (moneyOff == null)
                    {
                        isError = true;
                        break;
                    }
                    records.Add(new MoneyOffBudgetRecord(mallID, orderTradeNo, item.RefId, budget, item.RefItemId));
                    continue;
                }
                var moneyOffBudget = moneyOffBudgetRep.FindOneAndUpdate(x => x.ID == item.RefItemId && x.RemainBudget >= budget
                           , x => x.Inc(t => t.RemainBudget, -budget)
                           .Inc(t => t.UsedBudget, budget)
                           .Set(t => t.UpdateTime, DateTime.Now));
                if (moneyOffBudget == null)
                {
                    isError = true;
                    break;
                }
                records.Add(new MoneyOffBudgetRecord(mallID, orderTradeNo, item.RefId, budget, item.RefItemId));
            }

            if (records.Count > 0)
            {
                moneyOffBudgetRecordRep.InsertBatch(records);
            }
            if (isError)
            {
                return new Result() { Code = CodeEnum.Error, Message = "扣除预算失败，请重试" };
            }
            return new Result();
        }

    }
}
