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
    public class CMManagerRepo : ContentBaseRepository_Mongo<CMManager, long>
    {

        /// <summary>
        /// 获取客户经理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMManager> GetCMManager(long ManagerID)
        {
            var filter = Filter.Where(c => c.ID == ManagerID && c.Status== Status.Normal && c.IsDelete==false);

            var result = await GetAsync(filter);
            return result;
        }

        /// <summary>
        /// 获取客户经理信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMManager> GetCMManager(long UserID,long mallID)
        {
            var filter = Filter.Where(c => c.CmsUserID == UserID && c.MallID == mallID && c.Status == Status.Normal && c.IsDelete == false);

            var result = await GetAsync(filter);
            return result;
        }

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyLand(long ID,int Land)
        {
            var filter = Filter.Eq(nameof(CMManager.ID), ID);

            var update = Update.Set(nameof(CMManager.Land), Land);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

    }
}
