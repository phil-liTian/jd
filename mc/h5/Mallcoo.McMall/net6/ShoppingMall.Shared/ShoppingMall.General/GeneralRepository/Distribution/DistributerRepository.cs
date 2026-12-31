using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.Distribution
{
    /// <summary>
    /// 分销员表
    /// </summary>
    public class DistributerRepository : ShoppingMallBaseRepository_Mongo<Distributer, long>
    {
        /// <summary>
        /// 分销总客户数+1
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="distributerNo"></param>
        public void IncTotalCustomer(long mallID, string distributerNo)
        {
            var filter = Filter.Where(x => x.DistributerNo == distributerNo && x.MallID == mallID);
            var update = Update.Inc(x => x.TotalCustomer, 1);

            UpdateOne(filter, update);
        }
    }
}
