using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mallcoo.Lib.Entity;
using Mall.Entity;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 第三方退款单关联关系
    /// </summary>
    public class Refund3TPMappingRepository : ShoppingMallBaseRepository_Mongo<Refund3TPMapping, long>
    {

        /// <summary>
        /// 获取第三方退款单关联数据
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public Refund3TPMapping GetByReturnOrderID(long returnOrderID)
        {
            return base.Get(x => x.ReturnOrderID == returnOrderID);
        }
    }
}
