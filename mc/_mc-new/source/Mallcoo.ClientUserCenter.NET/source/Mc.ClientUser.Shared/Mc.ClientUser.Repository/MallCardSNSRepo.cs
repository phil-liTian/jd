using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    public class MallCardSNSRepo : ClientUserBaseRepository_Mongo<MallCardSNS, long>
    {
        public async Task<MallCardSNS> GetAsync(long mallId, long userId, SNSType snsType)
        {
            return await base.GetAsync(t => t.MallID == mallId && t.Status == Mall.Enum.Status.Normal && t.UserID == userId && t.SNSType == snsType, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
