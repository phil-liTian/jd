using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 京东进件状态表仓储
    /// </summary>
    public interface IJdaShopApplyMentOrderStateRepository : IMongoRepository<JdaShopApplyMentOrderState, string>
    {
        ///// <summary>
        ///// 根据Id获取进件订单
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //Task<JdaShopApplyMentOrderState> GetOrderStateInfoById(string id);
    }
}
