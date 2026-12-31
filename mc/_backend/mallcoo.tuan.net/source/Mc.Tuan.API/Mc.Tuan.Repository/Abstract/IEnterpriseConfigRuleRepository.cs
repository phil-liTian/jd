using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IEnterpriseConfigRuleRepository
    {
        
        /// <summary>
        /// 获取规则
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<EnterpriseConfigRule> GetRuleByTuanId(long tuanId, long mallId);

        /// <summary>
        /// 获取有效的规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<EnterpriseConfigRule> GetEffectRuleByTuanId(long mallId, long tuanId);
    }
}
