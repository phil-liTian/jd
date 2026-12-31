using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 用户相关信息
    /// </summary>
    public class ShoppingUserRepository : ShoppingMallCustomBaseRep_Mongo<ShoppingUser, long>
    {
    }
}
