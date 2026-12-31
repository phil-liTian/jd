using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.OpenPlatform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.OpenPlatform
{
    public class AppKeyRepo : OpenPlatformBaseRepository_Mongo<AppKey, long>
    {
        public async Task<long> GetDevIDAsync(string publicKey)
        {
            var entity = await GetAsync(o => o.PublicKey == publicKey);
            if (entity == null)
            {
                return 0;
            }
            return entity.DevID;
        }
    }
}
