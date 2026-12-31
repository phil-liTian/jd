using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制商品配置信息
    /// </summary>
    public class CustomConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomConfig, long>
    {
    }
}
