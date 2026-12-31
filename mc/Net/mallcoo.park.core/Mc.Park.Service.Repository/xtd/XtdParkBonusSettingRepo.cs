using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// IGC定制优惠规则
    /// </summary>
    public class XtdParkBonusSettingRepo : BaseRepository<XTDParkBonusSetting, long>
    {
        public XtdParkBonusSettingRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 根据商场ID与停车场ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">停车场ID</param>
        /// <returns></returns>
        public async Task<XTDParkBonusSetting> GetDiscountRule(long mallID, long parkID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ParkID, parkID)
                );
            return await base.GetAsync(filter: filter);
        }

    }
}
