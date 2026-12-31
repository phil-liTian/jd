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
    public class CMManagerRepo : ContentBaseRepository_Mongo<CMManager, long>
    {

        /// <summary>
        /// 查询客户经理列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CMManager>> GetListAsync(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<CMManager>>() { Filter.Eq(t => t.MallID, mallId) };
            var filter = Filter.And(filterList);
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            SortDefinition<CMManager> sort = Sort.Descending(t => t.ID);
            List<CMManager> result = new List<CMManager>();
            try
            {
                 result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);
            }
            catch (Exception e) {

            }

            return result;
        }

        public async Task<long> GetCountAsync(long mallId)
        {
            var filterList = new List<FilterDefinition<CMManager>>() { Filter.Eq(t => t.MallID, mallId) };
            var filter = Filter.And(filterList);
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var count = await CountAsync(filter);

            return count;
        }

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertCMManagerAsync(CMManager entity)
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

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyCMManager(CMManager entity)
        {
            var filter = Filter.Eq(nameof(CMManager.ID), entity.ID);

            var update = Update.Set(nameof(CMManager.CmsUserID), entity.CmsUserID)
                               .Set(nameof(CMManager.CmsUserName), entity.CmsUserName)
                               .Set(nameof(CMManager.RoleType), entity.RoleType)
                               .Set(nameof(CMManager.RealName), entity.RealName)
                               .Set(nameof(CMManager.NickName), entity.NickName)
                               .Set(nameof(CMManager.Motto), entity.Motto)
                               .Set(nameof(CMManager.Labels), entity.Labels)
                               .Set(nameof(CMManager.Mobile), entity.Mobile)
                               .Set(nameof(CMManager.Email), entity.Email)
                               .Set(nameof(CMManager.WeChat), entity.WeChat)
                               .Set(nameof(CMManager.Remark), entity.Remark)
                               .Set(nameof(CMManager.UpdateTime), entity.UpdateTime)
                               .Set(nameof(CMManager.UpdatorID), entity.UpdatorID)
                               .Set(nameof(CMManager.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #region 冻结/删除
        /// <summary>
        /// 冻结/删除
        /// </summary>
        /// <param name="id">唯一ID</param>
        /// <param name="type">1:冻结/正常，2:删除</param>
        /// <param name="updateId">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>

        public async Task<bool> UpdateStatus(long id,long status,int type, long updateId, string updateName)
        {
            var filter = Filter.Eq(nameof(CMManager.ID), id);
            var update = Update.Set(nameof(CMManager.UpdatorID), updateId)
                               .Set(nameof(CMManager.Updator), updateName)
                               .Set(nameof(CMManager.UpdateTime), DateTime.Now);
            if (type == 1)
            {
                if (status == 1) {
                    update = Update.Set(nameof(CMManager.Status), Status.Freezed);
                } else if (status == 0) {
                    update = Update.Set(nameof(CMManager.Status), Status.Normal);
                }
               
            }
            else if(type == 2)
            {
                update = Update.Set(nameof(CMManager.IsDelete), true);
            }
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

    }
}
