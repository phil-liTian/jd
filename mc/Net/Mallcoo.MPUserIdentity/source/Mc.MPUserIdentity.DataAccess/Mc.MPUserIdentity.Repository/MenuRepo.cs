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
    /// 菜单仓储
    /// </summary>
    public class MenuRepo : BaseMenuRepo_SP_Mall_Mongo<Menu, long>
    {
                  

        #region 菜单新增、修改、删除

        /// <summary>
        /// 菜单新增
        /// </summary>
        /// <param name="entity">菜单实体</param>
        /// <returns>结果</returns>
        public bool MenuAdd(Menu entity)
        {
           base.Insert(entity);
           if (entity.ID > 0)
               return true;
           else
               return false;
        }

       
        public bool IsMenuExists(int appID,int siteID)
        {
            return base.Get(x => x.AppID == appID && x.SiteID==siteID)!=null? true:false;
           
        }

        public Menu GetMenu(int appID, int siteID)
        {
            
            
            List<Menu> menulst = base.GetList(Filter.Eq(nameof(Menu.AppID), appID)).ToList();
            Menu menu = menulst.Where(x => x.AppID == appID && x.SiteID == siteID).FirstOrDefault();
            if (menu==null)
            {
                menu = menulst.Where(x => x.AppID == appID && x.SiteID == 0).FirstOrDefault();
            }
            return menu;
          
        }

        /// <summary>
        /// 菜单修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>结果</returns>
        public bool UpdateMenu(Menu entity)
        {
            var model = base.FindOneAndUpdate((x => x.ID == entity.ID),
                u => u.Set(x => x.MenuName, entity.MenuName)
                    .Set(x => x.SiteID, entity.SiteID)
                      .Set(x => x.AppID, entity.AppID)
                      .Set(x => x.MenuXML, entity.MenuXML)
                      .Set(x => x.UpdatorID, entity.UpdatorID)
                      .Set(x => x.Updator, entity.Updator)
                      .Set(x => x.UpdateTime, entity.UpdateTime)
                    );
            if (model != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 根据菜单名称查询
        /// </summary>
        /// <param name="MenuName"></param>
        /// <returns></returns>
        public Menu GetMenuByName(string MenuName)
        {
            return base.Get(x => x.MenuName.ToLower() == MenuName);
        }

        /// <summary>
        /// 菜单删除
        /// </summary>
        /// <param name="id">菜单ID</param>
        /// <returns>返回结果</returns>
        public bool DelMenu(long id)
        {
            
            base.DeleteOne(x => x.ID == id);
            return true;
        }


        #endregion

        /// <summary>
        /// 查询所有
        /// </summary>
        /// <param name="count">影响行数</param>
        /// <param name="keyword">模糊</param>
        /// <param name="ifPadding">分页</param>
        /// <param name="pageIndex">页</param>
        /// <param name="pageSize">每页</param>
        /// <returns>菜单集合</returns>
        public List<Menu> GetMenuList(out long count,  string keyword = "", bool ifPadding = false, int pageIndex = 1, int pageSize = 20)
        {
            

            var filter = Filter.Empty;
          

            var sort = Sort.Ascending(x => x.ID);
            return GetPageList(out count, filter, isPagging: ifPadding, pageIndex: pageIndex, pageSize: pageSize, sort: sort).ToList();
        }

    }
}
