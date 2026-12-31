using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
public class DouyinUserSNSInfoRepo : ClientUserBase_OPLog_Repository_Mongo<DouyinUserSNSInfo, long>
{

    public async Task<bool> IsEnabledAsync(long userId)
    {
        if (userId <= 0)
        {
             return false;
        }
        return await ExistsAsync(t => t.UserID == userId && t.Status == Status.Normal);

    }
        

 }
}
