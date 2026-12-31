using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 临时订单表
    /// </summary>
    public class ParkFeeOrderTempRepo : BaseRepository<ParkFeeOrder, long>
    {
        public ParkFeeOrderTempRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
