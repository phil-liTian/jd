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
    /// 停车场
    /// </summary>
    public class ParkRepo : BaseRepository<Entity.Park, long>
    {
        public ParkRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        /// <summary>        
        /// 车场列表       
        /// </summary>        
        /// <param name="mallID"></param>        
        /// <returns></returns>        
        public Task<List<Entity.Park>> getParkList(long mallID)
        {
            var filter = GetFilter(mallID);
            return GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        public FilterDefinition<Entity.Park> GetFilter(long mallId)
        {
            List<FilterDefinition<Entity.Park>> filterList = new List<FilterDefinition<Entity.Park>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <returns></returns>
        public Task<List<Entity.Park>> ParkList()
        {

            return GetListAsync(x => x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<List<Entity.Park>> ParkList(long mallID)
        {

            return GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<Entity.Park> ParkList(long mallID, string parkCode)
        {

            return GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 车场详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Task<Entity.Park> ParkDetail(long parkID)
        {
            return GetAsync(x => x.ID == parkID && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 返回状态正常车场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public Task<Entity.Park> ParkExist(long mallID, long parkID)
        {
            return GetAsync(x => x.MallID == mallID && x.ID == parkID && x.Status == Enum.Status.Normal);
        }


        /// <summary>        
        /// 根据车场ID获取对应车场名称       
        /// </summary>        
        /// <param name="parkID"></param>        
        /// <returns></returns>        
        public Task<Entity.Park> getParkInfo(long parkID)
        {
            var projection = Projection.Include(x => x.ParkName);
            var filter = GetParkInfoFilter(parkID);
            return GetAsync(filter, projection, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// ParkInfoFilter
        /// </summary>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public FilterDefinition<Entity.Park> GetParkInfoFilter(long parkID)
        {
            List<FilterDefinition<Entity.Park>> filterList = new List<FilterDefinition<Entity.Park>>();
            filterList.Add(Filter.Where(x => x.ID == parkID));
            filterList.Add(Filter.Where(x => x.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>        
        /// 根据车场ID获取对应支付宝车场ID       
        /// </summary>        
        /// <param name="parkID"></param>        
        /// <returns></returns>        
        public Task<Entity.Park> getParkThirdPayParkID(long parkID)
        {
            var projection = Projection.Include(x => x.ThirdPayParkID);
            var filter = GetParkInfoFilter(parkID);
            return GetAsync(filter, projection, Sort.Descending(x => x.CreateTime));
        }

    }
}
