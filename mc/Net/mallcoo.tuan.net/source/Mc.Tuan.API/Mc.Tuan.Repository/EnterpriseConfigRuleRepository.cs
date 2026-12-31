using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IEnterpriseConfigRuleRepository))]
    public class EnterpriseConfigRuleRepository : BaseRepository_Mongo<EnterpriseConfigRule, long>, IEnterpriseConfigRuleRepository
    {
        public async Task<EnterpriseConfigRule> GetRuleByTuanId(long mallId,long tuanId)
        {
            return await GetAsync(x => x.MallId==mallId && x.TuanId == tuanId && x.IsDel==false);
        }

        /// <summary>
        /// 获取有效的规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<EnterpriseConfigRule> GetEffectRuleByTuanId(long mallId, long tuanId)
        {
            var now = DateTime.Now;
            return await GetAsync(x => x.MallId == mallId && x.TuanId == tuanId && x.IsDel == false
            && (x.ShowBeginTime <= now && x.ShowEndTime >= now || x.PeriodType == PeriodType.LongTerm));
        }
    }
}
