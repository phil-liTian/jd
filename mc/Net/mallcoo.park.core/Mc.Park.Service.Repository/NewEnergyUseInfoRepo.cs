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
    /// 新能源用户记录表
    /// </summary>
    public class NewEnergyUseInfoRepo : BaseRepository<NewEnergyUseInfo, string>
    {
        public NewEnergyUseInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取该日使用数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<long> GetUseNumber(long mallID, long parkID, long uid, string UUID, string palteNo, CarType carType, DateTime? createTime = null, DateTime? useResetTime = null)
        {
            var filter = GetFilterUse(mallID, parkID, uid, UUID, palteNo, carType, createTime, useResetTime);
            return await CountAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<NewEnergyUseInfo> GetFilterUse(long mallID, long parkID, long uid, string UUID, string palteNo, CarType carType, DateTime? createTime = null, DateTime? useResetTime = null)
        {
            List<FilterDefinition<NewEnergyUseInfo>> filterList = new List<FilterDefinition<NewEnergyUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiID == parkID && x.CarType == carType && x.Status == Status.Freezed));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID && UUID != null && UUID != ""));
            }
            if (createTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Value));
            if (useResetTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= useResetTime));
            var filter = Filter.And(filterList);
            return filter;
        }
         
        /// <summary>
        /// 获取可用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<NewEnergyUseInfo> GetModel (long mallID, long parkID, long uid, string UUID, string plateNo, CarType carType)
        {
            var filter = GetModelFilter(mallID, parkID, uid, UUID, plateNo, carType);
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<NewEnergyUseInfo> GetModelFilter(long mallID, long parkID, long uid, string UUID, string plateNo, CarType carType)
        {
            List<FilterDefinition<NewEnergyUseInfo>> filterList = new List<FilterDefinition<NewEnergyUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiID == parkID && x.CarType == carType && x.Status == Status.Normal));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID && UUID != null && UUID != ""));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


    }
}
