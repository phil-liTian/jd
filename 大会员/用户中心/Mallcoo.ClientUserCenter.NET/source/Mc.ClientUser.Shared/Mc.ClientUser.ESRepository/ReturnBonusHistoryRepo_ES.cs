using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.ESRepository
{
    public class ReturnBonusHistoryRepo_ES : ClientUserBaseRepository_ES<ReturnBonusHistory, long>
    {
        public async Task<Tuple<List<ReturnBonusHistory>, long>> GetList(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", bool? bonusNeedDifference = null, SyncState? bonusSyncState = null, Mc.Mall.Enum.Status? status = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetQueryContainer(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status);
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<ReturnBonusHistory>, long>(data.Item2, data.Item1);
        }

        public async Task<Tuple<List<ReturnBonusHistory>, long>> GetListExport(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", bool? bonusNeedDifference = null, SyncState? bonusSyncState = null, Mc.Mall.Enum.Status? status = null, int pageSize = 2000, long? id = null)
        {
            var filter = GetQueryContainer(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, id);

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<ReturnBonusHistory>, long>(data.Item2, data.Item1);
        }

        public QueryContainer GetQueryContainer(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", bool? bonusNeedDifference = null, SyncState? bonusSyncState = null, Mc.Mall.Enum.Status? status = null, long? id = null)
        {
            QueryContainer allQuery = new QueryContainer();

            if (mallId.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.MallID), Value = mallId.Value });
            }

            if (tradeStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ReturnBonusHistory.TradeTime), GreaterThanOrEqualTo = tradeStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (tradeEndTime.HasValue)
            {
                var endtime = tradeEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ReturnBonusHistory.TradeTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (returnBonusStartTime.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ReturnBonusHistory.CreateTime), GreaterThanOrEqualTo = returnBonusStartTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (returnBonusEndTime.HasValue)
            {
                var endtime = returnBonusEndTime.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ReturnBonusHistory.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.Mobile) + _keyword, Value = mobile });
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.CardNo) + _keyword, Value = cardNo });
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.TradeSerialNo) + _keyword, Value = tradeSerialNo });
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(ReturnBonusHistory.ShopName) + _keyword, Value = "*" + shopName + "*" });
            }

            if (bonusNeedDifference.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.IsBonusNeedDifference), Value = bonusNeedDifference.Value });
            }
            if (bonusSyncState.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.BonusSyncState), Value = bonusSyncState.Value });
            }
            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ReturnBonusHistory.Status), Value = status.Value });
            }

            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ReturnBonusHistory.ID), LessThan = id.Value.ToString() });
            }

            return allQuery;
        }
    }
}
