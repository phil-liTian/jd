using Mc.ClientUser.Entity.Receipt;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ShopReceiptTemplateRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<ShopReceiptTemplate, long>
    {
        public async Task<List<ShopReceiptTemplate>> GetListByConditionAsync(long mallID, string shopName, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallID, shopName);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.UpdateTime), pageSize, (pageIndex - 1) * pageSize);

            return list;
        }

        public async Task<long> GetCountByConditionAsync(long mallID, string shopName)
        {
            var filter = GetFilter(mallID, shopName);

            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<ShopReceiptTemplate>> GetListByShopIDsAsync(long mallID, List<long> shopIDList)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.MallID, mallID),
                Filter.In(x => x.ShopID, shopIDList),
                Filter.Eq(x => x.Status, Status.Normal));

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ShopID));

            return list;
        }

        private FilterDefinition<ShopReceiptTemplate> GetFilter(long mallID, string shopName)
        {
            List<FilterDefinition<ShopReceiptTemplate>> filterList = new List<FilterDefinition<ShopReceiptTemplate>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            if (!string.IsNullOrEmpty(shopName))
            {
                filterList.Add(Filter.Regex(x => x.ShopName, new BsonRegularExpression(Regex.Escape(shopName), "i")));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
