using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 维保数据
    /// </summary>
    public class MaintenanceRepo : MallSPBaseRepository_Mongo<Maintenance, long>
    {
        #region 查询数据
        /// <summary>
        /// 查询所有正常【变为已过期】、已延期【变为已停用】
        /// </summary>
        /// <param name="executeTime"></param>
        /// <returns></returns>
        public async Task<List<Maintenance>> GetList(long executeTime)
        {
            var filter = Filter.Lte(nameof(Maintenance.EndTime), DateTime.Now)
                       & Filter.Lt(nameof(Maintenance.ExecuteTime), executeTime);
            //查询正常的、和已延期的
            var filterNorlDelayed = Filter.Or(
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal),
                      Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Delayed));
            filter = filter & filterNorlDelayed;

            return await base.GetListAsync(filter: filter);
        }

        #endregion

        #region 更改数据

        #region 正常的改为已过期
        /// <summary>
        /// 正常的改为已过期
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task ModifyNormal(Maintenance entity, long executeTime)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID) & Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Normal);

            var update = Update.Set(nameof(Maintenance.Status), MaintenanceStatus.Expired)
                               .Set(nameof(Maintenance.ExecuteTime), executeTime);

            await base.FindOneAndUpdateAsync(filter: filter, update: update);

        }
        #endregion


        #region  已延期的改为已停用
        /// <summary>
        /// 已延期的改为已停用
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task ModifyDelayed(Maintenance entity, long executeTime)
        {
            var filter = Filter.Eq(nameof(Maintenance.ID), entity.ID) & Filter.Eq(nameof(Maintenance.Status), MaintenanceStatus.Delayed);

            var update = Update.Set(nameof(Maintenance.Status), MaintenanceStatus.Deactivated)
                               .Set(nameof(Maintenance.ExecuteTime), executeTime)
                               .Set(nameof(Maintenance.IsEmergencyDelay),false);

            await base.FindOneAndUpdateAsync(filter: filter, update: update);

        }

        #endregion


        #endregion
    }
}
