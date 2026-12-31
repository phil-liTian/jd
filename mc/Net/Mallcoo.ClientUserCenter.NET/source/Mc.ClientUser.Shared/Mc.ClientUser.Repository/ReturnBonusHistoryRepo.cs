using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    public class ReturnBonusHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ReturnBonusHistory, long>
    {
        /// <summary>
        /// 退积分历史列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="returnBonusStartTime"></param>
        /// <param name="returnBonusEndTime"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ReturnBonusHistory>> GetList(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", bool? bonusNeedDifference=null, SyncState? bonusSyncState=null, Status? status=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, null);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<Tuple<List<ReturnBonusHistory>, long>> GetTupleList(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", bool? bonusNeedDifference = null, SyncState? bonusSyncState = null, Status? status = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, null);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            long count = await CountAsync(filter);
            return new Tuple<List<ReturnBonusHistory>, long>(list, count);
        }

        /// <summary>
        /// 获取退积分历史数量（count）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="returnBonusStartTime"></param>
        /// <param name="returnBonusEndTime"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId = null, DateTime? tradeStartTime = null, DateTime? tradeEndTime = null, DateTime? returnBonusStartTime = null, DateTime? returnBonusEndTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "",bool? bonusNeedDifference = null, SyncState? bonusSyncState = null, Status? status = null)
        {
            var filter = GetFilter(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName,bonusNeedDifference,bonusSyncState,status, null);
            var count = await CountAsync(filter);
            return count;
        }

        public async Task<List<ReturnBonusHistory>> GetListExport(long? mallId, DateTime? tradeStartTime, DateTime? tradeEndTime, DateTime? returnBonusStartTime, DateTime? returnBonusEndTime, string mobile, string cardNo, string tradeSerialNo, string shopName, bool? bonusNeedDifference, SyncState? bonusSyncState, Status? status, int pageSize, long? id)
        {
            FilterDefinition<ReturnBonusHistory> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, id.Value);
            }
            else
            {
                filter = GetFilter(mallId, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);

            return list;
        }

        public FilterDefinition<ReturnBonusHistory> GetFilter(long? mallId, DateTime? tradeStartTime, DateTime? tradeEndTime, DateTime? returnBonusStartTime, DateTime? returnBonusEndTime, string mobile, string cardNo, string tradeSerialNo, string shopName, bool? bonusNeedDifference, SyncState? bonusSyncState, Status? status, long? id)
        {
            List<FilterDefinition<ReturnBonusHistory>> filterList = new List<FilterDefinition<ReturnBonusHistory>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (tradeStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, tradeStartTime.Value));
            }
            if (tradeEndTime.HasValue)
            {
                var endtime = tradeEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.TradeTime, endtime));
            }
            if (returnBonusStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, returnBonusStartTime.Value));
            }
            if (returnBonusEndTime.HasValue)
            {
                var endtime = returnBonusEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            if (bonusNeedDifference.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsBonusNeedDifference, bonusNeedDifference.Value));
            }
            if (bonusSyncState.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.BonusSyncState, bonusSyncState.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
