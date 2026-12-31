using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 会员pro使用记录
    /// </summary>
    public class MemberProRightsLogRepo : BaseRepository<MemberProRightsLog, string>
    {
        public MemberProRightsLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<MemberProRightsLog> GetModel(long mallID, long parkID, long uid)
        {
            var filter = GetFilter(mallID, parkID, uid);
            var model = await GetAsync(filter, null, Sort.Ascending(x => x.CreateTime));
            return model;
        }

        public FilterDefinition<MemberProRightsLog> GetFilter(long mallID, long parkID, long uid, Status status = Status.Normal)
        {
            List<FilterDefinition<MemberProRightsLog>> filterList = new List<FilterDefinition<MemberProRightsLog>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.UID == uid && x.Status == status && !x.IsSendByOther));

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 获取指定日期使用次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<long> GetUseNumber(long mallID, long parkID, long uid, DateTime startTime, DateTime endTime)
        {
            var filter = GetFilterUse(mallID, parkID, uid, startTime, endTime);
            return await CountAsync(filter: filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<MemberProRightsLog> GetFilterUse(long mallID, long parkID, long uid, DateTime startTime, DateTime endTime)
        {
            List<FilterDefinition<MemberProRightsLog>> filterList = new List<FilterDefinition<MemberProRightsLog>>();

            filterList.Add(Filter.Where(x => x.UID == uid && x.MallID == mallID && x.ParkID == parkID && x.Status == Status.Freezed));

            filterList.Add(Filter.Where(x => x.CreateTime >= startTime));
            filterList.Add(Filter.Where(x => x.CreateTime <= endTime));
            
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
