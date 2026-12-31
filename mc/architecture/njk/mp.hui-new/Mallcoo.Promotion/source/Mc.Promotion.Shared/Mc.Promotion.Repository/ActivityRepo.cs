using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 活动仓储层
    /// </summary>
    public class ActivityRepo : MallSPBaseRepository_Mongo<Mall.Entity.Promotion, long>
    {
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="activiIDList">活动ID列表</param>
        /// <param name="mallIDList">商场列表</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetActivityListByIDList(List<long> activiIDList, List<long> mallIDList)
        {
            var filter = Filter.Where(x => x.UsedForType == Mall.Enum.PromotionUsedForType.Activity);
            if (activiIDList != null && activiIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => activiIDList.Contains(x.ID));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => mallIDList.Contains(x.MallID));
            }
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="idList">Id集合</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetActivityList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID, idList);
            var projection = Projection.Include(x => x.StartTime)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.SignStartTime);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetByIDList(long mallID, List<long> idList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.In(x => x.ID, idList)
                );
            var projection = Projection.Exclude(x => x.ArticleList)
                .Exclude(x => x.Article)
                .Exclude(x => x.MemberLimit)
                .Exclude(x => x.RewardPlanList)
                .Exclude(x => x.PSingleFieldList)
                .Exclude(x => x.Pact)
                .Exclude(x => x.WeixinRelay);

            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion
    }
}