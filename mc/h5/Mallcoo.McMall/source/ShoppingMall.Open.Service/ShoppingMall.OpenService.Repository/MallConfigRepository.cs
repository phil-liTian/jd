using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class MallConfigRepository : ShoppingMallBaseRepository_Mongo<MallConfig, long>
    {
        /// <summary>
        /// 获取所有使用积分商城的商场基本配置
        /// </summary>
        /// <returns></returns>
        public List<MallConfig> GetAll()
        {
            return GetList(x => x.IsPointMall);
        }

        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <returns></returns>
        public MallConfig GetByMallID(long mid)
        {
            return base.Get(x => x.MallID == mid, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
