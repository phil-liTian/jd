using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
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
