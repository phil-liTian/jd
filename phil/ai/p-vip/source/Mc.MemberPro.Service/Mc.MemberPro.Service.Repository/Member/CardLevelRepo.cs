using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会员卡等级信息 异步仓储
    /// </summary>
    public class CardLevelRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<CardLevel, long>
    {
       /// <summary>
       /// 获取所有启用的卡等级
       /// </summary>
       /// <param name="mallID"></param>
       /// <returns></returns>
        public async Task<List<CardLevel>> GetListByMallID(long mallID)
        {
            return await base.GetListAsync(x => x.MallID == mallID && !x.Del && x.Status == 1, x => new { x.ID, x.CardLevelName});
        }

    }
}
