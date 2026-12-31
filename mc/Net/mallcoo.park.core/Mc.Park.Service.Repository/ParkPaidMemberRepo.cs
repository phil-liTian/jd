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
    /// 付费会员
    /// </summary>
    public class ParkPaidMemberRepo : BaseRepository<Entity.ParkPaidMember, string>
    {
        public ParkPaidMemberRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取该日使用次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<int> GetUseNumber(long mallID, long uID, DateTime createTime, Enum.Status status = Enum.Status.Normal)
        {
            var filter = GetFilter(mallID, uID, createTime, status);
            var list = await GetListAsync(filter: filter);
            return list.Count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkPaidMember> GetFilter(long mallID, long uID, DateTime createTime, Enum.Status status = Enum.Status.Normal)
        {
            List<FilterDefinition<Entity.ParkPaidMember>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkPaidMember>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uID));
            filterList.Add(Filter.Where(x => x.Status == status));
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
