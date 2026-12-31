using EntityFramework.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace ShoppingMall.CMS.Repository
{
    public class ProductRepository : EFRepository<Product, long>
    {
        public ProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 当商品所属渠道上的物流模板变更时，批量变更商品上的物流模板
        /// </summary>
        /// <param name="channelID">商品渠道ID</param>
        /// <param name="deliverID">物流模板ID</param>
        /// <returns></returns>
        public int BatchUpdateDeliverIDByChannel(long channelID, long deliverID)
        {
            string sql = string.Format("update `product` set `DeliverTemplateID` = {0} where `MallID` = 0 and ProductSource = {1} and ChannelID = {2}"
                , deliverID, (int)ProductSource.PublicProduct, channelID);
            int result = context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);

            return result;
        }

        public void Test()
        {
            //long count = 0; long mallid = 0; long shopID = mallid; OnSaleStatus? onSaleStatus = OnSaleStatus.OnSale;
            //GetLit(out count, mallid, shopID, onSaleStatus);
        }

        public List<Product> GetProductList(out long count, long? mallID, long? shopID, OnSaleStatus? onSaleStatus, bool? needBooking = null, Status? status = null, string name = "", string code = "", bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var predicate = PredicateBuilder.True<Product>();
            if (mallID.HasValue && mallID > 0)
            {
                predicate = predicate.And(r => r.MallID == mallID.Value);
            }
            if (shopID.HasValue && shopID > 0)
            {
                predicate = predicate.And(x => x.ShopID == shopID.Value);
            }
            if (onSaleStatus.HasValue)
            {
                predicate = predicate.And(x => x.OnSaleStatus == onSaleStatus.Value);
            }
            if (needBooking.HasValue)
            {
                predicate = predicate.And(x => x.IsNeedBooking == needBooking.Value);
            }
            if (status.HasValue)
            {
                predicate = predicate.And(x => x.Status == status.Value);
            }
            if (!string.IsNullOrEmpty(name))
            {
                predicate = predicate.And(x => x.Name.Contains(name));
            }
            if (!string.IsNullOrEmpty(code))
            {
                predicate = predicate.And(x => x.Code.Contains(code));
            }

            return GetPList(out count, predicate, x => x.OrderByDescending(y => y.ID), pageIndex, pageSize, ifPaging);

        }


        private List<Product> GetPList(out long count, Expression<Func<Product, bool>> filterPredicate, Func<IQueryable<Product>, IOrderedQueryable<Product>> orderby, int pageIndex = 1, int pageSize = 10, bool ifPaging = true)
        {
            //var query = base.GetList(filterPredicate);

            var query = this.context.Set<Product>().AsNoTracking().AsExpandable().Where(filterPredicate);
            // query.Count();
            query = SortBuilder.OrderBy<Product>(query, "ID");
            // var entitys = query.Skip((page.PageIndex - 1) * page.PageSize).Take(page.PageSize).ToList();
            count = query.Count();
            if (ifPaging)
                return query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            else
                return query.ToList();

            //if (orderby != null)
            //{
            //    query = orderby(query);
            //}
            //if (ifPaging)
            //    return query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            //else
            //    return query.ToList();

        }

        public void FlushSaleCount(long mallId)
        {
            string sql = string.Format("update `product` set `StoreCount` = `StoreCount` - @StoreCount where `id` = @id;"
                , 0, mallId, 0, mallId);
            context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }

        public void FlushSaleCount(long mallId, long productId, int salecount)
        {
            string sql = string.Format("update `product` set `SaleCount` = `SaleCount`+{0} where  id={1};" +
                "update `product_spec` set `SaleCount` = `SaleCount`+{2} where  productId={3};"
                , salecount, productId, salecount, productId);
            context.Database.ExecuteSqlCommand(sql, new SqlParameter[0]);
        }


        /// <summary>
        /// 从商品上减少指定数量的库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateStoreCount"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        public int MinusStoreCountForDelSpec(long id, long updateStoreCount, long updateId, string updateName)
        {
            string sql = $" update `product` set `StoreCount` = `StoreCount` - @StoreCount,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where id=@id and `StoreCount` > @StoreCount;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@StoreCount",Math.Abs(updateStoreCount)),
                new MySqlParameter("@UpdatorID",updateId),
                new MySqlParameter("@Updator",updateName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@id",id),
            };
            return context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 更新商品排序
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="rank"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void UpdateRank(long productID, int rank, long userId, string userName)
        {
            string sql = $" update `product` set `Rank` = @Rank,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where id=@id;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@Rank",rank),
                new MySqlParameter("@UpdatorID",userId),
                new MySqlParameter("@Updator",userName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@id",productID),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 商品从集团层移除
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void RemoveFromGroup(long productID, long userId, string userName)
        {
            string sql = $" update `product` set `GroupID` = 0,`ChannelID`=0,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where id=@id;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@UpdatorID",userId),
                new MySqlParameter("@Updator",userName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@id",productID),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 将商户所有的加入集团的商品 移除
        /// </summary>
        /// <param name="shopID"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void RemoveFromGroupByShopId(long shopID, long userId, string userName)
        {
            string sql = $" update `product` set `GroupID` = 0,`ChannelID`=0,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where shopId=@shopId and `GroupID`>0;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@UpdatorID",userId),
                new MySqlParameter("@Updator",userName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@shopId",shopID),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}


public static class PredicateBuilder
{
    public static Expression<Func<T, bool>> True<T>() { return f => true; }
    public static Expression<Func<T, bool>> False<T>() { return f => false; }

    public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1,
                                                        Expression<Func<T, bool>> expr2)
    {
        var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
    }

    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1,
                                                         Expression<Func<T, bool>> expr2)
    {
        var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.AndAlso(expr1.Body, invokedExpr), expr1.Parameters);
    }
}

