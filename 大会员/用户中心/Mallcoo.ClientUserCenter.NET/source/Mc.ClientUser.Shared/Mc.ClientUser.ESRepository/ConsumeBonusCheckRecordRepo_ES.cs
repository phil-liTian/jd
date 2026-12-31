using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.ESRepository
{
    public class ConsumeBonusCheckRecordRepo_ES : ClientUserBaseRepository_ES<ConsumeBonusCheckRecord, long>
    {
        /// <summary>
        /// 消费积分核查记录列表（pager）
        /// </summary>
        public async Task<Tuple<List<ConsumeBonusCheckRecord>, long>> GetList(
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
            int pageIndex = 1,
            int pageSize = 10,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            var filter = GetQueryContainer(mallID, checkStatus, consBonusOrigin, cardNo, mobile, tradeSerialNo, shopName, tradeTimeStart, tradeTimeEnd, createTimeStart, createTimeEnd, null, userID, shopID, processingOnly);
            int skip = (pageIndex - 1) * pageSize;
            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.CreateTime, sortType: SortOrder.Descending);
            return new Tuple<List<ConsumeBonusCheckRecord>, long>(data.Item2, data.Item1);
        }

        /// <summary>
        /// 消费积分核查记录导出（ID 游标分页，id=null 取首页/计数）
        /// </summary>
        public async Task<Tuple<List<ConsumeBonusCheckRecord>, long>> GetListExport(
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
            int pageSize = 2000,
            long? id = null,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            var filter = GetQueryContainer(mallID, checkStatus, consBonusOrigin, cardNo, mobile, tradeSerialNo, shopName, tradeTimeStart, tradeTimeEnd, createTimeStart, createTimeEnd, id, userID, shopID, processingOnly);
            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);
            return new Tuple<List<ConsumeBonusCheckRecord>, long>(data.Item2, data.Item1);
        }

        public QueryContainer GetQueryContainer(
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
            long? id = null,
            long userID = 0,
            long shopID = 0,
            bool processingOnly = false)
        {
            QueryContainer allQuery = new QueryContainer();

            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.MallID), Value = mallID });

            if (processingOnly)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.CheckStatus), Value = ConsumeBonusCheckStatus.WaitCheck });
                allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.ReturnProcessing), Value = true })
                    || new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.DiscardProcessing), Value = true }));
            }
            else if (checkStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.CheckStatus), Value = checkStatus.Value });
            }
            if (consBonusOrigin.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.ConsBonusOrigin), Value = consBonusOrigin.Value });
            }
            if (userID > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.UserID), Value = userID });
            }
            if (shopID > 0)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.ShopID), Value = shopID });
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.CardNo) + _keyword, Value = cardNo });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.Mobile) + _keyword, Value = mobile });
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ConsumeBonusCheckRecord.TradeSerialNo) + _keyword, Value = tradeSerialNo });
            }
            if (shopID <= 0 && !string.IsNullOrEmpty(shopName))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(ConsumeBonusCheckRecord.ShopName) + _keyword, Value = "*" + shopName + "*" });
            }
            if (tradeTimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsumeBonusCheckRecord.TradeTime), GreaterThanOrEqualTo = tradeTimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (tradeTimeEnd.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsumeBonusCheckRecord.TradeTime), LessThanOrEqualTo = tradeTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            // CreateTimeStart/End = 补录时间 → RecordCreateTime
            if (createTimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsumeBonusCheckRecord.RecordCreateTime), GreaterThanOrEqualTo = createTimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (createTimeEnd.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsumeBonusCheckRecord.RecordCreateTime), LessThanOrEqualTo = createTimeEnd.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ConsumeBonusCheckRecord.ID), LessThan = id.Value.ToString() });
            }

            return allQuery;
        }
    }
}
