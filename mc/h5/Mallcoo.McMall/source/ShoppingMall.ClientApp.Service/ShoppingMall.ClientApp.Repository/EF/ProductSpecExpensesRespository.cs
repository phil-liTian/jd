using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商品规格计费方式
    /// </summary>
    public class ProductSpecExpensesRespository : EFRepository<ProductSpecExpenses, long>
    {
        public ProductSpecExpensesRespository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据商品ID获取其对应的商品规格计费方式集合
        /// </summary>
        /// <param name="pid">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetList(long pid)
        {
            return base.GetList(x => x.ProductID == pid && x.Status == Status.Normal);
        }
        

        /// <summary>
        /// 根据商品ID获取其对应的商品规格计费方式集合
        /// </summary>
        /// <param name="pid">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetList(List<long> pids)
        {
            return base.GetList(x => pids.Contains(x.ProductID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品ID集合获取其对应的商品规格计费方式集合
        /// </summary>
        /// <param name="productIDs">商品ID集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListByProductIDs(IEnumerable<long> productIDs)
        {
            return base.GetList(x => productIDs.Contains(x.ProductID) && x.Status == Status.Normal);
        }

        public ProductSpecExpenses Get(long pid)
        {
            return base.Get(x => x.ProductID == pid && x.Status == Status.Normal);
        }

        ///// <summary>
        ///// 根据商品规格ID集合，获取计费方式列表
        ///// </summary>
        ///// <param name="productcIDs"></param>
        ///// <param name="expensesType"></param>
        ///// <returns></returns>
        //public IQueryable<ProductSpecExpenses> GetListByProductIDs(IEnumerable<long> productcIDs, ExpensesType expensesType = ExpensesType.Cash)
        //{
        //    return base.GetList(x => productcIDs.Contains(x.ProductSpecID) && x.ExpensesType == expensesType && x.Status == Status.Normal);
        //}

        /// <summary>
        /// 根据商品规格Id集合和计费方式获取其对应的商品规格扩展对象
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="productSpecID">商品规格Id集合</param>
        /// <param name="expensesType">计费方式</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListByIdsAndExpensesType(long mid, IEnumerable<long> productSpecIDs)
        {
            return base.GetList(x => x.MallID == mid && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取规格在公共库中的定价
        /// </summary>
        /// <param name="productSpecIDs"></param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListWhenPCL(IEnumerable<long> productSpecIDs)
        {
            return base.GetList(x => x.MallID == 0 && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal);
        }


        #region 获取商场自己指定规格集合下的对应售价配置
        /// <summary>
        /// 获取商品下所要使用的售价
        /// </summary>
        /// <param name="mallID">商场ID，公共商品传0</param>
        /// <param name="productIDs">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListByProductIDs(long mallID, IEnumerable<long> productIDs)
        {
            return GetList(x => x.MallID == mallID && productIDs.Contains(x.ProductID) && x.Status == Status.Normal);
        }
        #endregion
    }
}
