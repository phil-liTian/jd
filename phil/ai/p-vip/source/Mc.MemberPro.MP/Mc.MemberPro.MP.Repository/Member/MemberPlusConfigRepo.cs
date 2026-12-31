using Mc.MemberPro.Entity;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.MP.Repository
{
    /// <summary>
    /// 付费会员配置表仓储
    /// </summary>
    public class MemberPlusConfigRepo : BaseETRepo<MemberPlusConfig, long>
    {
        public MemberPlusConfigRepo(OperationLogRepo operationLogRepo) : base(operationLogRepo)
        {
        }

        /// <summary>
        /// 获取指定商场的付费会员配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == 1 && !x.Del);

            return await GetAsync(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<MemberPlusConfig> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
