using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class CustomTitleTemplateRepository : ShoppingMallCustomBaseRep_Mongo<CustomTitleTemplate, long>
    {
        /// <summary>
        /// 获取主题下所有的模板
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<CustomTitleTemplate> GetList(long mid, long titleId,  int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, titleId);
            return this.GetPageList(filter, pi, ps, Sort.Descending(t => t.Sort));
        }

        public long GetCount(long mid, long titleId)
        {
            var filter = GetListFilter(mid, titleId);
            return this.Count(filter);
        }


        private FilterDefinition<CustomTitleTemplate> GetListFilter(long mid,long titleId)
        {
            var filterList = new List<FilterDefinition<CustomTitleTemplate>>();

            filterList.Add(Filter.Where(t => t.MallID == mid && t.TitleConfigID==titleId && t.Status == Status.Normal
            &&t.TemplateStatus==Enum.Custom.CustomTitleConfigStatus.OnLine));

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
