using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 拼团阶梯表
    /// </summary>
    public class GroupLadderRepository : ShoppingMallBaseRepository_Mongo<GroupLadder, long>
    {
        /// <summary>
        /// 获取拼团阶梯
        /// </summary>
        /// <param name="gaIds"></param>
        /// <returns></returns>
        public List<GroupLadder> GetList(List<long> gaIds) {
            var filter = Filter.Where(x => gaIds.Contains(x.GAID));
            return GetList(filter: filter);
        }
    }
}
