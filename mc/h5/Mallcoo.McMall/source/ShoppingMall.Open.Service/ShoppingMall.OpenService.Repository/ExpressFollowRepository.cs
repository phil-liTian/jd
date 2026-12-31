using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 快递明细信息仓储
    /// </summary>
    public class ExpressFollowRepository : ShoppingMallBaseRepository_Mongo<ExpressFollow, long>
    {
    }
}
