using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 清关信息
    /// </summary>
    public class CustomClearanceInfoRepository : ShoppingMallBaseRepository_Mongo<CustomClearanceInfo, string>
    {
        /// <summary>
        /// 根据用户ID获取一条对应的清关信息
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public CustomClearanceInfo GetByUid(long uid)
        {
            return Get(x => x.UserID == uid);
        }

        /// <summary>
        /// 新增或编辑清关信息到数据库中
        /// </summary>
        /// <param name="entity"></param>
        public void InsertOrUpdateByUid(CustomClearanceInfo entity)
        {
            var filter = Filter.Where(x => x.UserID == entity.UserID);
            var update = Update.Set(x => x.UserID, entity.UserID)
                .Set(x => x.IdentityName, entity.IdentityName)
                .Set(x => x.IdentityNo, entity.IdentityNo)
                .Set(x => x.UpdateTime, entity.UpdateTime);
            //注：用 UpdateMany 是怕并发，导致增加了多条
            UpdateMany(filter, update, true);
        }
    }
}
