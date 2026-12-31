using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Survey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Survey
{
    public class AwardRecordRepo : ContentBaseRepository_Mongo<AwardRecord, string>
    {
        public async Task<List<AwardRecord>> GetList(long mallId, long sid, DateTime? StartTime, DateTime? EndTime, string nickName, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(a => a.MallID == mallId && a.SurveyID == sid);
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime <= EndTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(nickName))
                filter = Filter.And(filter, Filter.Where(a => a.NickName == nickName));
            if (!string.IsNullOrWhiteSpace(mobile))
                filter = Filter.And(filter, Filter.Where(a => a.Mobile == mobile));
            if (!string.IsNullOrWhiteSpace(cardNo))
                filter = Filter.And(filter, Filter.Where(a => a.CardNo == cardNo));

            var sort = Sort.Descending(a => a.CreateTime);
            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        public async Task<List<AwardRecord>> GetListExport(long mallId, long sid, DateTime? StartTime, DateTime? EndTime, string nickName, string mobile, string cardNo)
        {
            var filter = Filter.Where(a => a.MallID == mallId && a.SurveyID == sid);
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime <= EndTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(nickName))
                filter = Filter.And(filter, Filter.Where(a => a.NickName == nickName));
            if (!string.IsNullOrWhiteSpace(mobile))
                filter = Filter.And(filter, Filter.Where(a => a.Mobile == mobile));
            if (!string.IsNullOrWhiteSpace(cardNo))
                filter = Filter.And(filter, Filter.Where(a => a.CardNo == cardNo));
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }



        public async Task<long> GetListCount(long mallId, long sid, DateTime? StartTime, DateTime? EndTime, string nickName, string mobile, string cardNo)
        {
            var filter = Filter.Where(a => a.MallID == mallId && a.SurveyID == sid);
            if (StartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime >= StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(a => a.CreateTime <= EndTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(nickName))
                filter = Filter.And(filter, Filter.Where(a => a.NickName == nickName));
            if (!string.IsNullOrWhiteSpace(mobile))
                filter = Filter.And(filter, Filter.Where(a => a.Mobile == mobile));
            if (!string.IsNullOrWhiteSpace(cardNo))
                filter = Filter.And(filter, Filter.Where(a => a.CardNo == cardNo));

            return await CountAsync(filter);
        }

        public async Task AddAward(AwardRecord record)
        {
            await InsertAsync(record);
        }

        public async Task<AwardRecord> Get(long mallId, long surveyID, long uid)
        {
            return await GetAsync(Filter.Where(a => a.MallID == mallId && a.SurveyID == surveyID && a.UID == uid && a.IsAnswered));
        }

        public async Task<AwardRecord> GetByID(string id)
        {
            return await GetAsync(Filter.Where(a => a.ID == id));
        }
    }
}
