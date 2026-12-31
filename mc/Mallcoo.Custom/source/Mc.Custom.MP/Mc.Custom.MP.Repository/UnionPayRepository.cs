using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.UnionPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class UnionPayRepository : CustomBaseRepository_Mongo<UnionPayPayMemberConfig, long>
    {
    }
}
