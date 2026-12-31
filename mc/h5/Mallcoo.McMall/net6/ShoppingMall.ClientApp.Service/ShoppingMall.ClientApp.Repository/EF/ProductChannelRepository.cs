using EntityFramework.Repository;
using MongoDB.Driver.Builders;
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
    /// 商品渠道
    /// </summary>
    public class ProductChannelRepository : EFRepository<ProductChannel, long>
    {
        public ProductChannelRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据ID获取渠道集合
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        public List<ProductChannel> GetListByIds(List<long> Ids)
        {
            return base.GetList(x => Ids.Contains(x.ID)).ToList();
        }

    }
}
