using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 数据权限仓储
    /// </summary>
    public class DataPermissionRepo : BaseRepository_Mongo<DataPermission, long>
    {
        /// <summary>
        /// 更新
        /// </summary>
        public void UpdateById(DataPermission entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID);
            base.UpdateOne(filter, entity);
        }

        /// <summary>
        /// 通过用户ID查询
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public DataPermission GetByUserId(long userId)
        {
            var filter = Filter.Where(x => x.RefID == userId && x.RefType == 1);
            return Get(filter);
        }
    }

}
