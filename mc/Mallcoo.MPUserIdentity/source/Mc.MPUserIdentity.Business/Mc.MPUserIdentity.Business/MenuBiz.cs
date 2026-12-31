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
    /// 菜单业务
    /// </summary>
    public class MenuBiz
    {
        /// <summary>
        /// 菜单系仓储
        /// </summary>
        MenuRepo menuRep
        {
            get { return RepositoryContainer.Resolve<MenuRepo>(); }
            
        }

        #region 菜单新增
        /// <summary>
        /// 菜单新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public bool MenuAdd(Menu entity)
        {
          return menuRep.MenuAdd(entity);
           
        }
        #endregion

        /// <summary>
        /// 通过菜单ID查询
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Menu GetMenu(long uid)
        {
            return menuRep.Get(uid);
        }

        #region 权限修改
        /// <summary>
        /// 权限新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>是否成功</returns>
        public bool MenuUpdate(Menu entity)
        {

            return menuRep.UpdateMenu(entity);
        }
        #endregion

        /// <summary>
        /// 模糊查询
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">是否分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页数</param>
        /// <returns>所有角色</returns>
        public List<Menu> GetAllMenuList(out long count, string keyword = "", bool ifPadding = false, int pageIndex = 1, int pageSize = 20)
        {
            return menuRep.GetMenuList(out count, keyword: keyword, ifPadding: ifPadding, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 判断菜单是否存在
        /// </summary>
        /// <param name="appID"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public bool IsMenuExists(int appID,int siteID)
        {
            return menuRep.IsMenuExists(appID, siteID);
        }

        /// <summary>
        /// 判断菜单是否存在
        /// </summary>
        /// <param name="appID"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public Menu GetMenu(int appID, int siteID)
        {
            return menuRep.GetMenu(appID, siteID);
        }

        /// <summary>
        /// 角色删除
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>结果</returns>
        public bool DelMenu(long id)
        {
            return menuRep.DelMenu(id);
        }

    }
}
