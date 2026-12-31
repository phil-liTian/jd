using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class JDSendConfigRepository : ShoppingMallBaseRepository_Mongo<JDSendConfig, long>
    {
        /// <summary>
        /// 获取JDSendConfig对象
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public JDSendConfig GetByMallIDShopID(long mid, long sid)
        {
            return base.Get(x => x.MallID == mid && x.ShopID == sid, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
