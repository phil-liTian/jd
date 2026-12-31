using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class ReturnCouponHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ReturnCouponHistory, long>
    {
        
    }
}
