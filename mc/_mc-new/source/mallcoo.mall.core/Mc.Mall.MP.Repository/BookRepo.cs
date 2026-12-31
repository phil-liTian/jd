using Mc.Mall.Entity;
using Mc.Mall.Enum.Restaurant;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class BookRepo : MallBase_OPLog_Repository_Mongo<Book, long>
    {
        public async Task<List<Book>> GetList(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, BookStatus? status, int pageIndex = 1, int pageSize = 20, long id = 0)
        {
            return await GetListAsync(GetFilter(mallID, shopID, userId, startdate, enddate, status, id), null, Sort.Descending(m => m.CreateTime), pageSize, (pageIndex - 1) * pageSize);
        }

        private FilterDefinition<Book> GetFilter(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, BookStatus? status, long id = 0)
        {
            List<FilterDefinition<Book>> filterList = new List<FilterDefinition<Book>>();

            filterList.Add(Filter.Eq(nameof(Book.MallID), mallID));

            if (shopID != 0)
                filterList.Add(Filter.Where(m => m.ShopID == shopID));

            var uid = 0L;
            if (!string.IsNullOrWhiteSpace(userId))
            {
                if (long.TryParse(userId, out uid))
                    filterList.Add(Filter.Where(m => m.UID == uid));
                else
                    filterList.Add(Filter.Where(m => m.UID == -1));
            }


            if (startdate.HasValue)
                filterList.Add(Filter.Where(m => m.BookingTime >= startdate.Value));


            if (enddate.HasValue)
                filterList.Add(Filter.Where(m => m.BookingTime <= enddate.Value.AddDays(1)));

            if (status.HasValue)
                filterList.Add(Filter.Where(m => m.Status == status));

            if (id > 0)
                filterList.Add(Filter.Lt(m => m.ID, id));

            var filter = Filter.And(filterList);

            return filter;
        }

        public async Task<long> GetCount(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, BookStatus? status)
        {
            return await CountAsync(GetFilter(mallID, shopID, userId, startdate, enddate, status));
        }
    }
}
