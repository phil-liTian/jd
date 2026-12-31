using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 评论统计
    /// </summary>
    public class CommentStaticsRepository : ShoppingMallBaseRepository_Mongo<CommentStatics, long>
    {
        /// <summary>
        /// 根据商品ID获取评论统计
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="type">评论类别</param>
        /// <returns></returns>
        public CommentStatics GetByPID(long productId, CommitType type = CommitType.ItemCommit)
        {
            return base.Get(x => x.RefID == productId && x.Type == type && x.Status == Status.Normal);
        }

        public string AddOrUpdateCommentStatics(CommentStatics entity)
        {
            string err = "";
            if (entity.ID > 0)
            {
                try
                {
                    UpdateOne(x => x.ID == entity.ID, c => c.Set(x => x.AVGScore, entity.AVGScore).
                        Set(x => x.CommentSum, entity.CommentSum).Set(x => x.CommentStaticsList, entity.CommentStaticsList));
                    
                }
                catch (Exception e)
                {
                    err = e.ToString();
                }
            }
            else
            {
                try
                {
                    Insert(entity);
                }
                catch (Exception e)
                {
                    err = e.ToString();
                }
            }
            return err;
        }


        /// <summary>
        /// 获取商品好评率
        /// </summary>
        /// <param name="productIds"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<CommentStatics> GetFavorRate(List<long> productIds, CommitType type = CommitType.ItemCommit)
        {
            var filter = Filter.Where(x => productIds.Contains(x.RefID) && x.Type == type);
            var project = Projection.Include(x => x.RefID).Include(x => x.FavorRate);
            return base.GetList(filter,projection:project);
        }
    }
}
