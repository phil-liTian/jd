using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB.PointsCash
{
    /// <summary>
    /// 积分抵现活动
    /// </summary>
    public class PointsCashActivityRepository : ShoppingMallBaseRepository_Mongo<PointsCashActivity, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="isOnline"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<long, List<PointsCashActivity>> GetList(long mallID, string name, int onlineStatus, int pageIndex, int pageSize)
        {
            var filter = GetFiler(mallID,name, onlineStatus);
            var count = this.Count(filter);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x => x.Status)
                .Exclude(x => x.FoldConfigList);
            var sort = Sort.Descending(x => x.ID);

            var list = GetList(filter, project, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<PointsCashActivity>>(count,list);
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="isOnline"></param>
        /// <returns></returns>
        private FilterDefinition<PointsCashActivity> GetFiler(long mallID, string name, int onlineStatus)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(name)) {
                filter &= Filter.Where(x => x.Name.Contains(name));
            }
            if (onlineStatus == 1)
            {
                filter &= Filter.Where(x => x.IsOnline);
            }
            else if (onlineStatus == 2) {
                filter &= Filter.Where(x => !x.IsOnline);
            }
            return filter;
        }

    }
}
