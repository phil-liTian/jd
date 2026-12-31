using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository;

/// <summary>
/// 美团点评会员卡无感积分授权记录
/// </summary>
public class MeiTuanMemberPointAuthHisRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<MeiTuanMemberPointAuthHis, long>
{
    public async Task<MeiTuanMemberPointAuthHis> GetAsync(long mallId,string uniqueId)
    {
        return await base.GetAsync(x => x.UniqueId == uniqueId && x.MallID == mallId);
    }
}