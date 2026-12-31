using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// IGC 积分规则
    /// </summary>
    public class IGCDiscountBonusRuleRepo : BaseRepository<Entity.IGCDiscountBonusRule, long>
    {
        public IGCDiscountBonusRuleRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        #region 根据商场ID与停车场ID查询
        /// <summary>
        /// 根据商场ID与停车场ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">停车场ID</param>
        /// <returns></returns>
        public async Task<Entity.IGCDiscountBonusRule> GetDiscountBonusRule(long mallID, long parkID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ParkID, parkID)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion
    }
}
