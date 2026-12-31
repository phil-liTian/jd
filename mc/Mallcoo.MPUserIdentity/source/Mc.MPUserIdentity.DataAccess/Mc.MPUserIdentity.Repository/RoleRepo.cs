using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 角色仓储
    /// </summary>
    public class RoleRepo : BaseRepository_Mongo<Role, long>
    {
        #region 查询
        /// <summary>
        /// 通过角色ID查询角色列表
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="idList">角色ID集合</param>
        /// <param name="isDefault">查询状态</param>
        /// <returns>角色列表</returns>

        public List<Role> GetRoleList(out long count, List<long> idList, bool isDefault = true)
        {
            var filter = Filter.Empty;
            //条件拼接
            if (idList != null && idList.Count > 0)
            {
                filter = filter & Filter.Where(x => idList.Contains(x.ID));
            }
            return GetPageList(out count, filter, isPagging: false, sort: Sort.Descending(x => x.ID));
        }

        /// <summary>
        /// 通过IDList查询并且包含那个权限点
        /// </summary>
        /// <param name="idList"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<Role> GetRoleListBExists(List<long> idList, long pid)
        {
            var filter = Filter.Where(x => idList.Contains(x.ID) && x.PermissionIDList.Contains(pid));
            return base.GetList(filter: filter);
        }

        /// <summary>
        /// 角色IDlist查询权限点
        /// </summary>
        /// <param name="roleIDList"></param>
        /// <returns></returns>
        public List<long> GetRolePermissionList(List<long> roleIDList)
        {
            long count = 0;
            var filter = Filter.In(nameof(Role.ID), roleIDList);
            var roleList = GetPageList(out count, filter, isPagging: false);
            List<long> perIDList = new List<long>();
            if (roleIDList != null && roleIDList.Count > 0)
            {
                foreach (var item in roleList)
                {
                    perIDList.AddRange(item.PermissionIDList);
                }
            }
            return perIDList;
        }

        /// <summary>
        /// 通过商场ID查询商场角色
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public List<Role> GetRoleListByMallId(long mallId)
        {
            var filter = Filter.Where(x => x.MallID == mallId);
            return base.GetList(filter: filter);
        }


        /// <summary>
        /// 通过角色ID查询角色列表
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="idList">角色ID集合</param>
        /// <param name="mallidList">商场ID集合</param>
        /// <returns>角色列表</returns>

        public List<Role> GetRoleList(out long count, List<long> idList, List<long?> mallidList)
        {
            var filter = Filter.Empty;
            //条件拼接
            if (idList != null && idList.Count > 0 && mallidList != null && mallidList.Count > 0)
            {
                filter = filter & Filter.Where(x => (idList.Contains(x.ID) && (!(x.MallID.HasValue) || (x.MallID.HasValue && x.MallID.Value == 0))) || mallidList.Contains(x.MallID));
            }
            else
            {
                if (idList != null && idList.Count > 0)
                {
                    filter = filter & Filter.Where(x => idList.Contains(x.ID));
                }
                //if (mallid.HasValue)
                //{
                //    filter = filter & Filter.Where(x => x.MallID == mallid.Value);
                //}
                if (mallidList != null && mallidList.Count > 0)
                {
                    filter = filter & Filter.Where(x => mallidList.Contains(x.MallID));
                }

            }
            return GetPageList(out count, filter, isPagging: false, sort: Sort.Ascending(x => x.ID));
        }

        /// <summary>
        /// 通过角色ID查询权限ID集合
        /// </summary>
        /// <param name="idList">角色ID集合</param>
        /// <returns>权限ID集合</returns>
        public List<long> GetPermissionIDList(List<long> idList)
        {
            long count = 0;
            var roleList = GetRoleList(out count, idList);
            var longList = new List<long>();
            if (roleList.Count > 0)
            {
                foreach (var item in roleList)
                {
                    longList.AddRange(item.PermissionIDList);
                }
                return longList;
            }
            else
            {
                return longList;
            }
        }

        /// <summary>
        /// 获取所有通用角色
        /// </summary>
        /// <returns></returns>
        public List<Role> GetCurrencyRoleList()
        {
            var filter = Filter.Where(x => x.RoleType == RoleType.Currency);
            var sort = Sort.Ascending(x => x.ID);
            return GetList(filter: filter, sort: sort);
        }


        /// <summary>
        /// 通过角色ID查询角色列表(通用角色与商场角色(暂时给运营类型的用户使用))
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="idList">角色ID集合</param>
        /// <param name="mallidList">商场ID集合</param>
        /// <returns>角色列表</returns>

        public List<Role> GetRoleList2(out long count, List<long> idList, List<long?> mallidList)
        {
            var filter = Filter.Ne(nameof(Role.ID), 1);
            //条件拼接
            if (idList != null && idList.Count > 0 && mallidList != null && mallidList.Count > 0)
            {
                filter = filter & Filter.Where(x => (idList.Contains(x.ID) && (!(x.MallID.HasValue) || (x.MallID.HasValue && x.MallID.Value == 0))) || mallidList.Contains(x.MallID) || !(x.MallID.HasValue) || (x.MallID.HasValue && x.MallID.Value == 0));
            }
            else
            {
                if (idList != null && idList.Count > 0)
                {
                    filter = filter & Filter.Where(x => idList.Contains(x.ID) || !(x.MallID.HasValue) || (x.MallID.HasValue && x.MallID.Value == 0));
                }
                if (mallidList != null && mallidList.Count > 0)
                {
                    filter = filter & Filter.Where(x => mallidList.Contains(x.MallID));
                }

            }
            return GetPageList(out count, filter, isPagging: false, sort: Sort.Ascending(x => x.ID));
        }

        /// <summary>
        /// 查询所有有效角色(admin使用)
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <returns>角色列表</returns>

        public List<Role> GetRoleList3(out long count)
        {
            var filter = Filter.Empty;

            return GetPageList(out count, filter, isPagging: false, sort: Sort.Ascending(x => x.ID));
        }

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="roleType">角色类型(0:所有；1:通用；2:商场；)</param>
        /// <param name="mallidList">商场IDList</param>
        /// <param name="roleIDList">角色列表</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页</param>
        /// <returns>角色集合</returns>
        public List<Role> GetRoleList1(out long count, int roleType, List<long> mallidList, List<long> roleIDList, string keyword = "", bool ifPadding = false, int pageIndex = 1, int pageSize = 20)
        {

            var filter = Filter.Empty;
            if (mallidList != null && mallidList.Count > 0 && roleIDList != null && roleIDList.Count > 0)
            {
                filter = filter & Filter.Or(Filter.In(nameof(Role.MallID), mallidList), Filter.In(nameof(Role.ID), roleIDList));
            }
            else
            {
                if (mallidList != null && mallidList.Count > 0)
                {
                    filter = filter & Filter.In(nameof(Role.MallID), mallidList);
                }
                else if (roleIDList != null && roleIDList.Count > 0)
                {
                    filter = filter & Filter.In(nameof(Role.ID), roleIDList);
                }
            }

            if (roleType > 0)
            {
                filter = filter & Filter.Where(x => x.RoleType == (RoleType)roleType);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(keyword) || x.Desc.Contains(keyword));
            }

            var sort = Sort.Ascending(x => x.ID);
            return GetPageList(out count, filter, isPagging: ifPadding, pageIndex: pageIndex, pageSize: pageSize, sort: sort).ToList();
        }

        /// <summary>
        /// 判断角色名称是否存在
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <returns>结果</returns>
        public bool IsNameExists(string name)
        {
            var entity = base.Get(x => x.Name == name);
            if (entity != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 修改用户时判断用户名称是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsNameExistsByID(long id, string name)
        {
            var entity = base.Get(x => x.ID != id && x.Name == name);
            if (entity != null)
                return true;
            else
                return false;
        }


        /// <summary>
        /// 根据ID查询角色实体
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>实体</returns>
        public Role GetEntity(long id)
        {
            return base.Get(id: id);
        }

        /// <summary>
        /// 根据ID集合查询角色列表
        /// </summary>
        /// <param name="ids">角色ID集合</param>
        public List<Role> GetListByIds(List<long> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<Role>();
            }
            var filter = Filter.Where(x => ids.Contains(x.ID));
            return GetList(filter);
        }

        #endregion

        #region 角色新增、修改、删除

        /// <summary>
        /// 角色新增
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns>结果</returns>
        public bool RoleAdd(Role entity)
        {
            base.Insert(entity);
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 角色修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>结果</returns>
        public bool UpdateRole(Role entity)
        {
            var filter = Filter.Eq(x => x.ID, entity.ID);
            var result = base.FindOneAndUpdate(filter, entity);
            return result != null;
        }

        /// <summary>
        /// 根据角色名称查询
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public Role GetRoleByName(string roleName)
        {
            return base.Get(x => x.Name.ToLower() == roleName);
        }

        /// <summary>
        /// 角色删除
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>返回结果</returns>
        public bool DelRole(long id)
        {
            //var model = base.FindAndModify((x => x.ID == id),
            //   u => u.Set(x => x.Status, Status.Deleted)
            //         .Set(x => x.UpdateTime, DateTime.Now));
            //if (model != null)
            //    return true;
            //else
            //    return false;
            base.DeleteOne(x => x.ID == id);
            return true;
        }


        #endregion


        #region 刷数据仓储

        public List<Role> GetRoleListByPerIdList(long perId)
        {
            var filter = Filter.Eq(nameof(Role.PermissionIDList), perId);
            return base.GetList(filter: filter);
        }

        public bool ModifyRolePerIdListById(long id, List<long> perIdList)
        {
            var filter = Filter.Eq(nameof(Role.ID), id);
            var update = Update.Set(nameof(Role.PermissionIDList), perIdList);
            var findEn = base.FindOneAndUpdate(filter: filter, update: update);
            return findEn != null;
        }

        #endregion


    }
}
