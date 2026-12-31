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
    /// 出入场记录表
    /// </summary>
    public class EnterInfoRepo : BaseRepository<Entity.EnterInfo, string>
    {
        public EnterInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取入场信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="carStatus"></param>
        /// <returns></returns>
        public async Task<EnterInfo> GetEnterInfo(long mallID, long parkID, string plateNo, int carStatus = 1)
        {
            var filter = GetFilter(mallID, parkID, plateNo, carStatus);
            var enterInfo = await GetAsync(filter: filter,sort:new ObjectSortDefinition<EnterInfo>(new { }).Descending(x => x.ID));
            return enterInfo;
        }

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="carStatus"></param>
        /// <returns></returns>
        public async Task<bool> Exist(long mallID, long parkID, string plateNo, int carStatus = 1)
        {
            var filter = GetFilter(mallID, parkID, plateNo, carStatus);
            //var list = await GetListAsync(filter: filter);

            //if (list.Count > 0)
            //    return true;
            //return false;
            var count = await CountAsync(filter: filter);
            return (count > 0);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.EnterInfo> GetFilter(long mallID, long parkID, string plateNo, int carStatus)
        {
            List<FilterDefinition<Entity.EnterInfo>> filterList = new List<FilterDefinition<Mc.Park.Entity.EnterInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            if(parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            filterList.Add(Filter.Where(x => x.CarStatus == carStatus));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
