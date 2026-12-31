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
    /// 券使用记录
    /// </summary>
    public class ParkCouponLogRepo : BaseRepository<Entity.ParkCouponLog, string>
    {
        public ParkCouponLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取当日使用券集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<List<ParkCouponLog>> GetUseCouponList(long mallID, long parkID, long uID, DateTime createTime)
        {
            var filter = GetFilter(mallID, parkID, uID, createTime);
            return await GetListAsync(filter: filter);
        }

        /// <summary>
        /// 获取该日券使用张数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<int> GetCouponUseNumber(long mallID, long parkID, long uID, DateTime createTime)
        {
            var filter = GetFilter(mallID, parkID, uID, createTime);
            var list = await GetListAsync(filter: filter);
            return list.Count;
        }
        public async Task<int> GetPlateNoCouponUseNumber(long mallID, long parkID, DateTime createTime, string plateNo)
        {
            var filter = GetPlateNoFilter(mallID, parkID, createTime, plateNo);
            var list = await GetListAsync(filter: filter);
            return list.Count;
        }
        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkCouponLog> GetFilter(long mallID, long parkID, long uID, DateTime createTime)
        {
            List<FilterDefinition<Entity.ParkCouponLog>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkCouponLog>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uID));
            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            var filter = Filter.And(filterList);
            return filter;
        }
        public FilterDefinition<ParkCouponLog> GetPlateNoFilter(long mallID, long parkID, DateTime createTime, string plateNo)
        {
            List<FilterDefinition<Entity.ParkCouponLog>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkCouponLog>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
