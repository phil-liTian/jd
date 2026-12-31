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
    public class CMMessageRepo : ContentBaseRepository_Mongo<CMMessage, long>
    {
        public static CMManagerRepo managerRepo = new CMManagerRepo();

        /// <summary>
        /// 查询变更记录列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CMMessage>> GetListAsync(long ID,long mallID, long? ManagerID, string Mobile, long? UserID, long? MallCardNo,
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var manager = await managerRepo.GetAsync(t => t.CmsUserID == ID);
            var filterList = new List<FilterDefinition<CMMessage>>() { Filter.Eq(t => t.MallID, mallID) };
            #region 条件
            //账号在客户经理列表中，且职位是客户经理。那么就只可以查看账号所对应的客户记录
            if (manager != null && manager.RoleType == RoleType.Manager)
            {
                filterList.Add(Filter.Eq(t => t.ManagerID, manager.ID));
            }
            if (ManagerID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CmsUserID, ManagerID.Value));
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

            if (StartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.CreateTime, StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filterList.Add(Filter.Lte(t => t.CreateTime, EndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            #endregion
            var filter = Filter.And(filterList);
            SortDefinition<CMMessage> sort = Sort.Descending(t => t.ID);
            List<CMMessage> result = new List<CMMessage>();
            try
            {
                result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);
            }
            catch (Exception e)
            {

            }

            return result;
        }

        public async Task<long> GetCountAsync(long ID,long mallID, long? ManagerID, string Mobile, long? UserID, long? MallCardNo,DateTime? StartTime, DateTime? EndTime)
        {
            var manager = await managerRepo.GetAsync(t => t.CmsUserID == ID);
            var filterList = new List<FilterDefinition<CMMessage>>() { Filter.Eq(t => t.MallID, mallID) };
            #region 条件
            //账号在客户经理列表中，且职位是客户经理。那么就只可以查看账号所对应的客户记录
            if (manager != null && manager.RoleType == RoleType.Manager)
            {
                filterList.Add(Filter.Eq(t => t.ManagerID, manager.ID));
            }
            if (ManagerID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CmsUserID, ManagerID.Value));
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
            if (StartTime.HasValue)
            {
                filterList.Add(Filter.Gte(t => t.CreateTime, StartTime.Value));
            }
            if (EndTime.HasValue)
            {
                filterList.Add(Filter.Lte(t => t.CreateTime, EndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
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
        public async Task<bool> InsertCMCMMessageAsync(CMMessage entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        #endregion






    }
}
