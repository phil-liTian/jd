using ShoppingMall.Entity.MsgPool;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.MsgPool
{
    /// <summary>
    /// 消息订阅配置
    /// </summary>
    public class MsgSubConfigRepository : ShoppingMallBaseRepository_Mongo<MsgSubConfig, long>
    {
        /// <summary>
        /// 查看是否商场是否订阅
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productSource"></param>
        /// <returns></returns>
        public bool IsSubscribe(long mallId, ProductSource3TP productSource)
        {
            return Exists(x => x.MallID == mallId && x.ProductSource == productSource);
        }

        /// <summary>
        /// 查看是否商场是否订阅
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productSource"></param>
        /// <returns></returns>
        public List<long> IsSubscribe(List<long> mallIds, ProductSource3TP productSource)
        {
            var filter = Filter.Where(x => mallIds.Contains(x.MallID) && x.ProductSource == productSource);
            var project = Projection.Include(x => x.MallID);
            return GetList(filter,project).Select(x=>x.MallID).ToList();
        }
    }
}
