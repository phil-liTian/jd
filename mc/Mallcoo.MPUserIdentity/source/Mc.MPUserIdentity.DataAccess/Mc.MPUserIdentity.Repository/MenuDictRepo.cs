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
    public class MenuDictRepo : BaseMenuRepo_SP_Mall_Mongo<MenuDict, long>
    {
                  

        #region 菜单新增、修改、删除

        /// <summary>
        /// 菜单新增
        /// </summary>
        /// <param name="entity">菜单实体</param>
        /// <returns>结果</returns>
        public bool MenuDictAdd(MenuDict entity)
        {
           base.Insert(entity);
           if (entity.ID > 0)
               return true;
           else
               return false;
        }

        /// <summary>
        /// 菜单修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns>结果</returns>
        public bool UpdateMenuDict(MenuDict entity)
        {
            var model = base.FindOneAndUpdate((x => x.ID == entity.ID),
                u => u.Set(x => x.MenuDictDesc, entity.MenuDictDesc)
                    .Set(x => x.TypeID, entity.TypeID)
                      .Set(x => x.TypeValue, entity.TypeValue)                 
                      .Set(x => x.UpdateTime, DateTime.Now)
                    );
            if (model != null)
                return true;
            else
                return false;
        }

       
        /// <summary>
        /// 菜单删除
        /// </summary>
        /// <param name="id">菜单ID</param>
        /// <returns>返回结果</returns>
        public bool DelMenuDict(long id)
        {
            
            base.DeleteOne(x => x.ID == id);
            return true;
        }


        #endregion 

        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <returns></returns>
        public List<MenuDict> GetMenuDictList()
        {
            return base.GetList(sortExp: x => x.TypeID, sortType: MongoDB.Repository.SortType.Ascending).ToList();
        }

    }
}
