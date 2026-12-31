using MallCoo.Framework.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ExpressFollowRepository : ShoppingMallBaseRepository_Mongo<ExpressFollow, long>
    {

        /// <summary>
        /// 根据expressId 获取物流跟踪信息
        /// </summary>
        /// <param name="expressId"></param>
        /// <returns></returns>
        public List<ExpressFollow> GetListByExpressNumber(string companyCode,string expressNumber) {
            return GetList(t => t.CompanyCode == companyCode&&t.ExpressNumber==expressNumber, sortExp:o=>o.FollowTime,sortType:SortType.Descending);
        }
       

    }
}
