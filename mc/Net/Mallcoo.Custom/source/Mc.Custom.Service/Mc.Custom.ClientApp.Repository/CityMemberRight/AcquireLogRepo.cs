using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Custom.Entity.CityMembership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.CityMemberRight
{
    public class AcquireLogRepo : CustomBaseRepository_Mongo<CityMemberRightAcquireLog, long>
    {

        public async Task<CityMemberRightAcquireLog> GetAcquireLogAsync(long mallId, long UID, string memberRightNo)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && o.AcquireUID == UID && o.MembershipRightNo == memberRightNo));
        }

    }

}
