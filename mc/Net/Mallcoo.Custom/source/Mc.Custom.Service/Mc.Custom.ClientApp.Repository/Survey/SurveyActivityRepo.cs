using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Survey;
using Mc.Custom.Enum.Survey;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Custom.ClientApp.Repository.Survey.SurveyRecordRepo;

namespace Mc.Custom.ClientApp.Repository.Survey
{
    public class SurveyActivityRepo : CustomBaseRepository_Mongo<SurveyActivity, long>
    {
        /// <summary>
        /// 根据第三方的surveyID和mallid获取问卷活动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<SurveyActivity> GetSurveyActivityByID(long mallid, long surveyID)
        {
            var filter = Filter.Where(e => e.ID == surveyID&&e.MallID== mallid);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 获取该商场所有的活动
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="surveyID"></param>
        /// <returns></returns>
        public async Task<List<SurveyActivity>> GetSurveyActivityByMallID(long mallid) 
        {
            var now = DateTime.Now;
            var filter = Filter.Where(e => e.MallID == mallid&&e.Status== SurveyStatus.OnLine&&e.StartTime<= now&&e.EndTime>=now);
            return await GetListAsync(filter);
        }

        public async Task<List<SurveyActivity>> GetSurveyActivityByActivityIds(long mallid,List<long> activityIds)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(e => e.MallID == mallid && e.Status == SurveyStatus.OnLine && e.StartTime <= now && e.EndTime >= now && activityIds.Contains(e.ID));
            return await GetListAsync(filter);
        }
    }

    public class SurveyRecordRepo : CustomBaseRepository_Mongo<SurveyRecord, long>
    {
        /// <summary>
        /// 根据编号判断是否存在
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="SurveyNo"></param>
        /// <returns></returns>
        public async Task<SurveyRecord> GetSurveyRecordBySurveyNo(long mallid, string SurveyNo)
        {
            var filter = Filter.Where(e => e.SurveyNo == SurveyNo && e.MallID == mallid);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 获取答过题的用户
        /// </summary>
        /// <returns></returns>
        public  List<GroupActivity> GetJoinActivtiyIdByUserId(long mallid,long userId, List<long> ids)
        {
            return Database.GetCollection<SurveyRecord>("SurveyRecord").Aggregate()
          .Match(Filter.Where(x => mallid == x.MallID && x.SurveyUID == userId && ids.Contains(x.ActivityID)))
          .Group(
              r => r.ActivityID,
              g => new GroupActivity()
              {
                  ActivityID = g.Select(x => x.ActivityID).First(),
                  Count = g.Count()
              }
          ).ToList();
        }
        /// <summary>
        /// 获取活动答题数量
        /// </summary>
        /// <param name="topicId"></param>
        /// <returns></returns>
        public List<GroupActivity> GetRecordCountByActivityId(List<long> ids)
        {
             return   Database.GetCollection<SurveyRecord>("SurveyRecord").Aggregate()
           .Match(Filter.Where(x => ids.Contains(x.ActivityID)))
           .Group(
               r => r.ActivityID,
               g => new GroupActivity(){
                   ActivityID= g.Select(x => x.ActivityID).First(),
                   Count=g.Count()
               }
           ).ToList();
        }

        public class GroupActivity {
            public long  ActivityID { get; set; }
            public long  Count { get; set; }

        }
    }
}
