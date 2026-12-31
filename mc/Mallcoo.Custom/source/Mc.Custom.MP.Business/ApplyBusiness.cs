using Mc.Custom.Entity.Apply;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ApplyBusiness
    {
        private static ApplyRepository applyMessageRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ApplyRepository>(); }
        }

        private static ApplyConfigRepository applyConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ApplyConfigRepository>(); }
        }

        #region Apply配置表操作

        public static async Task UpdateConfig(ApplyConfig applyConfig)
        {
            await applyConfigRepository.UpdateOneAsync(e => e.ID == applyConfig.ID, applyConfig);
        }

        public static async Task InsertConfig(ApplyConfig model)
        {
            await applyConfigRepository.InsertAsync(model);
        }

        /// <summary>
        /// 查询 商场 报名配置信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<ApplyConfig> GetApplyConfig(long mallid, long activityID)
        {
            var filter = ApplyConfigRepository.Filter.Where(e => e.MallID == mallid && e.ID == activityID);
            return await applyConfigRepository.GetAsync(filter);
        }

        /// <summary>
        /// 查询商场 所有报名配置信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<List<ApplyConfig>> GetMallActivitieApply(long mallid)
        {
            var filter = ApplyConfigRepository.Filter.Where(e => e.MallID == mallid);
            var sort = ApplyConfigRepository.Sort.Descending(e => e.UpdateTime);
            return await applyConfigRepository.GetListAsync(filter, sort: sort);
        }

        #endregion

        #region Apply信息表操作

        public static async Task UpdateApplyMessage(ApplyMessage applyMessage)
        {
            await applyMessageRepository.UpdateOneAsync(e => e.ID == applyMessage.ID, applyMessage);
        }

        public static async Task InsertApplyMessage(ApplyMessage model)
        {
            await applyMessageRepository.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<ApplyMessage>>> GetApplyMessage(long mallId, DateTime? startTime, DateTime? endTime, long? userid, string activityid, string mobile, int pageIndex = 0, int pageSize = 10)
        {

            var filter = ApplyRepository.Filter.Where(e => e.MallID == mallId);

            if (!string.IsNullOrEmpty(mobile))
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Where(e => e.Mobile == mobile));
            }
            if (userid.HasValue)
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Where(e => e.UserID == userid));
            }
            if (!string.IsNullOrEmpty(activityid))
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Where(e => e.ActivityID == activityid));
            }
            if (startTime.HasValue)
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Gte(e => e.CreateTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Lte(e => e.CreateTime, endtime));
            }

            var sort = ApplyRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await applyMessageRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<ApplyMessage>>(0, allList);
            }

            var list = await applyMessageRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await applyMessageRepository.CountAsync(filter);

            return new Tuple<long, List<ApplyMessage>>(count, list);


        }


        /// <summary>
        /// 总条数
        /// </summary>
        /// <returns></returns>

        public static async Task<long> GetCount(long mallId, DateTime? startTime, DateTime? endTime, long? userid, string mobile)
        {
            var filter = ApplyRepository.Filter.Where(e => e.MallID == mallId);

            if (!string.IsNullOrEmpty(mobile))
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Where(e => e.Mobile == mobile));
            }
            if (userid.HasValue)
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Where(e => e.UserID == userid));
            }
            if (startTime.HasValue)
            {
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Gte(e => e.CreateTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                filter = ApplyRepository.Filter.And(filter, ApplyRepository.Filter.Lte(e => e.CreateTime, endtime));
            }
            var count = await applyMessageRepository.CountAsync(filter);

            return count;
        }

        #endregion



    }
}
