using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class GradeRecordRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<GradeRecord, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GradeRecord>> GetList(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GradeRecord>, long>> GetTupleList(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);

            return new Tuple<List<GradeRecord>, long>(list, count);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID)
        {
            var filter = GetFilter(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<GradeRecord> GetFilter(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, long? id = null)
        {
            List<FilterDefinition<GradeRecord>> filterList = new List<FilterDefinition<GradeRecord>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (gradetimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreateTime, gradetimeStart.Value));
            }
            if (gradetimeEnd.HasValue)
            {
                var endtime = gradetimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lt(x => x.CreateTime, endtime));
            }
            if (gradetype.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GradeType, gradetype.Value));
            }
            if (cardTypeBeforeID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CardTypeBeforeID, cardTypeBeforeID.Value));
            }
            if (cardTypeAfterID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CardTypeAfterID, cardTypeAfterID.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            filterList.Add(Filter.Eq(x => x.IsCreatCard, false));
            filterList.Add(Filter.Ne(x => x.IsRecalculateCreate, true));
            var filter = Filter.And(filterList);

            return filter;
        }

        public async Task<GradeRecord> GetGradeRecord(long? mallId, long? userId, long? cardTypeID, DateTime? createTime = null)
        {
            List<FilterDefinition<GradeRecord>> filterList = new List<FilterDefinition<GradeRecord>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallID, mallId.Value));
            }
            if (userId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.UserID, userId.Value));
            }
            if (cardTypeID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CardTypeAfterID, cardTypeID.Value));
            }
            if (createTime.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.CreateTime, createTime.Value));
            }

            filterList.Add(Filter.Ne(t => t.IsInvalid, true));
            var filter = Filter.And(filterList);
            var grade = await GetAsync(filter, null, Sort.Descending(t => t.CreateTime).Descending(t => t.IsRecalculateCreate), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            return grade;
        }

        public async Task<List<GradeRecord>> GetListExport(long? mallID, string cardno, string mobile, DateTime? gradetimeStart, DateTime? gradetimeEnd, GradeType? gradetype, long? cardTypeBeforeID, long? cardTypeAfterID, int pageSize = 10, long? id = null)
        {

            FilterDefinition<GradeRecord> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, id);
            }
            else
            {
                filter = GetFilter(mallID, cardno, mobile, gradetimeStart, gradetimeEnd, gradetype, cardTypeBeforeID, cardTypeAfterID, null);
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取手动调整的等级变更记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<GradeRecord> GetManualAdjustGradeRecord(long? mallId, long? userId, long? cardTypeID, DateTime? createTime = null)
        {
            List<FilterDefinition<GradeRecord>> filterList = new List<FilterDefinition<GradeRecord>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallID, mallId.Value));
            }
            if (userId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.UserID, userId.Value));
            }
            if (cardTypeID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CardTypeAfterID, cardTypeID.Value));
            }
            if (createTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.CreateTime, createTime.Value));
            }

            filterList.Add(Filter.Ne(t => t.GradeChangeType, GradeChangeType.AutoGrade));
            filterList.Add(Filter.Ne(t => t.IsInvalid, true));
            var filter = Filter.And(filterList);
            var grade = await GetAsync(filter, null, Sort.Descending(t => t.CreateTime).Descending(t => t.IsRecalculateCreate), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            return grade;
        }

        /// <summary>
        /// 获取时间段后的等级变更记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<GradeRecord> GetGteDateAfterGradeRecord(long? mallId, long? userId, long? cardTypeID, DateTime? createTime = null)
        {
            List<FilterDefinition<GradeRecord>> filterList = new List<FilterDefinition<GradeRecord>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallID, mallId.Value));
            }
            if (userId.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.UserID, userId.Value));
            }
            if (cardTypeID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CardTypeAfterID, cardTypeID.Value));
            }
            if (createTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.CreateTime, createTime.Value));
            }

            //filterList.Add(Filter.Ne(t => t.IsInvalid, true));
            var filter = Filter.And(filterList);
            var grade = await GetAsync(filter, null, Sort.Descending(t => t.CreateTime).Descending(t => t.IsRecalculateCreate), readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            return grade;
        }
        /// <summary>
        /// 获取指定时间的会员卡级
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserID"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public async Task<long> GetCardTypeIDByTime(long MallID, long UserID, DateTime time, long mallCardTypeID)
        {
            long cardTypeID = mallCardTypeID;
            var gradeRecordList1 = await GetListAsync(g => g.MallID == MallID &&
                                                                          g.IsRecalculateCreate != true &&
                                                                          g.IsCreatCard != true &&
                                                                          g.UserID == UserID &&
                                                                          g.CreateTime < time,
               sortExp: s => s.CreateTime,
               sortType: SortType.Descending,
               limit: 1);

            if (gradeRecordList1?.Count > 0)
            {
                cardTypeID = gradeRecordList1[0].CardTypeAfterID;
            }
            else
            {
                var gradeRecordList2 = await GetListAsync(g => g.MallID == MallID &&
                                                                               g.IsRecalculateCreate != true &&
                                                                               g.IsCreatCard != true &&
                                                                               g.UserID == UserID &&
                                                                               g.CreateTime >= time,
                    sortExp: s => s.CreateTime,
                    sortType: SortType.Ascending,
                    limit: 1);

                if (gradeRecordList2?.Count > 0)
                {
                    cardTypeID = gradeRecordList2[0].CardTypeBeforeID;
                }
            }

            return cardTypeID;
        }
    }
}
