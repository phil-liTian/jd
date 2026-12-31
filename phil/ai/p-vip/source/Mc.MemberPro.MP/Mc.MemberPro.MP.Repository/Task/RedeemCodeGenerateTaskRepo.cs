using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeGenerateTaskRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCodeGenerateTask, string>
    {
    }
}
