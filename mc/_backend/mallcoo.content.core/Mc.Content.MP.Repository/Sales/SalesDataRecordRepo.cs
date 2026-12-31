using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Sales
{
    public class SalesDataRecordRepo : ContentBaseRepository_Mongo<SalesDataRecord, string>
    {
        public async Task ClearData(long mallId,long shopId,long salesDataID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.ShopID,shopId),
                                Filter.Eq(x => x.SalesDataID,salesDataID)
                );
            await base.FindOneAndDeleteAsync(filter);
        }
    }


}
