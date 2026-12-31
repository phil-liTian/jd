using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.BI
{
    public class BIRequestConfigRepo : CustomBaseRepository_Mongo<BIRequestConfig, long>
    {
        public async Task<BIRequestConfig> GetConfigByAPIKey(long mallId, string apiKey)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && o.APIKey == apiKey));
        }
    }
}
