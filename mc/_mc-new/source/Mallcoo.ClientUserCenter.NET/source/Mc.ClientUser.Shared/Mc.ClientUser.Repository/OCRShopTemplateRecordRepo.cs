using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OCRTemplate;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class OCRShopTemplateRecordRepo : MallBaseOcrRepository_Mongo<OcrShopTemplateRecord, long>
    {
        public async Task<List<OcrShopTemplateRecord>> GetList(long mallID, long? shopID, string shopName, DateTime? exportTime)
        {
            List<FilterDefinition<OcrShopTemplateRecord>> filterList = new List<FilterDefinition<OcrShopTemplateRecord>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            if (exportTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, exportTime.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Mc.Mall.Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            var rlis = list.ToList();
            return rlis;
        }
    }
}
