using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 第三方接口调用日志
    /// </summary>
    public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long>
    {
        /// <summary>
        /// 新增一条接口调用日志
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ThirdPartyApiLog Add(ThirdPartyApiLog model)
        {
            base.Insert(model);
            if (model.ID > 0)
            {
                return model;
            }
            else
            {
                return null;
            }
        }
    }
}
