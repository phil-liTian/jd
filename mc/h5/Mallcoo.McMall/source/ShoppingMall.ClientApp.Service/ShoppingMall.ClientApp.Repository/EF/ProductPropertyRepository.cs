using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商品类型属性
    /// </summary>
    public class ProductPropertyRepository : EFRepository<ProductProperty, long>
    {
        public ProductPropertyRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }
        /// <summary>
        /// 根据商品ID获取 商品类型属性
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductProperty> GetList(long pid)
        {
            return base.GetList(x => x.ProductID == pid);
        }

        public ProductProperty GetByPID(long pid)
        {
            return base.Get(x => x.ProductID == pid);
        }

        /// <summary>
        /// 根据商品ID获取 商品类型属性
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductProperty> GetList(List<long> pids)
        {
            return base.GetList(x => pids.Contains(x.ProductID));
        }
    }
}
