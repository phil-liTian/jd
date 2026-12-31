using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.MP.Repository.CM
{
    public class CMServiceRepo : ContentBaseRepository_Mongo<CMService, long>
    {
        public static CMManagerRepo managerRepo = new CMManagerRepo();

        /// <summary>
        /// 查询服务记录列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CMService>> GetListAsync(long ID,long mallID, long? CmsUserID, string Mobile, long? UserID, long? MallCardNo, ServiceStatus? Status,
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var manager = await managerRepo.GetAsync(t=>t.CmsUserID == ID);
            var filterList = new List<FilterDefinition<CMService>>() { Filter.Eq(t => t.MallID, mallID) };
            #region 条件
            //账号在客户经理列表中，且职位是客户经理。那么就只可以查看账号所对应的服务记录
            if (manager!=null && manager.RoleType== RoleType.Manager) {
                filterList.Add(Filter.Eq(t => t.ManagerID, manager.ID));
            }
            if (CmsUserID.HasValue) {
                filterList.Add(Filter.Eq(t => t.CmsUserID, CmsUserID.Value));
            }
            if (Mobile!="")
            {
                filterList.Add(Filter.Eq(t => t.UserMobile, Mobile));
            }
            if (UserID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.UserID, UserID.Value));
            }
            if (MallCardNo.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallCardNo, MallCardNo.Value.ToString()));
            }
            if (Status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.ServiceStatus, Status.Value));
            }
            if (StartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.ServiceStartTime, StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filterList.Add(Filter.Lte(t => t.ServiceStartTime, EndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            #endregion
            var filter = Filter.And(filterList);
            SortDefinition<CMService> sort = Sort.Descending(t => t.ID);
            List<CMService> result = new List<CMService>();
            try
            {
                 result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);
            }
            catch (Exception e) {

            }

            return result;
        }

        /// <summary>
        /// 查询数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ManagerID"></param>
        /// <param name="Mobile"></param>
        /// <param name="UserID"></param>
        /// <param name="MallCardNo"></param>
        /// <param name="Status"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsync(long ID,long mallID, long? CmsUserID, string Mobile, long? UserID, long? MallCardNo, ServiceStatus? Status,
            DateTime? StartTime, DateTime? EndTime)
        {
            var manager = await managerRepo.GetAsync(t => t.CmsUserID == ID);
            var filterList = new List<FilterDefinition<CMService>>() { Filter.Eq(t => t.MallID, mallID) };
            #region 条件
            //账号在客户经理列表中，且职位是客户经理。那么就只可以查看账号所对应的客户记录
            if (manager != null && manager.RoleType == RoleType.Manager)
            {
                filterList.Add(Filter.Eq(t => t.ManagerID, manager.ID));
            }
            if (CmsUserID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CmsUserID, CmsUserID.Value));
            }
            if (Mobile != "")
            {
                filterList.Add(Filter.Eq(t => t.UserMobile, Mobile));
            }
            if (UserID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.UserID, UserID.Value));
            }
            if (MallCardNo.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallCardNo, MallCardNo.Value.ToString()));
            }
            if (Status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.ServiceStatus, Status.Value));
            }
            if (StartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.ServiceStartTime, StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filterList.Add(Filter.Lte(t => t.ServiceStartTime, EndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            #endregion
            var filter = Filter.And(filterList);
            var count = await CountAsync(filter);

            return count;
        }

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<long> InsertCMServiceAsync(CMService entity)
        {
            await InsertAsync(entity);
            return entity.ID;

        }

        #endregion

        #region 编辑
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyCMService(CMService entity)
        {
            var filter = Filter.Eq(nameof(CMService.ID), entity.ID);

            var update = Update.Set(nameof(CMService.ServiceStatus), entity.ServiceStatus)
                               .Set(nameof(CMService.ServiceStartTime), entity.ServiceStartTime)
                               .Set(nameof(CMService.ManagerID), entity.ManagerID)
                               .Set(nameof(CMService.CmsUserID), entity.CmsUserID)
                               .Set(nameof(CMService.CmsUserName), entity.CmsUserName)
                               .Set(nameof(CMService.ManagerRealName), entity.ManagerRealName)
                               .Set(nameof(CMService.ManagerNickName), entity.ManagerNickName)
                               .Set(nameof(CMService.UpdateTime), entity.UpdateTime)
                               .Set(nameof(CMService.UpdatorID), entity.UpdatorID)
                               .Set(nameof(CMService.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion



        #region 冻结/删除
        /// <summary>
        /// 冻结/删除
        /// </summary>
        /// <param name="id">唯一ID</param>
        /// <param name="type">1:冻结，2:删除</param>
        /// <param name="updateId">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>

        public async Task<bool> UpdateStatus(long id,int type, long updateId, string updateName)
        {
            var filter = Filter.Eq(nameof(CMService.ID), id);
            var update = Update.Set(nameof(CMService.UpdatorID), updateId)
                               .Set(nameof(CMService.Updator), updateName)
                               .Set(nameof(CMService.UpdateTime), DateTime.Now);
            if (type == 1)
            {
                update = Update.Set(nameof(CMService.Status), Status.Freezed);
            }
            else if(type == 2)
            {
                update = Update.Set(nameof(CMService.IsDelete), true);
            }
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

    }
}
