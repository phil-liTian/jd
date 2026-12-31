using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;

namespace Mc.Content.ClientApp.Repository.Sales
{
    public class SalesShopGroupRepo: ContentBaseRepository_Mongo<SalesShopGroup, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<SalesShopGroup>> GetSalesShopGroupListAsync(long mallID)
        {
            var filter = Filter.Where(x => x.Status == Mc.Content.Enum.Common.Status.Normal && x.MallID == mallID && x.IsDel == false);

            var sort = Sort.Ascending(x => x.ID);
            var list = await base.GetListAsync(filter, sort: sort);

            return list;
        }

        /// <summary>
        /// 通过ID获取商户组别
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<SalesShopGroup> GetSalesShopByID(long ID)
        {
            var filter = Filter.Where(x => x.Status == Mc.Content.Enum.Common.Status.Normal && x.ID == ID && x.IsDel == false);

            var list = await base.GetAsync(filter);

            return list;
        }

    }
}
