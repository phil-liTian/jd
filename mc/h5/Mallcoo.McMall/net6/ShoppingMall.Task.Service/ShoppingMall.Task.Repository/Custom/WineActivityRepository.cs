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
    /// 酒局活动
    /// </summary>
    public class WineActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineActivity, long>
    {
        /// <summary>
        /// 根据ID集合，获取其对应的酒局活动集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<WineActivity> GetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));

            return GetList(filter);
        }
    }
}
