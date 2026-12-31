using Mc.Mall.Service.UnitTest.Utils.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.UnitTest.Common
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopTestBiz
    {
        /// <summary>
        /// Mock返回一个为null的商家
        /// </summary>
        public static void GetShopNull()
        {
            Func<Mc.Mall.Entity.Shop> GetShop = () =>
            {
                return null;
            };

            MongoReaderRepositoryIsolateAsync<Mc.Mall.Entity.Shop, long>.GetByExpressionAsync(GetShop);
        }

        /// <summary>
        /// Mock新增商家
        /// </summary>
        public static void InsertShop()
        {
            Action AddShop = () =>
            {
                //
            };

            MongoRepositoryIsolateAsync<Mc.Mall.Entity.Shop, long>.InsertAsync(AddShop);
        }

    }
}
