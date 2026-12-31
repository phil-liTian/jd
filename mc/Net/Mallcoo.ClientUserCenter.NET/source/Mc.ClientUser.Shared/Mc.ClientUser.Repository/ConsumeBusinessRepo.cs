using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using MongoDB.Driver;
using Mc.ClientUser.Entity.Consumes;

namespace Mc.ClientUser.Repository
{
    public class ConsumeBusinessRepo: BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsumeBusiness, long>
    {
    }
}
