using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BJHJ;
using Mc.Custom.Entity.Point;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class IntegralDeductionRuleService : BaseBusiness
    {
        MLong_CustomRepostory<IntegralDeductionRule> IntegralDeductionRuleRepostory => MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<IntegralDeductionRule>>();
        MLong_CustomRepostory<PointDeductionRecord> PointDeductionRecordRepostory => MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<PointDeductionRecord>>();
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="status"></param>
        /// <param name="ruleId"></param>
        /// <param name="ActivityName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<(List<IntegralDeductionRule>, long)> IntegralDeductionRuleList(long mallid, int? status, long? ruleId, string ActivityName, int pageIndex, int pageSize)
        {
            Expression<Func<IntegralDeductionRule, bool>> where = x => x.MallID == mallid && x.IsDel == false;
            if (ruleId.HasValue)
            {
                where = where.And(x => x.ID == ruleId.Value);
            }
            if (status.HasValue)
            {
                where = where.And(x => x.Status == status.Value);
            }
            if (!string.IsNullOrEmpty(ActivityName))
            {
                where = where.And(x => x.ActivityName.Contains(ActivityName));
            }

            //var PointDeductionRecordList = await PointDeductionRecordRepostory.GetListAsync(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.Date.AddDays(1));
            //var groupPointDeductionRecordList = PointDeductionRecordList.GroupBy(x => x.RuleID);
            var result = await IntegralDeductionRuleRepostory.TupleList(where, null, x => x.ID, MongoDB.Repository.SortType.Descending, null, null, pageIndex, pageSize);
            var resultList = result.Item1.Select(x =>
            {
                //if (x.HasSingeTotalAmountLimit)
                //{
                //    x.SingeTotalAmountRemaining = x.SingeTotalAmountLimit - groupPointDeductionRecordList.Where(k => k.Key == x.ID).FirstOrDefault()?.Sum(k=>k.DeductionAmount);
                //    if (!x.SingeTotalAmountRemaining.HasValue)
                //    {
                //        x.SingeTotalAmountRemaining = x.SingeTotalAmountLimit;
                //    }
                //}
                //if (x.HasSingeTotalNumberLimit)
                //{
                //    x.SingeTotalNumberRemaining= x.SingeTotalNumberLimit - groupPointDeductionRecordList.Where(k => k.Key == x.ID).FirstOrDefault()?.Count();
                //    if (!x.SingeTotalNumberRemaining.HasValue)
                //    {
                //        x.SingeTotalNumberRemaining = x.SingeTotalNumberLimit;
                //    }
                //}
                return x;
            }).ToList();
            return (result.Item1, result.Item2);
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<(bool, string, Dictionary<string, (List<string>, List<Entity.BJHJ.Shop>)>)> SaveIntegralDeductionRule(IntegralDeductionRule entity, bool changeStatus = false, bool onlyUpdateShop = false)
        {
            try
            {
                //检查商户规则是否冲突
                var shopIds = entity.Shops.Select(o => o.ShopId).ToList();
                var ruleList = await IntegralDeductionRuleRepostory.GetListAsync(o => o.MallID == entity.MallID && o.ID != entity.ID && o.ActivityBegin <= entity.ActivityEnd && o.ActivityEnd >= entity.ActivityBegin && o.Status == 1 && o.IsDel == false);
                var conflictDic = new Dictionary<string, (List<string>, List<Entity.BJHJ.Shop>)>();
                if (ruleList.Count > 0)
                {
                    foreach (var item in ruleList)
                    {
                        var conflictItemList = new List<Entity.BJHJ.Shop>();
                        var conflictMallcard = new List<string>();
                        foreach (var mallcard in item.CardRules)
                        {
                            if (entity.CardRules.Exists(o => o.CardId == mallcard.CardId))
                            {
                                conflictMallcard.Add(mallcard.CardTitle);
                            }
                        }
                        foreach (var shop in item.Shops)
                        {
                            if (shopIds.Contains(shop.ShopId))
                            {
                                conflictItemList.Add(shop);
                            }
                        }
                        if (conflictItemList.Count > 0)
                        {
                            conflictDic.Add($"编号【{item.ID }】,名称【{item.ActivityName}】", (conflictMallcard, conflictItemList));
                        }
                    }
                    if (conflictDic.Count > 0)
                    {
                        return (false, "商户冲突", conflictDic);
                    }
                }
                entity = DefaultVal<IntegralDeductionRule>(entity);
                if (entity.ID <= 0)
                {
                    await IntegralDeductionRuleRepostory.InsertAsync(entity);
                    return (true, null, null);
                }
                else
                {
                    if (changeStatus)
                    {
                        await IntegralDeductionRuleRepostory.UpdateOneAsync(o => o.ID == entity.ID, MLong_CustomRepostory<IntegralDeductionRule>.Update.Set(o => o.Status, entity.Status).Set(o => o.UpdateTime, entity.UpdateTime).Set(o => o.Updator, entity.Updator).Set(o => o.UpdatorID, entity.UpdatorID));
                    }
                    else
                    {
                        var dbentity = await IntegralDeductionRuleDetail(entity.ID);
                        if (onlyUpdateShop == true)
                        {
                            await IntegralDeductionRuleRepostory.UpdateOneAsync(o => o.ID == entity.ID, MLong_CustomRepostory<IntegralDeductionRule>.Update.Set(o => o.Shops, entity.Shops).Set(o => o.UpdateTime, entity.UpdateTime).Set(o => o.Updator, entity.Updator).Set(o => o.UpdatorID, entity.UpdatorID));
                        }
                        else
                        {
                            entity.Status = dbentity.Status;

                            //统计值不更新
                            entity.OrderTotalAmount = dbentity.OrderTotalAmount;
                            entity.OrderTotalCount = dbentity.OrderTotalCount;
                            entity.SingeTotalAmount = dbentity.SingeTotalAmount;
                            entity.SingeTotalCount = dbentity.SingeTotalCount;
                            entity.YesterdayTotalAmountRemaining = dbentity.YesterdayTotalAmountRemaining;
                            entity.YesterdayTotalNumberRemaining = dbentity.YesterdayTotalNumberRemaining;
                            await IntegralDeductionRuleRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                        }
                    }
                    return (true, null, null);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }

        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<(bool, string)> DeleteIntegralDeductionRule(long id)
        {
            try
            {
                var entity = await IntegralDeductionRuleDetail(id);
                if (entity != null)
                {
                    await Del(IntegralDeductionRuleRepostory, entity);
                    return (true, string.Empty);
                }
                else
                {
                    return (false, "未找到需要删除的数据");
                }
            }
            catch (Exception ex)
            {

                return (false, ex.Message);
            }
        }



        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IntegralDeductionRule> IntegralDeductionRuleDetail(long id)
        {
            return await IntegralDeductionRuleRepostory.GetAsync(x => x.ID == id && x.IsDel == false);
        }

        public async Task<(bool, string, Dictionary<string, (List<string>, List<Entity.BJHJ.Shop>)>)> ChangeStatus(long id, int status)
        {
            var entity = await IntegralDeductionRuleDetail(id);
            if (entity.Status == status)
            {
                return (false, $"当前已是{(status == 1 ? "正常" : "冻结")}状态", null);
            }
            else
            {
                entity.Status = status;
                entity = DefaultVal<IntegralDeductionRule>(entity);
                return await SaveIntegralDeductionRule(entity, changeStatus: true);

            }

        }
        public async Task<(bool, string)> Delete(long id)
        {
            var entity = await IntegralDeductionRuleDetail(id);
            if (entity == null)
            {
                return (false, "当前活动不存在！");
            }
            var delResult = await Del(IntegralDeductionRuleRepostory, entity);
            return (delResult, "");
        }

        public async Task<(List<PointDeductionRecord>, long)> SearchPointDeductionList(long mallId, long ruleId, DateTime? begin, DateTime? end, long? CardId, string Mobile, string CardNo, int pageIndex = 1, int pageSize = 10)
        {
            Expression<Func<PointDeductionRecord, bool>> where = x => x.MallID == mallId && x.RuleID == ruleId;
            if (CardId.HasValue)
            {
                where = where.And(x => x.MallCardTypeID == CardId.Value);
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                where = where.And(x => x.Mobile.Contains(Mobile));
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                where = where.And(x => x.CardNo.Contains(CardNo));
            }
            if (begin.HasValue && end.HasValue)
            {
                where = where.And(x => x.CreateTime >= begin && x.CreateTime < end);
            }
            var result = await PointDeductionRecordRepostory.TupleList(where, null, x => x.ID, MongoDB.Repository.SortType.Descending, null, null, pageIndex, pageSize);
            return (result.Item1, result.Item2);
        }


        public async Task<List<PointDeductionRecordExport>> GetPointDeductionRecordList(long mallId, long ruleId, DateTime? begin, DateTime? end, long? CardId, string Mobile, string CardNo)
        {
            var rule = await IntegralDeductionRuleDetail(ruleId);
            Expression<Func<PointDeductionRecord, bool>> where = x => x.MallID == mallId && x.RuleID == ruleId;
            if (CardId.HasValue)
            {
                where = where.And(x => x.MallCardTypeID == CardId.Value);
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                where = where.And(x => x.Mobile.Contains(Mobile));
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                where = where.And(x => x.CardNo.Contains(CardNo));
            }
            if (begin.HasValue && end.HasValue)
            {
                where = where.And(x => x.CreateTime >= begin && x.CreateTime < end);
            }
            var list = await PointDeductionRecordRepostory.GetListAsync(where);
            return list.Select(x => new PointDeductionRecordExport()
            {
                Amount = x.Amount,
                CardNo = x.CardNo,
                ConsumeOrderNo = x.ConsumeOrderNo,
                CreateTime = x.CreateTime,
                DeductionAmount = x.DeductionAmount,
                ID = x.ID,
                IsReturn = x.IsReturn,
                MallCardTitle = x.MallCardTitle,
                MallCardTypeID = x.MallCardTypeID,
                MallID = x.MallID,
                MallName = x.MallName,
                Mobile = x.Mobile,
                NickName = x.NickName,
                RuleID = x.RuleID,
                RuleName = rule?.ActivityName,
                ShopID = x.ShopID,
                ShopName = x.ShopName,
                TradeSerialNo = x.TradeSerialNo,
                UID = x.UID,
                UseBonus = x.UseBonus

            }).ToList();
        }
    }
}
