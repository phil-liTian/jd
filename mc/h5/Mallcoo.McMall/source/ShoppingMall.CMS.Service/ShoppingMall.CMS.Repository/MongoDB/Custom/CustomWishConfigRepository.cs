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
using MongoDB.Repository;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 酉无忌寄语示例配置
    /// </summary>
    public class CustomWishConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomWishConfig, long>
    {

        public long GetCount(long mallId,  WishesType? wishesType, long? labelBackID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId,  wishesType, labelBackID);
            return this.Count(filter);
        }

        public List<CustomWishConfig> GetList(long mallId, WishesType? wishesType, long? labelBackID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId,  wishesType, labelBackID);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x => x.ID));
        }


        private FilterDefinition<CustomWishConfig> GetFilter(long mallId, WishesType? wishesType, long? labelBackID)
        {
            var filterList = new List<FilterDefinition<CustomWishConfig>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId  && x.Status == Status.Normal));

            if (wishesType.HasValue && wishesType.Value>0)
            {
                filterList.Add(Filter.Where(t => t.Type == wishesType.Value));
            }

            if (labelBackID.HasValue && labelBackID.Value>0)
            {
                filterList.Add(Filter.Where(t => t.LabelBackID == labelBackID.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 根据排序获取第一个默认寄语
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="labelID"></param>
        /// <returns></returns>
        public CustomWishConfig GetDefaultByLabelId(long mallID,long labelID) {
            var info= this.Get(x => x.MallID == mallID && x.Type == WishesType.WineLabel&&x.LabelBackID==labelID && x.Status == Status.Normal, sortExp: x => x.Sort, sortType: SortType.Descending);
            if (info != null) { return info; }
            info = this.Get(x => x.MallID == mallID && x.Type == WishesType.Common && x.Status == Status.Normal, sortExp: x => x.Sort, sortType: SortType.Descending);
            return info;
        }
    }
}
