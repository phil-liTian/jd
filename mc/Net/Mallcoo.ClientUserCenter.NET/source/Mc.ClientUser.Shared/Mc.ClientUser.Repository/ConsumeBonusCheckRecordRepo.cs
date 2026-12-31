using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ConsumeBonusCheckRecordRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<ConsumeBonusCheckRecord, long>
    {
        /// <summary>
        /// 列表/导出共用过滤。CreateTimeStart/End 语义为补录时间，滤 RecordCreateTime。
        /// </summary>
        public FilterDefinition<ConsumeBonusCheckRecord> GetFilter(
            long mallID,
            ConsumeBonusCheckStatus? checkStatus,
            ConsBonusOrigin? consBonusOrigin,
            string cardNo,
            string mobile,
            string tradeSerialNo,
            string shopName,
            DateTime? tradeTimeStart,
            DateTime? tradeTimeEnd,
            DateTime? createTimeStart,
            DateTime? createTimeEnd,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            List<FilterDefinition<ConsumeBonusCheckRecord>> filterList = new List<FilterDefinition<ConsumeBonusCheckRecord>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (processingOnly)
            {
                filterList.Add(Filter.Eq(x => x.CheckStatus, ConsumeBonusCheckStatus.WaitCheck));
                filterList.Add(Filter.Or(
                    Filter.Eq(x => x.ReturnProcessing, true),
                    Filter.Eq(x => x.DiscardProcessing, true)));
            }
            else if (checkStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CheckStatus, checkStatus.Value));
            }
            if (consBonusOrigin.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ConsBonusOrigin, consBonusOrigin.Value));
            }
            if (userID > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID));
            }
            if (shopID > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID));
            }
            if (!string.IsNullOrWhiteSpace(cardNo))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            }
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrWhiteSpace(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (shopID <= 0 && !string.IsNullOrWhiteSpace(shopName))
            {
                filterList.Add(Filter.Regex(x => x.ShopName, new BsonRegularExpression(Regex.Escape(shopName), "i")));
            }
            if (tradeTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, tradeTimeStart.Value));
            }
            if (tradeTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.TradeTime, tradeTimeEnd.Value));
            }
            if (createTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.RecordCreateTime, createTimeStart.Value));
            }
            if (createTimeEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.RecordCreateTime, createTimeEnd.Value));
            }
            return Filter.And(filterList);
        }

        public async Task<IEnumerable<ConsumeBonusCheckRecord>> GetListByFilterAsync(FilterDefinition<ConsumeBonusCheckRecord> filter, int pageIndex, int pageSize)
        {
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 同列表筛选下下一条待核查（CreateTime 倒序队列中当前之后；processingOnly 时仅处理中）
        /// </summary>
        public async Task<ConsumeBonusCheckRecord> GetNextWaitCheckAsync(
            long mallID,
            DateTime currentCreateTime,
            long currentId,
            ConsBonusOrigin? consBonusOrigin,
            string cardNo,
            string mobile,
            string tradeSerialNo,
            string shopName,
            DateTime? tradeTimeStart,
            DateTime? tradeTimeEnd,
            DateTime? createTimeStart,
            DateTime? createTimeEnd,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            var baseFilter = GetFilter(
                mallID,
                ConsumeBonusCheckStatus.WaitCheck,
                consBonusOrigin,
                cardNo,
                mobile,
                tradeSerialNo,
                shopName,
                tradeTimeStart,
                tradeTimeEnd,
                createTimeStart,
                createTimeEnd,
                userID,
                shopID,
                processingOnly);
            var cursorFilter = Filter.Or(
                Filter.Lt(x => x.CreateTime, currentCreateTime),
                Filter.And(Filter.Eq(x => x.CreateTime, currentCreateTime), Filter.Lt(x => x.ID, currentId)));
            var filter = Filter.And(baseFilter, cursorFilter, Filter.Ne(x => x.ID, currentId));
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime).Descending(x => x.ID), 1);
            return list != null && list.Count > 0 ? list[0] : null;
        }

        public FilterDefinition<ConsumeBonusCheckRecord> GetProcessingFilter(long mallID)
        {
            return Filter.And(
                Filter.Eq(x => x.MallID, mallID),
                Filter.Eq(x => x.CheckStatus, ConsumeBonusCheckStatus.WaitCheck),
                Filter.Or(
                    Filter.Eq(x => x.ReturnProcessing, true),
                    Filter.Eq(x => x.DiscardProcessing, true)));
        }

        /// <summary>
        /// 核查记录后台导出（ID 游标分页，id=null 取首页）
        /// </summary>
        public async Task<List<ConsumeBonusCheckRecord>> GetListrExcelAsync(
            long mallID,
            ConsumeBonusCheckStatus? checkStatus,
            ConsBonusOrigin? consBonusOrigin,
            string cardNo,
            string mobile,
            string tradeSerialNo,
            string shopName,
            DateTime? tradeTimeStart,
            DateTime? tradeTimeEnd,
            DateTime? createTimeStart,
            DateTime? createTimeEnd,
            int pageSize = 1000,
            long? id = null,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            var filter = GetFilter(mallID, checkStatus, consBonusOrigin, cardNo, mobile, tradeSerialNo, shopName, tradeTimeStart, tradeTimeEnd, createTimeStart, createTimeEnd, userID, shopID, processingOnly);
            if (id.HasValue)
            {
                filter = Filter.And(filter, Filter.Lt(x => x.ID, id.Value));
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }
    }
}
