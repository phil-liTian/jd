using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会PriceSpec信息 异步仓储
    /// </summary>
    public class PriceSpecRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<PriceSpec, long>
    {
    }
}
