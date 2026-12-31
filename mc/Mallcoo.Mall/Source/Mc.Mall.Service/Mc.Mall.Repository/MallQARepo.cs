using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallQARepo: MallSPBaseRepository_Mongo<MallQA, long>
    {
       
        #region 获取意见反馈数量
        /// <summary>
        /// 获取意见反馈数量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetMallQAReplyCount(long mallId)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.MallID), mallId));
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.IsReply), false));
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            return count;
        }
        #endregion

    }
}
