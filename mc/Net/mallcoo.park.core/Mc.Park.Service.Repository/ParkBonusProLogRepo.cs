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
    ///  积分Pro使用日志
    /// </summary>
    public class ParkBonusProLogRepo : BaseRepository<ParkBonusProLog, string>
    {
        public ParkBonusProLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取该日积分使用次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<List<ParkBonusProLog>> GetBonusUserInfo(long mallID, long parkID, long uID, DateTime createTime)
        {
            var filter = GetFilter(mallID, parkID, uID, createTime);
            var list = await GetListAsync(filter: filter, readPreference: ReadPreference.Primary);
            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<ParkBonusProLog> GetFilter(long mallID, long parkID, long uID, DateTime createTime)
        {
           var filterList = new List<FilterDefinition<ParkBonusProLog>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uID));
            filterList.Add(Filter.Where(x => x.ParkID == parkID));
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
