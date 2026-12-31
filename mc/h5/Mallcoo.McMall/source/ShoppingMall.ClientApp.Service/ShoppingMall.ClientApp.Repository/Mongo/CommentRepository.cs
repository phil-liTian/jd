using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class CommentRepository : ShoppingMallBaseRepository_Mongo<Comment, long>
    {
        #region 获取评论列表
        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Tuple<long, List<Comment>> GetList(long productID, long shopID, int pi = 1, int ps = 10)
        {
            //return base.GetList(x => x.RefID == productID && x.Status == Status.Normal, o => o.OrderBy(x => x.ID), pi, ps);
            var filterList = new List<FilterDefinition<Comment>>();
            if (productID > 0)
            {
                filterList.Add(Filter.Where(t => t.RefID == productID));
            }
            if (shopID > 0)
            {
                filterList.Add(Filter.Where(t => t.ShopID == shopID));
            }
            filterList.Add(Filter.Where(t => t.Status == Status.Normal));
            var filter = Filter.And(filterList);
            SortDefinition<Comment> sort = Sort.Descending(o => o.Score).Descending(o => o.UpdateTime);
            var list = base.GetList(filter, null, sort: sort, limit: ps, skip: (pi - 1) * ps);
            var count = base.Count(filter);
            return new Tuple<long, List<Comment>>(count, list);
        }
        #endregion

        #region 添加评论
        /// <summary>
        /// 添加评论
        /// </summary>
        /// <param name="entity"></param>
        public Comment AddComment(Comment entity)
        {
            Insert(entity);
            if (entity.ID > 0)
            {
                return entity;
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}
