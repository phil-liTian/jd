using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class FixMobileCountryCodeHistoryRepo : ClientUserBaseRepository_Mongo<FixMobileCountryCodeHistory, long>
    {
        public async Task CreateAsync(long mallID, long userID, string newMobile, string oldMobile, string remark)
        {
            await base.InsertAsync(new FixMobileCountryCodeHistory()
            {
                MallID = mallID,
                UserID = userID,
                NewMobile = newMobile,
                OldMobile = oldMobile,
                Remark = remark
            }, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
