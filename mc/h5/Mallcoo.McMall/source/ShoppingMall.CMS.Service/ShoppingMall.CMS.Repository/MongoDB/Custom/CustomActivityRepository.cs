using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 商品定制活动
    /// </summary>
    public class CustomActivityRepository : ShoppingMallCustomBaseRep_Mongo<CustomActivity, long>
    {

        public List<CustomActivity> GetListByIds(long mallId, List<long> actIds)
        {
            var filter = Filter.Where(x => x.MallID == mallId && actIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.ProductID).Include(x => x.IsOnline).Include(x => x.ID);
            return GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取活动列表 仅返回ID 与ProductID
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CustomActivity> GetListForSelect(long mallId, bool isOnline, List<ActTypeEnum> actTypes)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (isOnline) {
                filter &= Filter.Where(x => x.IsOnline);
            }
            if (actTypes != null && actTypes.Count > 0) {
                filter &= Filter.Where(x => actTypes.Contains(x.ActType));
            }
            var project = Projection.Include(x => x.ProductID).Include(x => x.ID).Include(x=>x.ActType);
            var sort = Sort.Descending(x => x.IsOnline);
            return GetList(filter: filter, projection: project, sort: sort);
        }

        /// <summary>
        /// 根据活动类型获取活动Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actType"></param>
        /// <returns></returns>
        public List<long> GetExcludeIds(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID 
            && (x.ActType == ActTypeEnum.Creation || (x.ActType == ActTypeEnum.Normal && x.Status != Status.Normal)));
            var project = Projection.Include(x => x.ID);
            return GetList(filter: filter, projection: project).Select(x => x.ID).ToList();
        }
    }
}
