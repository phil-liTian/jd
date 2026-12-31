using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 订单寄存历史配置
    /// </summary>
    public class OrderDepositRepository : ShoppingMallCustomBaseRep_Mongo<OrderDeposit, long>
    {
        /// <summary>
        /// 获取指定定制单集合对应的订单寄存配置集合
        /// </summary>
        /// <param name="cOrderIds"></param>
        /// <returns></returns>
        public List<OrderDeposit> GetListByCOrderIds(IEnumerable<long> cOrderIds)
        {
            var filter = Filter.Where(x => cOrderIds.Contains(x.COrderID));
            return GetList(filter);
        }
    }
}
