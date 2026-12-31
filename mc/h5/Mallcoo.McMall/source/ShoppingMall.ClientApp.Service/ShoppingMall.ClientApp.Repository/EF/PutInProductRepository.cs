using EntityFramework.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class PutInProductRepository : EFRepository<PutInProduct, long>
    {
        public PutInProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        {

        }

        public IEnumerable<PutInProduct> GetPutInProducts(long mallId,List<long> putInIds, PutTypeEnum putType) {
            return GetList(o=>o.MallID==mallId&& putInIds.Contains(o.ID)&& o.PutType== putType && o.Status==Mallcoo.Lib.Enum.Status.Normal);
        }

        public IEnumerable<PutInProduct> GetPutInProducts(long mallId, List<string> thirdIds, PutTypeEnum putType) {
            return GetList(o => o.MallID == mallId && thirdIds.Contains(o.ThirdID) && o.PutType == putType && o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
