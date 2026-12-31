using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nest;

namespace Mc.ClientUser.Repository
{
    public class ConsBonusHistoryRepo_ES : ClientUserBaseRepository_ES<ConsBonusHistory, long>
    {
        /// <summary>
        /// 消费积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ConsBonusHistory>, long>> GetList(int consBonusOrigin, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null,double? amountStart= null,double? amountEnd=null, int? cardtypeid=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetQueryContainer(mallId, startTime, endTime, mobile, cardNo, tradeSerialNo, shopName, payType, consBonusOrigin, bonusVerifyStatus, createStartTime, createEndTime, dataStatus,amountStart,amountEnd,cardtypeid);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<ConsBonusHistory>, long>(data.Item2, data.Item1);
        }

        public async Task<Tuple<List<ConsBonusHistory>, long>> GetListExport(int consBonusOrigin, long? mallId, DateTime? startTime, DateTime? endTime, string mobile, string cardNo, string tradeSerialNo, string shopName, Enum.PayType? payType, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null, double? amountStart = null, double? amountEnd = null, int? cardtypeid=null, int pageSize = 2000, long? id = null)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallId, startTime, endTime, mobile, cardNo, tradeSerialNo, shopName, payType, consBonusOrigin, bonusVerifyStatus, createStartTime, createEndTime, dataStatus,amountStart,amountEnd,cardtypeid, id);
            }
            else
            {
                filter = GetQueryContainer(mallId, startTime, endTime, mobile, cardNo, tradeSerialNo, shopName, payType, consBonusOrigin, bonusVerifyStatus, createStartTime, createEndTime, dataStatus, amountStart, amountEnd,cardtypeid, null);
            }

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<ConsBonusHistory>, long>(data.Item2, data.Item1);
        }

        public QueryContainer GetQueryContainer(long? mallId, DateTime? startTime, DateTime? endTime, string mobile, string cardNo, string tradeSerialNo, string shopName, Enum.PayType? payType, int consBonusOrigin = -1, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null, double? amountStart = null, double? amountEnd = null, int? cardtypeid=null, long? id = null)
        {
            QueryContainer allQuery = new QueryContainer();

            if (mallId.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.MallID), Value = mallId.Value });
            }

            if (startTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.TradeTime), GreaterThanOrEqualTo = startTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (endTime.HasValue)
            {
                //2021-6-28 消费时间修改为可以选择时分，所以不需要再加一天减一秒
                //var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                var endtime = endTime.Value;
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.TradeTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.Mobile) + _keyword, Value = mobile });
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.CardNo) + _keyword, Value = cardNo });
            }

            if (consBonusOrigin > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.ConsBonusOrigin), Value = (Mc.ClientUser.Enum.ConsBonusOrigin)consBonusOrigin });
            }

            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.TradeSerialNo) + _keyword, Value = tradeSerialNo });
            }

            if (!string.IsNullOrEmpty(shopName))
            {
                //shopName.Replace("+", "\\+");
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(ConsBonusHistory.ShopName) + _keyword, Value = "*" + shopName + "*" });
                //filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }

            if (payType.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.PayType), Value = payType.Value });
            }

            if (createStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.CreateTime), GreaterThanOrEqualTo = createStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (createEndTime.HasValue)
            {
                var endtime = createEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == Enum.BonusVerifyStatus.Normal)
                {
                    QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(ConsBonusHistory.AuditStatus) });
                    QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = null });
                    QueryContainer sq = new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = Enum.BonusVerifyStatus.Normal });
                    //!existsq为不存在AuditStatus字段的数据
                    QueryContainer msq = mq || sq || !existsq;
                    allQuery = allQuery && msq;
                }
                else
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = bonusVerifyStatus.Value });
                }
            }
            if (dataStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.DataStatus), Value = dataStatus.Value });

                QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(ConsBonusHistory.AuditStatus) });
                QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = null });
                QueryContainer sq = new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = Mc.ClientUser.Enum.BonusVerifyStatus.Normal });
                QueryContainer dq = new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.AuditStatus), Value = Mc.ClientUser.Enum.BonusVerifyStatus.Verified });
                //!existsq为不存在AuditStatus字段的数据
                QueryContainer msq = mq || sq || dq || !existsq;
                allQuery = allQuery && msq;
            }

            if (amountStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Amount), GreaterThanOrEqualTo = amountStart.Value.ToString() });
            }
            if (amountEnd.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Amount), LessThanOrEqualTo = amountEnd.Value.ToString() });
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.ID), LessThan = id.Value.ToString() });
            }
            if (cardtypeid.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.CardTypeID), Value = cardtypeid.Value });
            }

            return allQuery;
        }

        #region 消费积分审计
        public async Task<Tuple<List<ConsBonusHistory>, long>> GetAuditList(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, DateTime? consumeStartTime = null, DateTime? consumeEndTime = null, double? maxAmount = null, double? minAmount = null, double? maxBonus = null, double? minBonus = null, List<Enum.ConsBonusOrigin> consBonusOrigin = null, List<long> shopIDList = null, int pageSize = 10, long? id = null)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetAuditQueryContainer(mallId, bonusStartTime, bonusEndTime, consumeStartTime, consumeEndTime, maxAmount, minAmount, maxBonus, minBonus, consBonusOrigin, shopIDList, id);
            }
            else
            {
                filter = GetAuditQueryContainer(mallId, bonusStartTime, bonusEndTime, consumeStartTime, consumeEndTime, maxAmount, minAmount, maxBonus, minBonus, consBonusOrigin, shopIDList, null);
            }
            ////includes
            //SourceFilterDescriptor<ConsBonusHistory> sourceFilter = new SourceFilterDescriptor<ConsBonusHistory>();
            //sourceFilter.Includes(ic => ic.Fields(fd => fd.ID));
            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);
            //var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending,includeFieldFunc:sc=> sourceFilter);
            //var data = await base.GetListAsync(limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending, includeFieldFunc: sc => sourceFilter);
            return new Tuple<List<ConsBonusHistory>, long>(data.Item2, data.Item1);
        }

        public QueryContainer GetAuditQueryContainer(long? mallId = null, DateTime? bonusStartTime = null, DateTime? bonusEndTime = null, DateTime? consumeStartTime = null, DateTime? consumeEndTime = null, double? maxAmount = null, double? minAmount = null, double? maxBonus = null, double? minBonus = null, List<Enum.ConsBonusOrigin> consBonusOriginList = null, List<long> shopIDList = null, long? id = null)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallId.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsBonusHistory.MallID), Value = mallId.Value });
            }
            if (bonusStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.CreateTime), GreaterThanOrEqualTo = bonusStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (bonusEndTime.HasValue)
            {
                var endtime = bonusEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (consumeStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.TradeTime), GreaterThanOrEqualTo = consumeStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (consumeEndTime.HasValue)
            {
                var endtime = consumeEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.TradeTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (minAmount.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Amount), GreaterThanOrEqualTo = minAmount.Value.ToString() });
            }
            if (maxAmount.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Amount), LessThanOrEqualTo = maxAmount.Value.ToString() });
            }
            if (minBonus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Bonus), GreaterThanOrEqualTo = minBonus.Value.ToString() });
            }
            if (maxBonus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.Bonus), LessThanOrEqualTo = maxBonus.Value.ToString() });
            }
            if (consBonusOriginList?.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(ConsBonusHistory.ConsBonusOrigin), Terms = consBonusOriginList.ConvertAll(x => (object)x) });
            }
            if (shopIDList?.Count > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermsQuery() { Field = nameof(ConsBonusHistory.ShopID), Terms = shopIDList.ConvertAll(x => (object)x) });
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsBonusHistory.ID), LessThan = id.Value.ToString() });
            }

            return allQuery;
        }
        #endregion
    }
}
