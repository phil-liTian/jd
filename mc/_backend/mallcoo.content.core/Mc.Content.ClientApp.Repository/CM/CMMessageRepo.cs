using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.ClientApp.Repository.CM
{
    public class CMMessageRepo : ContentBaseRepository_Mongo<CMMessage, long>
    {
        #region 新增留言
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertCMMessageAsync(CMMessage entity)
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

        #region 查询2小时内留言条数
        /// <summary>
        /// 查询2小时内留言条数
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<long> GetCMMessageCount(long userID,long managerID, long mallID )
        {
            var filter = Filter.Where(c => c.UserID == userID && c.ManagerID == managerID && c.MallID == mallID 
            && c.CreateTime>=DateTime.Now.AddHours(-2) && c.Status== Status.Normal && c.IsDelete==false);

            var count =await CountAsync(filter);

            return count;
        }

        #endregion

        #region 查询留言列表
        /// <summary>
        /// 查询留言
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<List<CMMessage>> GetCMMessageList(long userID, long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(c => c.CmsUserID == userID && c.MallID == mallID && c.Status == Status.Normal && c.IsDelete == false);
            SortDefinition<CMMessage> sort = Sort.Descending(t => t.ID);
            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return result;
        }

        /// <summary>
        /// 获取未读列表
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<CMMessage>> GetNoReadList(long userID, long mallID)
        {
            var filter = Filter.Where(c => c.CmsUserID == userID && c.MallID == mallID && c.Status == Status.Normal && c.IsDelete == false && c.IsRead == false);
            SortDefinition<CMMessage> sort = Sort.Descending(t => t.ID);
            var result = await GetListAsync(filter, sort: sort);

            return result;
        }

        #endregion

        #region
        /// <summary>
        /// 更新为已读
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<bool> UpdateIsRead(long ID)
        {
            var filter = Filter.Eq(nameof(CMMessage.ID), ID);

            var update = Update.Set(nameof(CMMessage.IsRead), true);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion
    }
}
