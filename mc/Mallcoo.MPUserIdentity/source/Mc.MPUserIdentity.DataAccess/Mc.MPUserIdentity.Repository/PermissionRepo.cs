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
    /// 权限仓储
    /// </summary>
    public class PermissionRepo : BaseRepository_Mongo<Permission, long>
    {
        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="permissionIDList">权限ID集合</param>
        /// <param name="permissionName">权限名称</param>
        /// <param name="IsParent">父类</param>
        /// <param name="siteID">站点ID</param>
        /// <returns>权限集合</returns>
        public List<Permission> GetPermissionList(out long count, List<long> permissionIDList = null, string permissionName = "", bool IsParent = false, int? siteID = 0)
        {
            var filter = Filter.Empty;
            if (siteID.HasValue && siteID.Value > 0)
            {
                filter = filter & Filter.Where(x => x.SiteID == siteID.Value);
            }
            if (permissionIDList != null && permissionIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => permissionIDList.Contains(x.ID));
            }
            if (!string.IsNullOrEmpty(permissionName))
            {
                filter = filter & Filter.Where(x => x.Name == permissionName);
            }
            if (IsParent)
            {
                filter = filter & Filter.Where(x => x.ParentID == null);
            }
            var sort = Sort.Descending(x => x.ID);
            return GetPageList(out count, filter, sort: sort, isPagging: false).ToList();
        }

        /// <summary>
        /// 判断重复
        /// </summary>
        /// <param name="siteID"></param>
        /// <param name="pName"></param>
        /// <returns></returns>
        public bool JudgeRepeat(int siteID, string pName, long? pid = 0)
        {
            if (pid.HasValue && pid.Value > 0)
            {
                return base.Get(x => x.ID != pid.Value && x.SiteID == siteID && x.Name == pName) != null;
            }
            else
            {
                return base.Get(x => x.SiteID == siteID && x.Name == pName) != null;
            }
        }

        /// <summary>
        /// 通过站点ID与名字查询
        /// </summary>
        /// <param name="siteid"></param>
        /// <param name="perName"></param>
        /// <returns></returns>
        public long GetIDByName(int siteid, string perName)
        {
            var filter = Filter.Eq(nameof(Permission.SiteID), siteid) & Filter.Eq(nameof(Permission.Name), perName);
            var entity = base.Get(filter: filter, projection: Projection.Include(x => x.ID));
            return entity == null ? 0 : entity.ID;
        }

        /// <summary>
        /// 找到更新，找不到插入
        /// </summary>
        /// <param name="entity"></param>
        public void FindUpdateOrInsert(Permission entity)
        {
            var filter = Filter.Eq(nameof(Permission.SiteID), entity.SiteID) & Filter.Eq(nameof(Permission.Name), entity.Name);
            base.FindOneAndUpdate(filter: filter, updateEntity: entity, isUpsert: true);
        }

        public List<Permission> GetListByIds(List<long> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<Permission>();
            }
            var filter = Filter.Where(x => ids.Contains(x.ID));
            return GetList(filter);
        }
        #endregion
        public void Insert(string jsonfind)
        {
            var findDoc = string.IsNullOrEmpty(jsonfind) ? new QueryDocument() : new QueryDocument(BsonDocument.Parse(jsonfind));
        }

        /// <summary>
        /// 根据条件查询权限
        /// </summary>
        /// <param name="param"></param>
        /// <param name="idList">权限IDList</param>
        /// <returns></returns>
        public List<Permission> GetUserAuthorityList(AuthorityParam param, List<long> idList)
        {
            var filterParam = Filter.In(nameof(Permission.ID), idList);
            var filter = Filter.Empty;
            foreach (var item in param.PerParamList)
            {
                var filter1 = Filter.Eq(nameof(Permission.SiteID), item.SiteID) & Filter.In(nameof(Permission.Name), item.PermissionNameList);
                if (filter == Filter.Empty)
                {
                    filter = filter1;
                }
                else
                {
                    filter = Filter.Or(filter, filter1);
                }
            }
            filterParam = Filter.And(filterParam, filter);
            return base.GetList(filter: filterParam);
        }

        /// <summary>
        /// 根据站点ID集合条件查询权限
        /// </summary>
        /// <param name="siteIDList">站点ID集合</param>
        /// <param name="idList">权限ID集合</param>
        /// <returns></returns>
        public List<Permission> GetUserAuthorityListBySiteIDList(List<long> siteIDList, List<long> idList)
        {
            var filter = Filter.In(nameof(Permission.ID), idList) & Filter.In(nameof(Permission.SiteID), siteIDList);
            return base.GetList(filter: filter);
        }


        #region 刷数据仓储方法
        /// <summary>
        /// 根据paraentId查询数据
        /// </summary>
        /// <param name="paraentId"></param>
        /// <returns></returns>
        public List<Permission> GetPerListByParentID(long paraentId)
        {
            var filter = Filter.Eq(nameof(Permission.ParentID), paraentId);
            return base.GetList(filter: filter);
        }
        #endregion

    }

    /// <summary>
    /// 近查询(测试环境不存在，预发布配置测试环境；正式环境配置预发布环境)
    /// </summary>
    public class PermissionOtherRepo : BaseRepository_OtherMongo<Permission, long>
    {
        /// <summary>
        /// 查询复制的权限点
        /// </summary>
        /// <param name="siteID"></param>
        /// <param name="perName"></param>
        /// <param name="isParent">是否组(组、权限点)</param>
        /// <returns></returns>
        public List<Permission> GetList(int siteID, string perName, bool isParent)
        {
            var entity = base.Get(x => x.SiteID == siteID && x.Name == perName);
            if (entity != null)
            {
                var filter = Filter.Empty;
                if (isParent)
                {
                    filter = Filter.Eq(nameof(Permission.ParentID), entity.ID);
                }
                else
                {
                    filter = Filter.Eq(nameof(Permission.ID), entity.ID);
                }
                return base.GetList(filter: filter);
            }
            else
            {
                return new List<Permission>();
            }

        }

    }

}
