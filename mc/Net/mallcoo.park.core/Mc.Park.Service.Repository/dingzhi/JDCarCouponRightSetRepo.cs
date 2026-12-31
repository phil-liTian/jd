using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class JDCarCouponRightSetRepo : BaseRepository<Mc.Park.Entity.JDCarCouponRightSet, string>
    {
        public JDCarCouponRightSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public async Task<JDCarCouponRightSet> GetModel(long mallId, long parkId)
        {
            return await GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

    }
}
