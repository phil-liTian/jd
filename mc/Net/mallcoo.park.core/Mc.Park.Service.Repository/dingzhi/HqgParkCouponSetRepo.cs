using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 环球港券设置
    /// </summary>
    public class HqgParkCouponSetRepo : BaseRepository<HqgParkCouponSet, long>
    {
        public HqgParkCouponSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
