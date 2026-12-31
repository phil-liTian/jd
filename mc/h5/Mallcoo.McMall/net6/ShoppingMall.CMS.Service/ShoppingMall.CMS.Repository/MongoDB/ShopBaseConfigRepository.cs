
using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class ShopBaseConfigRepository : ShoppingMallBaseRepository_Mongo<ShopBaseConfig, long>
    {
        /// <summary>
        /// 更新实体
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateEnitiy(ShopBaseConfig entity)
        {
            var filter = Filter.Where(x => x.MallID == entity.MallID && x.ShopID == entity.ShopID);
            var oldEntity = base.Get(filter);
            //有则修改
            var update = Update
                .Set(x => x.Updator, entity.Updator)
                .Set(x => x.UpdatorID, entity.UpdatorID)
                .Set(x => x.UpdateTime, entity.UpdateTime);

            if (oldEntity.IsOpenStockUp != entity.IsOpenStockUp)
            {
                update = update.Set(x => x.IsOpenStockUp, entity.IsOpenStockUp);
            }
            if (oldEntity.IsOpenMgMessage != entity.IsOpenMgMessage)
            {
                update = update.Set(x => x.IsOpenMgMessage, entity.IsOpenMgMessage);
            }
            if (oldEntity.MgMessageType != entity.MgMessageType)
            {
                update = update.Set(x => x.MgMessageType, entity.MgMessageType);
            }
            update = update.Set(x => x.UserIds, entity.UserIds);

            UpdateOne(filter, update);
        }
    }
}
