using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制数据统计表
    /// </summary>
    public class CustomStatisticsRepository : ShoppingMallCustomBaseRep_Mongo<CustomActivityStatistics, long>
    {
        public Tuple<long, List<CustomActivityStatistics>> GetPageList(long mallID,string productName,bool? isOnline,int pageIndex=1,int pageSize=10) {
            var filter = Filter.Where(x => x.MallID == mallID&& x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(productName)) {
                filter = Filter.And(filter, Filter.Where(x => x.ProductName.Contains(productName)));
            }
            if (isOnline.HasValue) {
                filter = Filter.And(filter, Filter.Where(x => x.IsOnline==isOnline.Value));
            }
            var count = Count(filter:filter);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x=>x.Status);
            var sort = Sort.Descending(x => x.ID);
            var list= GetList(filter: filter, projection: project,sort: sort,limit:pageSize,skip:(pageIndex-1)*pageSize);
            return new Tuple<long, List<CustomActivityStatistics>>(count,list);
        }
    }
}
