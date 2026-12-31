using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.Mall, long>
    {

        public List<string> GetListCity()
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();
            filterList.Add(Filter.Ne("Status", Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            var d = GetListAsync(filter);
            return d.Result.Select(x => x.City).Distinct().ToList();
        }

        public async Task<List<Mc.Mall.Entity.Mall>> GetList(List<long> mallIDList, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallIDList, city, online, status, malltype, keywords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            return list;
        }

        public async Task<long> GetCount(List<long> mallIDList, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords)
        {
            var filter = GetFilter(mallIDList, city, online, status, malltype, keywords);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Mc.Mall.Entity.Mall> GetFilter(List<long> mallIDList, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, string keywords)
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();

            //filterList.Add(Filter.Eq("Product_Ver", 1));
            if (!string.IsNullOrEmpty(city))
            {
                filterList.Add(Filter.Eq("City", city));
            }
            if (online.HasValue)
            {
                filterList.Add(Filter.Eq("IsOnline", Convert.ToBoolean(online.Value)));
            }
            if (malltype.HasValue)
            {
                filterList.Add(Filter.Eq("MallType", malltype.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq("Status", status));
            }
            else
            {
                filterList.Add(Filter.Ne("Status", Enum.Status.Deleted));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.ID, mallIDList));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                keywords = keywords.Replace("+", "\\+");

                int idKey = 0;
                int.TryParse(keywords, out idKey);
                filterList.Add(Filter.Where(t => t.Name.ToLower().Contains(keywords.ToLower()) || t.ENName.ToLower().Contains(keywords.ToLower()) || t.ID.Equals(idKey)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 查询有效的商场
        /// </summary>
        /// <param name="mallIdList"></param>
        /// <returns></returns>
        public async Task<List<Entity.Mall>> GetListByMallIDList(List<long> mallIdList)
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();

            var filter =Filter.And(Filter.Eq(nameof(Entity.Mall.Status), Enum.Status.Normal), Filter.In(nameof(Entity.Mall.ID), mallIdList));
            var projection = Projection.Include(nameof(Entity.Mall.ID))
                                       .Include(nameof(Entity.Mall.Name))
                                       .Include(nameof(Entity.Mall.Location))
                                       .Include(nameof(Entity.Mall.City))
                                       .Include(x => x.District)
                                       .Include(x => x.Address);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 查询所有有效的商场
        /// </summary>
        /// <param name="mallIdList"></param>
        /// <returns></returns>
        public async Task<List<Entity.Mall>> GetMallIDList()
        {
            var filter = Filter.And(Filter.Ne(nameof(Entity.Mall.Status), Enum.Status.Deleted));
            var projection = Projection.Include(nameof(Entity.Mall.ID))
                                       .Include(nameof(Entity.Mall.Name));
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #region 集团层查询商场
        public async Task<List<Mc.Mall.Entity.Mall>> GetByGroup(List<long> mallIdList, long? groupId, long? subgroupId)
        {
            var filter = Filter.Empty;
            if (mallIdList != null && mallIdList.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, mallIdList);
            }
            if (groupId.HasValue)
            {
                filter = filter & Filter.Eq(x => x.GroupID, groupId.Value);
            }
            if (subgroupId.HasValue)
            {
                filter = filter & Filter.Eq(x => x.SubGroupID, subgroupId.Value);
            }
            var project = Projection.Include(x => x.ID)
                .Include(x => x.Name)
                .Include(x => x.GroupID)
                .Include(x => x.GroupName)
                .Include(x => x.SubGroupID)
                .Include(x => x.SubGroupName);
            return await GetListAsync(filter, project);
        }
        public async Task<List<Mc.Mall.Entity.Mall>> GetGroupMallPageList(List<long> mallIdList, long? groupId, long? subgroupId, long? mallId, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype, int pageIndex, int pageSize)
        {
            var filter = GetGroupMallFilter(mallIdList, groupId, subgroupId, mallId, city, online, status, malltype);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        public async Task<long> GetGroupMallCount(List<long> mallIdList, long? groupId, long? subgroupId, long? mallId, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype)
        {
            var filter = GetGroupMallFilter(mallIdList, groupId, subgroupId, mallId, city, online, status, malltype);
            return await CountAsync(filter);
        }
        private FilterDefinition<Mc.Mall.Entity.Mall> GetGroupMallFilter(List<long> mallIdList, long? groupId, long? subgroupId, long? mallId, string city, int? online, Mc.Mall.Enum.Status? status, int? malltype)
        {
            var filter = Filter.Empty;
            if (groupId.HasValue && groupId.Value > 0)
            {
                filter = filter & Filter.Eq(x => x.GroupID, groupId.Value);
            }
            if (subgroupId.HasValue && subgroupId.Value > 0)
            {
                filter = filter & Filter.Eq(x => x.SubGroupID, subgroupId.Value);
            }
            if (mallId.HasValue && mallId.Value > 0)
            {
                filter = filter & Filter.Eq(x => x.ID, mallId.Value);
            }
            if (!string.IsNullOrWhiteSpace(city))
            {
                filter = filter & Filter.Eq(x => x.City, city);
            }
            if (online.HasValue)
            {
                filter = filter & Filter.Eq(x => x.IsOnline, Convert.ToBoolean(online.Value));
            }
            if (malltype.HasValue)
            {
                filter = filter & Filter.Eq(x => x.MallType, malltype.Value);
            }
            if (status.HasValue)
            {
                filter = filter & Filter.Eq(x => x.Status, status.Value);
            }
            else
            {
                filter = filter & Filter.Ne(x => x.Status, Enum.Status.Deleted);
            }
            if (mallIdList != null && mallIdList.Count > 0)
            {
                filter = filter & Filter.In(x => x.ID, mallIdList);
            }
            return filter;
        }
        public async Task<List<Entity.Mall>> GetListByGroupID(long groupID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Eq(x => x.GroupID, groupID) & Filter.Ne(x => x.Status, Enum.Status.Deleted);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }
        public async Task<long> GetCountByGroupID(long groupID)
        {
            var filter = Filter.Eq(x => x.GroupID, groupID) & Filter.Ne(x => x.Status, Enum.Status.Deleted);

            return await CountAsync(filter);
        }
        #endregion


        #region 查询商场数据

        public async Task<List<Entity.Mall>> GetListMall()
        {
            var filter = Filter.Eq(nameof(Entity.Mall.Status), Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.Name)
                                       .Include(x => x.GroupID)
                                       .Include(x => x.GroupName)
                                       .Include(x => x.SubGroupID)
                                       .Include(x => x.SubGroupName);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

		#endregion

		#region 运营管理
		/// <summary>
		/// 运营管理列表
		/// </summary>
		/// <param name="mallID"></param>
		/// <param name="product"></param>
		/// <param name="signAreaID"></param>
		/// <param name="areaID"></param>
		/// <param name="projectTypeID"></param>
		/// <param name="projectLevelID"></param>
		/// <param name="loss"></param>
		/// <param name="stopStartTime"></param>
		/// <param name="stopEndTime"></param>
		/// <param name="pageIndex"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<Tuple<List<Entity.Mall>,long>> GetMallList(long? mallID, List<long> product, long? signAreaID, long? areaID,long? projectTypeID, long? projectLevelID, long? loss,DateTime? stopStartTime, DateTime? stopEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Ne(nameof(Entity.Mall.Status), Enum.Status.Deleted));
            filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.MallType), 1));

            if (mallID.HasValue) 
            {
                filter = Filter.And(filter,Filter.Eq(nameof(Entity.Mall.ID), mallID));
            }
            if (product!=null && product.Count>0)
            {
                filter = Filter.And(filter, Filter.In(nameof(Entity.Mall.Products), product));
            }
            if (signAreaID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.SignAreaID), signAreaID));
            }
            if (areaID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.AreaID), areaID));
            }
            if (projectTypeID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.ProjectTypeID), projectTypeID));
            }
            if (projectLevelID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.ProjectLevelID), projectLevelID));
            }
            if (loss.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.Loss), loss));
            }
            if (stopStartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(Entity.Mall.ServiceEndTime), stopStartTime);
            }
            if (stopEndTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(Entity.Mall.ServiceEndTime), stopEndTime.Value.AddDays(1).AddMilliseconds(-1));
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);

            return new Tuple<List<Entity.Mall>, long>(list, count);
        }

        /// <summary>
        /// 高级查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="city"></param>
        /// <param name="mallStatus"></param>
        /// <param name="keywords"></param>
        /// <param name="maintenanceStatus"></param>
        /// <param name="maintenanceIsEmergencyDelay"></param>
        /// <param name="maintenanceAreaID"></param>
        /// <param name="maintenanceRenewal"></param>
        /// <param name="maintenanceStartTime"></param>
        /// <param name="maintenanceEndTime"></param>
        /// <param name="maintenanceOnlineStartTime"></param>
        /// <param name="maintenanceOnlineEndTime"></param>
        /// <param name="product"></param>
        /// <param name="areaID"></param>
        /// <param name="cityAreaID"></param>
        /// <param name="projectTypeID"></param>
        /// <param name="projectLevelID"></param>
        /// <param name="loss"></param>
        /// <param name="stopStartTime"></param>
        /// <param name="stopEndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Entity.Mall>, long>> GetSeniorMallList(long? mallID, string city, bool? isOnline, Enum.Status? mallStatus,string keywords, MaintenanceStatus? maintenanceStatus,
            bool? maintenanceIsEmergencyDelay,long? maintenanceAreaID,string maintenanceRenewal,DateTime? maintenanceStartTime, DateTime? maintenanceEndTime, DateTime? maintenanceOnlineStartTime, DateTime? maintenanceOnlineEndTime, 
            List<long> product,long? areaID,long? cityAreaID, long? projectTypeID, long? projectLevelID, long? loss, DateTime? stopStartTime, DateTime? stopEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Ne(nameof(Entity.Mall.Status), Enum.Status.Deleted));
            filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.MallType), 1));

			#region 商场基础信息
			if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.ID), mallID));
            }
            if (!string.IsNullOrEmpty(city))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.City), city));
            }
            if (isOnline.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.IsOnline), isOnline));
            }
            if (mallStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.Status), mallStatus));
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                keywords = keywords.Replace("+", "\\+");

                int idKey = 0;
                int.TryParse(keywords, out idKey);
                filter = Filter.And(filter, Filter.Where(t => t.Name.ToLower().Contains(keywords.ToLower()) || t.ENName.ToLower().Contains(keywords.ToLower()) || t.ID.Equals(idKey)));
            }
            #endregion
            #region 维保信息
            if (maintenanceStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), maintenanceStatus));
                if (maintenanceStatus.Value == MaintenanceStatus.Deactivated)
                {
                    //停用时 强制停用也算
                    filter = filter & Filter.Or(Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), maintenanceStatus.Value),
                                                Filter.Eq(nameof(Entity.Mall.MaintenanceIsForcedDisuse), true));
                }
                else if (maintenanceStatus.Value == MaintenanceStatus.DueSoon)
                {
                    //即将到期 查询正常的 且 60天内
                    filter = filter & Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), MaintenanceStatus.Normal)
                                    & Filter.Gt(nameof(Entity.Mall.MaintenanceEndTime), DateTime.Now)
                                    & Filter.Lt(nameof(Entity.Mall.MaintenanceEndTime), DateTime.Now.AddDays(60));
                }
                else if (maintenanceStatus.Value == MaintenanceStatus.WaitAudit)
                {
                    //待审核
                    filter = filter & Filter.Eq(nameof(Entity.Mall.MaintenanceIsForcedDisuse), false) & Filter.Or(Filter.Eq(nameof(Entity.Mall.Status), ((int)MaintenanceStatus.Expired | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), ((int)MaintenanceStatus.Delayed | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), ((int)MaintenanceStatus.Deactivated | (int)MaintenanceStatus.WaitAudit)),
                                                 Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), ((int)MaintenanceStatus.Normal | (int)MaintenanceStatus.WaitAudit)));
                }
                else
                {
                    filter = filter & Filter.Eq(nameof(Entity.Mall.MaintenanceStatus), maintenanceStatus.Value)
                                    & Filter.Eq(nameof(Entity.Mall.MaintenanceIsForcedDisuse), false);
                }
            }

            if (maintenanceIsEmergencyDelay.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.MaintenanceIsEmergencyDelay), maintenanceIsEmergencyDelay));
            }
            if (maintenanceAreaID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.MaintenanceAreaID), maintenanceAreaID));
            }
            if (!string.IsNullOrEmpty(maintenanceRenewal))
            {
                filter = Filter.And(filter, Filter.Where(t=>t.MaintenanceRenewal.Contains(maintenanceRenewal)));
            }
            if (maintenanceStartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(Entity.Mall.MaintenanceEndTime), maintenanceStartTime);
            }
            if (maintenanceEndTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(Entity.Mall.MaintenanceEndTime), maintenanceEndTime.Value.AddDays(1).AddMilliseconds(-1));
            } 
            if (maintenanceOnlineStartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(Entity.Mall.MaintenanceOnlineTime), maintenanceOnlineStartTime);
            }
            if (maintenanceOnlineEndTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(Entity.Mall.MaintenanceOnlineTime), maintenanceOnlineEndTime.Value.AddDays(1).AddMilliseconds(-1));
            }

            #endregion
            #region 运营信息
            if (areaID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.AreaID), areaID));
            }
            if (cityAreaID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.CityAreaID), cityAreaID));
            }
            if (projectTypeID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.ProjectTypeID), projectTypeID));
            }
            if (projectLevelID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.ProjectLevelID), projectLevelID));
            }
            if (product!=null && product.Count>0)
            {
                filter = Filter.And(filter, Filter.In(nameof(Entity.Mall.Products), product));
            }
            if (loss.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(Entity.Mall.Loss), loss));
            }
            if (stopStartTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(Entity.Mall.ServiceEndTime), stopStartTime);
            }
            if (stopEndTime.HasValue)
            {
                filter = filter & Filter.Lte(nameof(Entity.Mall.ServiceEndTime), stopEndTime.Value.AddDays(1).AddMilliseconds(-1));
            }

            #endregion

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);

            return new Tuple<List<Entity.Mall>, long>(list, count);
        }

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyOperation(Entity.Mall entity)
        {
            var filter = Filter.Eq(nameof(Entity.Mall.ID), entity.ID);

            var update = Update.Set(nameof(Entity.Mall.AreaID), entity.AreaID)
                               .Set(nameof(Entity.Mall.AreaName), entity.AreaName)
                               .Set(nameof(Entity.Mall.CityAreaID), entity.CityAreaID)
                               .Set(nameof(Entity.Mall.CityAreaName), entity.CityAreaName)
                               .Set(nameof(Entity.Mall.ProjectTypeID), entity.ProjectTypeID)
                               .Set(nameof(Entity.Mall.ProjectTypeName), entity.ProjectTypeName)
                               .Set(nameof(Entity.Mall.ProjectLevelID), entity.ProjectLevelID)
                               .Set(nameof(Entity.Mall.ProjectLevelName), entity.ProjectLevelName)
                               .Set(nameof(Entity.Mall.Products), entity.Products)
                               .Set(nameof(Entity.Mall.ProductDesc), entity.ProductDesc)
                               .Set(nameof(Entity.Mall.BusinessManager), entity.BusinessManager)
                               .Set(nameof(Entity.Mall.ProjectManager), entity.ProjectManager)
                               .Set(nameof(Entity.Mall.CustomerManager), entity.CustomerManager)
                               .Set(nameof(Entity.Mall.Manager), entity.Manager)
                               .Set(nameof(Entity.Mall.ManagerPosition), entity.ManagerPosition)
                               .Set(nameof(Entity.Mall.ManagerMobile), entity.ManagerMobile)
                               .Set(nameof(Entity.Mall.CityAreaName), entity.CityAreaName)
                               .Set(nameof(Entity.Mall.ManagerEmail), entity.ManagerEmail)
                               .Set(nameof(Entity.Mall.Contacts), entity.Contacts)
                               .Set(nameof(Entity.Mall.ContactsPosition), entity.ContactsPosition)
                               .Set(nameof(Entity.Mall.ContactsMobile), entity.ContactsMobile)
                               .Set(nameof(Entity.Mall.ContactsEmail), entity.ContactsEmail)
                               .Set(nameof(Entity.Mall.MallArea), entity.MallArea)
                               .Set(nameof(Entity.Mall.OpenTime), entity.OpenTime)
                               .Set(nameof(Entity.Mall.Loss), entity.Loss)
                               .Set(nameof(Entity.Mall.LossTime), entity.LossTime)
                               .Set(nameof(Entity.Mall.LossReason), entity.LossReason)
                               .Set(nameof(Entity.Mall.LossTypeID), entity.LossTypeID)
                               .Set(nameof(Entity.Mall.LossType), entity.LossType)
                               .Set(nameof(Entity.Mall.ThirdSupplier), entity.ThirdSupplier)
                               .Set(nameof(Entity.Mall.ServiceEndTime), entity.ServiceEndTime)
                               .Set(nameof(Entity.Mall.UpdatorID), entity.UpdatorID)
                               .Set(nameof(Entity.Mall.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #endregion

        /// <summary>
        /// 删除商场
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> DeleteMall(long mid,long updatorID,string updator)
        {
            var filter = Filter.Eq(nameof(Entity.Mall.ID), mid);

            var update = Update.Set(nameof(Entity.Mall.Status), Status.Deleted)
                               .Set(nameof(Entity.Mall.UpdatorID), updatorID)
                               .Set(nameof(Entity.Mall.Updator), updator)
                               .Set(nameof(Entity.Mall.UpdateTime), DateTime.Now);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }

        #region 查询所有有效商场
        /// <summary>
        /// 查询所有有效（非删除）商场
        /// </summary>
        /// <returns></returns>
        public async Task<List<Entity.Mall>> GetNormalMall()
        {
            var filter = Filter.Or(
                                Filter.Eq(x => x.Status, Status.Freezed),
                                Filter.Eq(x => x.Status, Status.Normal)
                );
            var projection = Projection.Include(x => x.ID);

            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

    }

}
