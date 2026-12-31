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
    /// 字典业务
    /// </summary>
    public class MenuDictBiz
    {
        /// <summary>
        /// 字典系仓储
        /// </summary>
        MenuDictRepo menuDictRep
        {
            get { return RepositoryContainer.Resolve<MenuDictRepo>(); }
        }       


        #region 字典新增
        /// <summary>
        /// 字典新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public bool MenuDictAdd(MenuDict entity)
        {
          return menuDictRep.MenuDictAdd(entity);
           
        }
        #endregion 

        #region 字典修改
        /// <summary>
        /// 字典新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>是否成功</returns>
        public bool MenuDictUpdate(MenuDict entity)
        {

            return menuDictRep.UpdateMenuDict(entity);
        }
        #endregion

        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <returns></returns>
        public List<MenuDict> GetMenuDictList()
        {
            return menuDictRep.GetMenuDictList();
        }

    }
}
