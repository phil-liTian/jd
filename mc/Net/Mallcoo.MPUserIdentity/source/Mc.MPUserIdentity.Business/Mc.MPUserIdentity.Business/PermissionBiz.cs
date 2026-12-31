using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 权限业务
    /// </summary>
    public class PermissionBiz
    {
        /// <summary>
        /// 权限系仓储
        /// </summary>
        PermissionRepo permissionRep
        {
            get { return RepositoryContainer.Resolve<PermissionRepo>(); }
        }

        /// <summary>
        /// 其他库权限点
        /// </summary>
        PermissionOtherRepo permissionOtherRep
        {
            get { return RepositoryContainer.Resolve<PermissionOtherRepo>(); }
        }

        /// <summary>
        /// 角色仓储
        /// </summary>
        RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }

        #region 通过角色查询权限

        /// <summary>
        /// 通过角色IDList查询权限
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="idList">角色ID集合</param>
        /// <returns></returns>
        public List<Permission> GetPermissionList(out long count, List<long> idList, int? siteID=0)
        {
            var permissionIDList=roleRep.GetPermissionIDList(idList: idList);
            if (permissionIDList.Count > 0)
            {
                return permissionRep.GetPermissionList(out count, permissionIDList: idList, siteID: siteID);
            }
            else
            {
                count = 0;
                return null;
            }
        }


        #endregion

        #region 查询可复制权限点

        /// <summary>
        /// 查询复制的权限点
        /// </summary>
        /// <param name="siteID"></param>
        /// <param name="perName"></param>
        /// <param name="isParent">是否组(组、权限点)</param>
        /// <returns></returns>
        public List<Permission> GetCopyPermissionList(int siteID, string perName, bool isParent)
        {
            return permissionOtherRep.GetList(siteID: siteID,perName:perName, isParent: isParent);
        }

        /// <summary>
        /// 找到更新，找不到插入
        /// </summary>
        /// <param name="entity"></param>
        public void FindUpdateOrInsert(Permission entity)
        {
            permissionRep.FindUpdateOrInsert(entity: entity);
        }

        #endregion 

        #region 查询所有父类

        /// <summary>
        /// 查询所有父类
        /// </summary>
        /// <returns></returns>
        public List<Permission> GetGroupPermission(int? siteID=0,List<long> perIDList=null)
        {
            long count=0;
            return permissionRep.GetPermissionList(out count, IsParent: true, siteID: siteID,permissionIDList: perIDList);
        }
        #endregion 

        #region 查询所有权限点
        /// <summary>
        /// 查询所有权限点
        /// </summary>
        /// <returns></returns>
        public List<Permission> GetAllPermissionList(int? siteID = 0, List<long> perIDList = null)
        {
            long count = 0;
            return permissionRep.GetPermissionList(out count,siteID:siteID,permissionIDList:perIDList);
        }


        

        #endregion 

        #region 判断权限名称是否存在
        /// <summary>
        /// 判断权限名称是否存在
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsNameExists(string name,int siteID,long? pid=0)
        {
            return permissionRep.JudgeRepeat(siteID: siteID, pName: name, pid: pid);
        }

        #endregion 

        #region 权限新增
        /// <summary>
        /// 权限新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public bool PermissionAdd(Permission entity)
        {
           permissionRep.Insert(entity);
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

        #region 权限修改
        /// <summary>
        /// 权限新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>是否成功</returns>
        public bool PermissionUpdate(Permission entity)
        {
           var model= permissionRep.FindOneAndUpdate((x => x.ID == entity.ID),
                  u => u.Set(x => x.Name, entity.Name)
                        .Set(x => x.ParentID, entity.ParentID)
                        .Set(x=>x.SiteID,entity.SiteID)
                        .Set(x=>x.Desc,entity.Desc));
           return model != null;
        }
        #endregion

        #region 权限删除
        /// <summary>
        /// 权限删除
        /// </summary>
        /// <param name="permissionID">权限点ID</param>
        /// <returns>是否成功</returns>
        public bool PermissionDelete(long permissionID)
        {
            permissionRep.DeleteOne(permissionID);
            var list = permissionRep.GetList(x => x.ParentID == permissionID).ToList();
            if (list != null && list.Count > 0)
            {
                permissionRep.DeleteMany(x => x.ParentID == permissionID);
            }
            return true;
        }

        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询权限
        /// </summary>
        /// <param name="permissionID">ID</param>
        /// <returns>权限实体</returns>
        public Permission GetPermission(long permissionID)
        {
            return permissionRep.Get(permissionID);
        }
        #endregion 
    }
}
