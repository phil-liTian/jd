using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.IdCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.IdCheck
{
    public class IdCheckResultUserInfoRepo : CustomBaseRepository_Mongo<IdCheckResultUserInfo, long>
    {
        public async Task<IdCheckResultUserInfo> GetAsync(long mallid, long uid)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallid && o.UID == uid));
        }
    }
}
