using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场抖音积分范围规则仓储（只读，配置由 mc-member 后台写入）
    /// </summary>
    public class MallDouyinPointsRuleRepo : ClientUserBaseRepository_Mongo<MallDouyinPointsRule, long>
    {
        /// <summary>
        /// 按项目查询积分范围规则
        /// </summary>
        /// <param name="mallId">猫酷项目ID</param>
        /// <returns>规则文档，未配置时返回 null</returns>
        public async Task<MallDouyinPointsRule> GetByMallIdAsync(long mallId)
        {
            return await GetAsync(t => t.MallID == mallId && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
