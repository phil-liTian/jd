using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 首次开户信息
    /// </summary>
    public class OpenUserRepo : BaseRepository_Mongo<OpenUser, long>
    {
        #region 新增数据

        /// <summary>
        /// 批量开户
        /// </summary>
        /// <param name="entity"></param>
        public void Insert_Async(OpenUser entity)
        {
            base.Insert(entity: entity);
        }

        /// <summary>
        /// 批量开户
        /// </summary>
        /// <param name="list"></param>
        public void Insert_Batch(List<OpenUser> list)
        {
            base.InsertBatch(entitys: list);
        }

        #endregion


        #region 把已经修改密码的开户信息删掉
        /// <summary>
        /// 把已经修改密码的开户信息删掉
        /// </summary>
        /// <param name="userId">用户ID</param>
        public void ModifyOpenUser(long userId)
        {
            var filter = Filter.Eq(nameof(OpenUser.ID), userId);
            base.FindOneAndDelete(filter: filter);
        }
        #endregion

        #region 查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public OpenUser GetByUserId(long userId)
        {
            var filter = Filter.Eq(nameof(OpenUser.ID), userId);
            return base.Get(filter: filter);
        }

        /// <summary>
        /// 根据批次查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="guid">批次编号</param>
        /// <returns></returns>
        public List<OpenUser> GetOpenUserList(long mallId,long? userId, string guid)
        {
            var filter = Filter.Eq(nameof(OpenUser.MallID), mallId);
            if (userId.HasValue && userId.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(OpenUser.ID), userId.Value);
            }
            if (!string.IsNullOrEmpty(guid))
            {
                filter = filter & Filter.Eq(nameof(OpenUser.GUID),guid);
            }
            return base.GetList(filter: filter);
        }


        /// <summary>
        /// 根据批次查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userList">用户ID</param>
        /// <returns></returns>
        public List<OpenUser> GetOpenUserList(long mallId,List<long> userList)
        {
            var filter = Filter.Eq(nameof(OpenUser.MallID), mallId);
            if (userList!=null && userList.Count > 0)
            {
                filter = filter & Filter.In(nameof(OpenUser.ID), userList);
            }
            return base.GetList(filter: filter);
        }

        #endregion

    }
}
