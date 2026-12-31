using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class TodoRepo : MallSPBaseRepository_Mongo<Todo, long>
    {
        #region 获取待处理事项列表
        /// <summary>
        /// 获取待处理事项列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<Todo>, long>> GetList(int pageIndex, int pageSize=20)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.ID), skip: skip);
            return new Tuple<List<Todo>, long>(dataList, count);
        }
        #endregion

      
    }
}
