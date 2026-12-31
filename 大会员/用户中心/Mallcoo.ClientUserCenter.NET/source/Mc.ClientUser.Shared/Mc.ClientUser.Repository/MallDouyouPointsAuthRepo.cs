using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场抖音积分授权记录仓储
    /// </summary>
    public class MallDouyouPointsAuthRepo : ClientUserBaseRepository_Mongo<MallDouyouPointsAuth, long>
    {
        /// <summary>
        /// 按判重键（抖音总部账户 + 抖音商场POI）查询商场积分授权记录
        /// </summary>
        /// <param name="dyAccountId">抖音来客总部账户ID（通知 account_id）</param>
        /// <param name="mallRefId">抖音侧商场POI ID（通知 mall_poi_info.id）</param>
        /// <returns>命中的记录，不存在时返回 null</returns>
        public async Task<MallDouyouPointsAuth> GetByAccountAndMallRefAsync(string dyAccountId, string mallRefId)
        {
            return await GetAsync(t => t.DyAccountId == dyAccountId && t.MallRefID == mallRefId && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
