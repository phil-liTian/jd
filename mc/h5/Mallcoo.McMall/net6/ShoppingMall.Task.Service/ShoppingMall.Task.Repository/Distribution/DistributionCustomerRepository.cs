using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class DistributionCustomerRepository : ShoppingMallBaseRepository_Mongo<DistributionCustomer, long>
    {
        /// <summary>
        /// 根据分销员编号_用户UID获取分销商品统计信息
        /// </summary>
        /// <param name="distributerIDs"></param>
        /// <param name="uids"></param>
        /// <returns></returns>
        public List<DistributionCustomer> GetDistributionCustomers(List<string> distributerNos, List<long> uids)
        {
            return base.GetList(x => distributerNos.Contains(x.DistributerNo) && uids.Contains(x.UID) );
        }
    }
}
