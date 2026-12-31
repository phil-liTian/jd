using Mc.ClientUser.BaseRepository.ElasticSearch;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class GradeRecordRepo_ES : ClientUserBaseRepository_ES<GradeRecord, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GradeRecord>,long>> GetList(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetQueryContainer(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype,cardTypeBeforeID,cardTypeAfterID);

            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.CreateTime, sortType: SortOrder.Descending);

            //count = await CountAsync(filter);

            return new Tuple<List<GradeRecord>, long>(data.Item2, data.Item1);
        }

        public async Task<Tuple<List<GradeRecord>, long>> GetListExport(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int pageSize = 10,long? id=null)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype,cardTypeBeforeID,cardTypeAfterID,id);
            }
            else
            {
                filter = GetQueryContainer(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype,cardTypeBeforeID, cardTypeAfterID, null);
            }

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<GradeRecord>, long>(data.Item2, data.Item1);
        }

        private QueryContainer GetQueryContainer(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, long? id=null)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.MallID), Value = mallID.Value });
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.CardNo) + _keyword, Value = cardno });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.Mobile) + _keyword, Value = mobile });
            }
            if (gradetimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(GradeRecord.CreateTime), GreaterThanOrEqualTo = gradetimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (gradetimeEnd.HasValue)
            {
                var endtime = gradetimeEnd.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(GradeRecord.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (gradetype.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.GradeType), Value = gradetype.Value });
            }
            if (cardTypeBeforeID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.CardTypeBeforeID), Value = cardTypeBeforeID.Value });
            }
            if (cardTypeAfterID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.CardTypeAfterID), Value = cardTypeAfterID.Value });
            }

            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(GradeRecord.ID), LessThan = id.Value.ToString() });
            }
            //filterList.Add(Filter.Eq(x => x.IsCreatCard, false));
            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.IsCreatCard), Value =false });
            //var q = new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.IsRecalculateCreate), Value = true });
            allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { new QueryContainer(new TermQuery() { Field = nameof(GradeRecord.IsRecalculateCreate), Value = true }) } });
            //filterList.Add(Filter.Ne(x => x.IsRecalculateCreate, true));
            //var filter = Filter.And(filterList);

            return allQuery;
        }
    }
}
