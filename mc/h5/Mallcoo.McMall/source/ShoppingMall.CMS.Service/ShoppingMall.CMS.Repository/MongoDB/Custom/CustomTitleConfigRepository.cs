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
    /// 商品定制活动主题
    /// </summary>
    public class CustomTitleConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomTitleConfig, long>
    {
        public Tuple<long, List<CustomTitleConfig>> GetPageList(long mallID, string title, CustomTitleConfigLabelType labelType, CustomTitleConfigStatus configStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status==Mallcoo.Lib.Enum.Status.Normal);
            if (labelType != 0) {
                filter &= Filter.Where(x => x.LabelType == labelType);
            }
            if (configStatus != 0) {
                filter &= Filter.Where(x => x.ConfigStatus == configStatus);
            }
            if (!string.IsNullOrWhiteSpace(title)) {
                filter &= Filter.Where(x => x.Name.Contains(title));
            }
            var sort = Sort.Descending(x => x.ID);
            var count = this.Count(filter);
            var list = this.GetList(filter: filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CustomTitleConfig>>(count,list);
        }
    }
}
