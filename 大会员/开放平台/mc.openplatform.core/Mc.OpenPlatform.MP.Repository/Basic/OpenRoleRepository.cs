using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository
{
    /// <summary>
    /// 开放平台角色
    /// </summary>
    public class OpenRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<OpenRole, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(OpenRole);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 新增
        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        public Task OPRoleInsert(OpenRole entity)
        {
            return this.InsertAsync(entity: entity);
        }
        #endregion

        #region 修改
        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="RoleName">角色名称</param>
        /// <param name="RoleDesc">角色描述</param>
        /// <param name="updateId">修改人ID</param>
        /// <param name="updator">修改人</param>
        /// <returns></returns>
        public async Task<bool> UpdateOpenRole(long Id,string RoleName,string RoleDesc,long updateId,string updator)
        {
            var filter = Filter.Eq(nameof(OpenRole.ID), Id);
            var update = Update.Set(nameof(OpenRole.RoleName), RoleName).Set(nameof(OpenRole.LastUpdateTime), DateTime.Now).Set(nameof(OpenRole.LastUpdator), updator).Set(nameof(OpenRole.LastUpdatorID), updateId).Set(nameof(OpenRole.RoleDesc), RoleDesc) ;
            var updateOPRole = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateOPRole != null) return true; else return false;
        }
        #endregion
         
        #region 判断角色是否已经存在
        /// <summary>
        /// 判断角色是否已经存在
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="roleName">角色名称</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id,string roleName)
        {
            var filter = Filter.Eq(nameof(OpenRole.RoleName), roleName);
            if(id.HasValue && id.Value>0)
            {
                filter = filter & Filter.Ne(nameof(OpenRole.ID), id.Value);
            }
            var count = await base.CountAsync(filter: filter);
            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        public Task<OpenRole> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(OpenRole.ID), id);
            return base.GetAsync(filter: filter);
        }
        #endregion

        #region 通过ID修改
        /// <summary>
        /// 通过ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        public async Task<bool> FreezeById(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(OpenRole.ID), id);
            var update = Update.Set(nameof(OpenRole.State), status);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return true;
        }

        #endregion 

        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="roleName">角色名称</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<Tuple<List<OpenRole>,long>> GetList(string roleName,int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(roleName))
            {
                filter = Filter.Where(x => x.RoleName.ToLower().Contains(roleName.ToLower()));
            }
            var _skip = (pageIndex - 1) * pageSize;
            long count = await base.CountAsync(filter: filter);
            var list= await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.Rank).Descending(x => x.ID), limit: pageSize, skip: _skip);
            return new Tuple<List<OpenRole>, long>(list, count);
        }

        /// <summary>
        /// 获取有效角色列表
        /// </summary>
        /// <returns></returns>
        public Task<List<OpenRole>> GetValidList()
        {
            var filter = Filter.Eq(nameof(OpenRole.State), Mc.Mall.Enum.Status.Normal);
            return base.GetListAsync(filter: filter,sort: Sort.Descending(x => x.Rank).Descending(x => x.ID));
        }

        /// <summary>
        /// 根据角色ID集合查询有效角色列表
        /// </summary>
        /// <param name="roleIdList"></param>
        /// <returns></returns>
        public Task<List<OpenRole>> GetListByRoleIDList(List<long> roleIdList)
        {
            var filter = Filter.Eq(nameof(OpenRole.State), Mc.Mall.Enum.Status.Normal) & Filter.In(nameof(OpenRole.ID), roleIdList);           
            return base.GetListAsync(filter: filter);
        }

        #endregion

        #region 修改排序权重
        /// <summary>
        /// 修改排序权重
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="rank">权重</param>

        /// <returns></returns>
        public async Task<bool> UpdateRank(long Id, int rank)
        {
            var filter = Filter.Eq(nameof(OpenRole.ID), Id);
            var update = Update.Set(nameof(OpenRole.Rank), rank);
            var updateOPRole = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateOPRole != null) return true; else return false;
        }
        #endregion

    }
}
