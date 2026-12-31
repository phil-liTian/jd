using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ProductSpecExpensesRepository : EFRepository<ProductSpecExpenses, long>
    {
        public ProductSpecExpensesRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 获取指定规格在指定商场的价格体系
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="specID"></param>
        /// <returns></returns>
        public ProductSpecExpenses GetBySpecIDAndMall(long mallID, long specID)
        {
            return Get(x => x.ProductSpecID == specID && x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 修改指定规格价格的成本价
        /// </summary>
        /// <param name="specId"></param>
        /// <param name="costPrice"></param>
        public void UpdateCostPrice(long specId, decimal costPrice)
        {
            string sqlUpdate = "update `product_spec_expenses` set CostPrice = @CostPrice,UpdateTime = @updateTime where productspecid = @productspecid";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@CostPrice",costPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@productspecid",specId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 调整商品sku价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="specExpId"></param>
        /// <param name="sumPrice"></param>
        public void UpdateSumPrice(UnitOfWork work, long specExpId, decimal sumPrice, decimal marketPrice)
        {
            string sqlUpdate = "update `product_spec_expenses` set sumprice = @sumprice,price=@sumprice,marketPrice=@marketPrice,UpdateTime = @updateTime,updator=@updator,updatorid=@updatorid where id = @specexpid";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@sumprice",sumPrice),
                new MySqlParameter("@marketPrice",marketPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator","后台调价"),
                new MySqlParameter("@updatorid",0),
                new MySqlParameter("@specexpid",specExpId)
           };
            work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }


        /// <summary>
        /// 调整商品sku价格
        /// </summary>
        /// <param name="work"></param>
        /// <param name="specExpId"></param>
        /// <param name="sumPrice"></param>
        public void UpdatePrice(UnitOfWork work, long specExpId, decimal sumPrice, decimal costPrice, decimal marketPrice, string updator, long updateId)
        {
            string sqlUpdate = "update `product_spec_expenses` set sumprice = @sumprice,CostPrice = @costPrice,price=@sumprice,points=0,marketPrice=@marketPrice,UpdateTime = @updateTime,updator=@updator,updatorid=@updatorid where id = @specexpid";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@sumprice",sumPrice),
                new MySqlParameter("@costPrice",costPrice),
                new MySqlParameter("@marketPrice",marketPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@specexpid",specExpId)
           };
            work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 根据ID调整商品sku成本价格
        /// </summary>
        /// <param name="specExpId"></param>
        /// <param name="costPrice"></param>
        /// <param name="updator"></param>
        /// <param name="updateId"></param>
        public void UpdateCostPriceByID(long specExpId, decimal costPrice, string updator, long updateId)
        {
            string sqlUpdate = "update `product_spec_expenses` set CostPrice = @costPrice,UpdateTime = @updateTime,updator=@updator,updatorid=@updatorid where id = @specexpid";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@costPrice",costPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@specexpid",specExpId)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 批量更新成本价
        /// </summary>
        /// <param name="productSpecIds"></param>
        /// <param name="costPrice"></param>
        /// <param name="v1"></param>
        /// <param name="v2"></param>
        public void UpdateCostPrice(List<long> productSpecIds, decimal costPrice, string updator, long updateId)
        {
            string sqlUpdate = "update `product_spec_expenses` set CostPrice = @CostPrice,UpdateTime = @updateTime ,updator=@updator,updatorid=@updatorid where productspecid in (@productspecid)";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@CostPrice",costPrice),
                new MySqlParameter("@updateTime",DateTime.Now),
               new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId),
                new MySqlParameter("@productspecid",productSpecIds)
           };
            context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}
