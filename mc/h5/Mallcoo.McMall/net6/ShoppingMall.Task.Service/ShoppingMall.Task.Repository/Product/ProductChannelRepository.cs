using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 商品渠道
    /// </summary>
    public class ProductChannelRepository : EFRepository<ProductChannel, long>
    {
        public ProductChannelRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 根据ID获取对应渠道
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ProductChannel GetByID(long id)
        {
            return Get(x => x.ID == id);
        }
    }
}
