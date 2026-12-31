using EntityFramework.Repository;
using MongoDB.Driver.Builders;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ProductV2;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Transactions;

namespace ShoppingMall.Task.Repository
{
    public class ProductRepository : EFRepository<Product, long>
    {
        public ProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        { }

        public List<ProductKeyFieldRepModel> GetProduct(Expression<Func<Product, bool>> filterPredicate)
        {
            Expression<Func<Product, ProductKeyFieldRepModel>> fieldPredicate = x => new ProductKeyFieldRepModel
            {
                Id = x.ID,
                MallId = x.MallID,
                ShopId = x.ShopID,
                Name = x.Name,
                Code = x.Code,
            };
            return GetList(filterPredicate, fieldPredicate).ToList();
        }

        /// <summary>
        /// 根据ID获取对应商品基本信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ProductKeyFieldRepModel GetProductByID(long id)
        {
            Expression<Func<Product, ProductKeyFieldRepModel>> fieldPredicate = x => new ProductKeyFieldRepModel
            {
                Id = x.ID,
                MallId = x.MallID,
                ShopId = x.ShopID,
                Name = x.Name,
                Code = x.Code,
                ChannelID = x.ChannelID,
                WarehouseCode = x.WarehouseCode
            };
            return Get(x => x.ID == id, fieldPredicate);
        }

        /// <summary>
        /// 获取ID对应商品详细信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Product GetProductDetailByID(long id)
        {
            return Get(id);
        }


        /// <summary>
        /// 更新库存 先更新product_spec 再更新 product
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="specId"></param>
        /// <param name="storeCount"></param>
        /// <param name="store"></param>
        /// <returns></returns>
        public int UpdateStore(long productId, long specId, long storeCount, long store)
        {
            string sqlUpdate = string.Empty;
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                if (storeCount > 0)
                {
                    sqlUpdate = " update product_spec set storecount=storecount+@storecount,updateTime=@updateTime,updator=@updator,updatorid=0 where productId=@productId and id= @specId; " +
                       " update product set storecount = storecount + @storecount where id = @productId; ";
                }
                else if (store > Math.Abs(storeCount))
                {
                    sqlUpdate = " update product_spec set storecount=storecount+@storecount,updateTime=@updateTime,updator=@updator,updatorid=0 where storecount>=-@storecount and productId=@productId and id =@specId; " +
                       " update product set storecount = storecount + @storecount where id = @productId and storecount>=-@storecount; ";
                }
                else
                {
                    sqlUpdate = " update product_spec set storecount=0,updateTime=@updateTime,updator=@updator,updatorid=0 where storecount=0 and productId=@productId and id =@specId; " +
                          " update product set storecount=0 where id = @productId; ";
                }
                MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@storecount",storeCount),
                new MySqlParameter("@productId",productId),
                new MySqlParameter("@specId",specId),
                new MySqlParameter("@updator","系统自动更新"),
                new MySqlParameter("@updateTime",DateTime.Now) };

                return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            }
        }

        public object UpdateSalecount(long productID, int quantity, UnitOfWork work)
        {
            //更新该规格对应的商品的总库存
            string sqlStr = (" update product set salecount=salecount-@backQuantity where ID = @productId and  salecount>=@backQuantity;");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",quantity),
                new MySqlParameter("@productId",productID)
           };
            return work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        /// <summary>
        /// 根据ID获取对应商品
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public Product GetByIDAnd3rd(long id, ProductSource3TP productSource3TP)
        {
            return Get(x => x.ID == id && x.ProductSource3TP == productSource3TP);
        }

        public void UpdatePrice(UnitOfWork work, long productID, decimal skuPrice)
        {
            string sqlStr = (" update product set Price=@Price,updateTime=@updateTime,updator=@updator,updatorid=0 where ID = @productId ;");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@Price",skuPrice),
                new MySqlParameter("@productId",productID),
                new MySqlParameter("@updator","价格变更任务"),
                new MySqlParameter("@updateTime",DateTime.Now),
           };
            work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }




        /// <summary>
        /// 更新商品价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productId"></param>
        /// <param name="sumPrice"></param>
        public void UpdateSumPrice(UnitOfWork work, long productId, decimal sumPrice, decimal marketPrice)
        {
            string sqlUpdate = "update `product` set price=@sumprice,marketPrice=@marketPrice,UpdateTime = @updateTime,updator=@updator,updatorid=@updatorid where id = @productId";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@sumprice",sumPrice),
                new MySqlParameter("@marketPrice",marketPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator","后台调价"),
                new MySqlParameter("@updatorid",0),
                new MySqlParameter("@productId",productId)
           };
            work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        public void UpdateNameAndStock(UnitOfWork work, long productId, string productName, string updator, long updateId)
        {
            string sqlUpdate = "update product join (select productId,sum(StoreCount)as storecount from product_spec " +
                "where productid=@id and `status`=1) as temp on product.id =temp.productId " +
                "set product.storecount=temp.storecount,product.name=@name,product.updateTime=@updateTime,product.updator=@updator,product.updatorid=0 where product.id=@id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@name",productName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@id",productId)
           };
            work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        public void UpdatePrice(UnitOfWork work, long productID, decimal skuPrice, decimal marketPrice, string updator, long updateId)
        {
            string sqlStr = (" update product set Price=@Price,Bonus=0,MarketPrice=@marketPrice,updateTime=@updateTime,updator=@updator,updatorid=@updateId where ID =@productId ;");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@Price",skuPrice),
                new MySqlParameter("@marketPrice",marketPrice),
                new MySqlParameter("@productId",productID),
                new MySqlParameter("@updator",updator),
                  new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@updateTime",DateTime.Now),
           };
            work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        /// <summary>
        /// 商品下架
        /// </summary>
        /// <param name="work"></param>
        /// <param name="productIdList"></param>
        /// <param name="updateor"></param>
        /// <param name="updateId"></param>
        public void Offline(UnitOfWork work, List<long> productIdList, string updateor, long updateId)
        {
            string sqlStr = (" update product set OnSaleStatus=@OnSaleStatus,OnSaleTime=@updateTime" +
                ",updateTime=@updateTime,updator=@updator,updatorid=@updatorid where ID in ( @productIdList );");

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@OnSaleStatus",(int)OnSaleStatus.Offline),
                new MySqlParameter("@productIdList",productIdList),
                new MySqlParameter("@updator",updateor),
                  new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@updateTime",DateTime.Now),
           };
            work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        /// <summary>
        /// 根据Code获取对应商品（支持渠道同时在商场层和公共层使用情况的查询）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public Product GetByThirdCode(long mallID, string code, ProductSource3TP productSource3TP)
        {
            var query = base.GetList(x => x.Code == code && x.MallID == mallID && x.ProductSource3TP == productSource3TP);
            if (mallID > 0)
            {
                query = query.Where(x => x.ProductSource == ProductSource.ThirdPartProduct);
            }
            else
            {
                query = query.Where(x => x.ProductSource == ProductSource.PublicProduct);
            }

            return query.FirstOrDefault();
        }
    }
}
