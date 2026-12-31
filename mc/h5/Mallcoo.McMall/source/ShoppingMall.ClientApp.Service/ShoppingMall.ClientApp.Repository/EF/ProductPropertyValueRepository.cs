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
    public class ProductPropertyValueRepository : EFRepository<ProductPropertyValue, long>
    {
        public ProductPropertyValueRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }
        /// <summary>
        /// 根据商品ID获取 商品类型属性值
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductPropertyValue> GetList(long pid)
        {
            return base.GetList(x => x.ProductID == pid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 根据商品ID获取 商品类型属性值
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductPropertyValue> GetList(List<long> pids)
        {
            return base.GetList(x => pids.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }


        public ProductPropertyValue GetByPID(long pid)
        {
            return base.Get(x => x.ProductID == pid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
