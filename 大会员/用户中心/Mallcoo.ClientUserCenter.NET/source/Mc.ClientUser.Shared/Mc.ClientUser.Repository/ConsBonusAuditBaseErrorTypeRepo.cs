using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;

namespace Mc.ClientUser.Repository
{
    public class ConsBonusAuditBaseErrorTypeRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsBonusAuditBaseErrorType, long>
    {
    }
}
