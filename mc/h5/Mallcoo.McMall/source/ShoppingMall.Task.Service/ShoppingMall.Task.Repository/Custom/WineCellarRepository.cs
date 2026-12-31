using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 酒窖
    /// </summary>
    public class WineCellarRepository : ShoppingMallCustomBaseRep_Mongo<WineCellar, long>
    {
        /// <summary>
        /// 根据酒窖单Id集合获取酒窖单数据
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>
        public List<WineCellar> GetList(List<long> cellarIds)
        {
            var filter = Filter.Where(x => cellarIds.Contains(x.ID)&&x.Status==Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.MallID).Include(x => x.ID).Include(t => t.ExpireTime)
                .Include(t=>t.UID).Include(t => t.CellarStatus).Include(t=>t.Quantity)
                .Include(x=>x.COrderID).Include(t=>t.COrderDetailID).Include(t=>t.DepositName);
            return GetList(filter: filter, projection: project);
        }
    }
}
