using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    public  class ShopBaseConfigGeneralRepository : ShoppingMallBaseRepository_Mongo<ShopBaseConfig, long>
    {

        /// <summary>
        /// 获取商户基础配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public ShopBaseConfig GetOne(long mallId,long shopId)
        {
            return Get(x => x.MallID == mallId && x.ShopID == shopId);
        }
    }
}
