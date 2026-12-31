using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TaikooLi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Taikoo
{
    public class TaikooLiAirQualityIndexRepostory : CustomBaseRepository_Mongo<TaikooLiAirQualityIndex, string>
    {
        public async Task InsertAirQuality(TaikooLiAirQualityIndex taikooLiAir)
        {
            taikooLiAir.CreateTime = DateTime.Now;
            await base.InsertAsync(taikooLiAir);
        }

        public async Task DeleteAirQuality(long MallID)
        {
            await base.DeleteManyAsync(s => s.MallID == MallID);
        }

        public async Task<List<TaikooLiAirQualityIndex>> GetAirQuality(long MallID)
        {
            return await base.GetListAsync(filter: Filter.Where(s => s.MallID == MallID), null, sort: Sort.Descending(s => s.CreateTime), limit: 1, skip: 0);
        }
    }
}
