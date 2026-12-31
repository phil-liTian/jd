using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.BFC
{
    public class BFCBlackCardCustomerServiceConfigRepo : CustomBaseRepository_Mongo<BFCBlackCardCustomerServiceConfig, long>
    {
        public async Task<List<BFCBlackCardCustomerServiceConfig>> GetListAsync(long mallId, string plateNo)
        {
            TimeSpan time = DateTime.Now - DateTime.Now.Date;
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Eq(o => o.IsDel, false), Filter.Eq(o => o.Status, 1), Filter.Where(o => o.PlateNos.Contains(plateNo)));

            return await GetListAsync(filter);
        }
        public async Task<List<BFCBlackCardCustomerServiceConfig>> GetListByMobileAsync(long mallId, string mobile)
        {
            TimeSpan time = DateTime.Now - DateTime.Now.Date;
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Eq(o => o.IsDel, false), Filter.Eq(o => o.Status, 1), Filter.Where(o => o.Mobiles.Contains(mobile)));

            return await GetListAsync(filter);
        }
    }
}
