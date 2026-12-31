using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class OrderPromotionDetailRepository : ShoppingMallBaseRepository_Mongo<OrderPromotionDetail, long>
    {


        public List<OrderPromotionDetail> GetListBySeckillIds(long mid, List<long> seckillIds)
        {
            var filterList = new List<FilterDefinition<OrderPromotionDetail>>();
            filterList.Add(Filter.Where(t => t.Type == OrderPromotionDetailType.Order && t.MallID == mid));
            filterList.Add(Filter.ElemMatch(t => t.PromotionItems, s => s.Type == PromotionType.Seckill && seckillIds.Contains(s.RefId)));
            var filter = Filter.And(filterList);

            return GetList(filter);
        }

        public List<OrderPromotionDetail> GetListByOrderIds(List<long> orderIds)
        {
            //var filter = Filter.In(o => o.OrderID, orderIds);
            var filter = Filter.And(Filter.Where(o => orderIds.Contains(o.OrderID) && o.PromotionItems != null && o.PromotionItems.Count > 0));
            var project = Projection.Exclude(o => o.CreateTime)
                .Exclude(o => o.UpdateTime)
                .Exclude(o => o.Updator)
                .Exclude(o => o.UpdatorID);
            return GetList(filter, project);
        }

        /// <summary>
        /// 分页获取无OrderTime的所有优惠明细
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<OrderPromotionDetail> GetAllList(int pageIndex = 1, int pageSize = 1000)
        {
            var filter = Filter.Where(x => x.ID > 0);
            var project = Projection.Exclude(o => o.CreateTime)
                   .Exclude(o => o.UpdateTime)
                   .Exclude(o => o.Updator)
                   .Exclude(o => o.UpdatorID).Exclude(o => o.PromotionItems);
            var sort = Sort.Ascending(x => x.ID);
            return GetList(filter: filter, projection: project, sort: sort, skip: (pageIndex - 1) * pageSize, limit: pageSize);
        }
    }
}
