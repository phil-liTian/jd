using MongoDB.Driver;
using MongoDB.Driver.Linq;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class LabelRepository : ShoppingMallBaseRepository_Mongo<Label, long>
    {
        /// <summary>
        /// 根据id集合获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Label> GetListByIds(long mallId, List<long> ids, LabelType type)
        {
            var filter = Filter.Where(x => x.MallID == mallId && ids.Contains(x.ID) && x.LabelType == type && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Desc);
            var sort = Sort.Combine(new List<SortDefinition<Label>>
            {
                Sort.Descending(x=>x.Sort),
                Sort.Descending(x=>x.ID)
            });
            return GetList(filter, project, sort);
        }

        /// <summary>
        /// 获取指定商场的全部正常标签
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">标签类型</param>
        /// <returns></returns>
        public List<Label> GetListByMall(long mallId, LabelType type)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.LabelType == type && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Desc).Include(x => x.LabelScope);
            var sort = Sort.Descending(x => x.Sort).Descending(x => x.ID);

            return GetList(filter, project, sort);
        }


        /// <summary>
        /// 获取指定商场的全部正常标签
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">标签类型</param>
        /// <returns></returns>
        public List<Label> GetListByGroup(long groupId, LabelType type)
        {
            var filter = Filter.Where(x => x.GroupID == groupId && x.LabelType == type && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Desc).Include(x => x.LabelScope);
            var sort = Sort.Descending(x => x.Sort).Descending(x => x.ID);

            return GetList(filter, project, sort);
        }
    }
}
