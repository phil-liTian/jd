using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Consumes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ConsumePayRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsumePay, long>
    {
    }
}
