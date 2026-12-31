using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class ProductChannelRepository : EFRepository<ProductChannel, long>
    {
        public ProductChannelRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        public ProductChannel GetByID(long id)
        {
            return Get(id);
        }

        public void Delete()
        {

        }

    }
}
