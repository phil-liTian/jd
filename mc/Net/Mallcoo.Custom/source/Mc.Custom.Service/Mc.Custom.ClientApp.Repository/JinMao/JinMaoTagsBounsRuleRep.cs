using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QDJinMao;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.JinMao
{
    public class JinMaoTagsBounsRuleRep : CustomBaseRepository_Mongo<JinMaoTagsBounsRule, long>
    {
        public async Task<List<JinMaoTagsBounsRule>> GetTagsBounsRules(long mid, DateTime date)
        {
            return await base.GetListAsync(s => s.MallID == mid && s.Status == 0 && (date > s.ExpirStartTime && date < s.ExpirEndTime));
        }
    }

    public class JinMaoTagsBounsMaxRep : CustomBaseRepository_Mongo<JinMaoTagsBounsMax, long>
    {
        public async Task<JinMaoTagsBounsMax> GetMaxTagsBounsTimes(long mid)
        {
            return await base.GetAsync(s => s.MallID == mid);
        }
    }
}
