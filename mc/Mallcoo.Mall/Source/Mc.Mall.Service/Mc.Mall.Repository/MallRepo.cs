using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    public class MallRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall, long>
    {
        public async Task<List<Mc.Mall.Entity.Mall>> GetList(List<long> mallIDList, string city, Mc.Mall.Enum.Status? status, string keywords, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallIDList, city, status, keywords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(List<long> mallIDList, string city, Mc.Mall.Enum.Status? status, string keywords, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallIDList, city, status, keywords);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Mc.Mall.Entity.Mall> GetFilter(List<long> mallIDList, string city, Mc.Mall.Enum.Status? status, string keywords)
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();

            if (!string.IsNullOrEmpty(keywords))
            {
                filterList.Add(Filter.Or(Filter.Where(t => t.Name.ToLower().Contains(keywords.ToLower())), Filter.Where(t => t.Address.ToLower().Contains(keywords.ToLower()))));
            }
            if (!string.IsNullOrEmpty(city))
            {
                filterList.Add(Filter.Eq("City", city));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq("Status", status));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.ID, mallIDList));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public Task UpdateFloorList(long mallID, List<Mc.Mall.Entity.Floor> floorList)
        {
            return UpdateOneAsync(t => t.ID == mallID, Update.Set(x => x.FloorList, floorList));
        }

        /// <summary>
        /// 获取所有商场
        /// </summary>
        /// <returns></returns>
        public Task<List<Mc.Mall.Entity.Mall>> GetAllMallList(int getMallType = 0)
        {
            var filter = Filter.Where(t => t.Status == Status.Normal);
            if (getMallType > 0)
            {
                switch (getMallType)
                {
                    case 1:
                        filter = Filter.Where(t => t.Status != Status.Deleted);
                        break;
                    case 2:
                        filter = Filter.Empty;
                        break;
                    default:
                        break;
                }
            }
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Status);
            var sort = Sort.Descending(x => x.ID);
            return this.GetListAsync(filter, projection, sort);
        }
        /// <summary>
        /// 根据ID查询商场，只返回基础信息
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<Entity.Mall>> GetMallSimpleListByIds(List<long> idList)
        {
            var filter = Filter.Where(t => t.Status == Status.Normal && idList.Contains(t.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.ENName)
                .Include(x => x.Telphone).Include(x => x.Logo).Include(x => x.City)
                .Include(x => x.PrivateCRMMallID).Include(x => x.MainID);
            return await this.GetListAsync(filter, projection);

        }
        /// <summary>
        /// 同步维保信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Task UpdateMaintenanceInfo(Mc.Mall.Entity.Maintenance entity)
        {
            var update = Update.Set(x => x.MaintenanceStatus, entity.Status)
                               .Set(x => x.MaintenanceEndTime, entity.EndTime)
                               .Set(x => x.MaintenanceAreaID, entity.AreaID)
                               .Set(x => x.MaintenanceIsEmergencyDelay, entity.IsEmergencyDelay)
                               .Set(x => x.MaintenanceOnlineTime, entity.OnlineTime)
                               .Set(x => x.MaintenanceRenewal, entity.Renewal)
                               //.Set(x => x.SignAreaID, entity.AreaID)
                               .Set(x => x.MaintenanceIsForcedDisuse, entity.IsForcedDisuse);

            return UpdateOneAsync(t => t.ID == entity.MallID, update);
        }

        /// <summary>
        /// 根据ID查询商场信息集合
        /// </summary>
        /// <param name="GroupID"></param>
        /// <param name="MainID"></param>
        /// <param name="PrivateCRMMallID"></param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Mall>> GetListByID(long? GroupID, string MainID, long? PrivateCRMMallID)
        {
            var filter = Filter.Empty;
            if (GroupID.HasValue && GroupID.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(Mc.Mall.Entity.Mall.GroupID), GroupID.Value);
            }
            if (!string.IsNullOrEmpty(MainID))
            {
                filter = filter & Filter.Eq(nameof(Mc.Mall.Entity.Mall.MainID), MainID);
            }
            if (PrivateCRMMallID.HasValue && PrivateCRMMallID.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(Mc.Mall.Entity.Mall.PrivateCRMMallID), PrivateCRMMallID.Value);
            }

            var list = await GetListAsync(filter);
            return list;
        }
        /// <summary>
        /// 查询集团下所有商场
        /// </summary>
        /// <param name="groupIds"></param>
        /// <returns></returns>
        public async Task<List<Entity.Mall>> GetAllMallByGroupID(List<long> groupIds)
        {
            var filter = Filter.Where(t => t.Status != Status.Deleted && t.GroupID != null && groupIds.Contains(t.GroupID.Value));
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.ENName).Include(x => x.Status).Include(x => x.IsOnline).Include(x => x.MallType)
                .Include(x => x.GroupID).Include(x => x.GroupName).Include(x => x.SubGroupID).Include(x => x.SubGroupName);
            return await GetListAsync(filter, projection);
        }

        #region 查询商场定位信息
        /// <summary>
        /// 查询商场定位信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<Entity.Mall> GetMallByID(long mallID)
        {
            var filter = Filter.Eq(x => x.ID,mallID);
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.City)
                                       .Include(x => x.Location)
                                       .Include(x => x.Name);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion
    }
}
