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
    /// 空车位
    /// </summary>
    public class RemainSpacesRepo : BaseRepository<Entity.RemainSpaces, string>
    {
        public RemainSpacesRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="parkCode"></param>
        /// <returns></returns>
        public async Task<int> GetRemainCount(long mallID, string parkCode, long parkID = 0)
        {
            Entity.RemainSpaces remainSpace = null;
            if (parkID > 0)
            {
                remainSpace = await GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            }
            else
            {
                remainSpace = await GetAsync(x => x.MallID == mallID && x.ParkCode == parkCode);
            }
            if (remainSpace == null) return 0;

            return remainSpace.RemainCount;
        }

        /// <summary>
        /// 添加或者更新剩余车位
        /// </summary>
        /// <param name="remainSpace"></param>
        /// <returns></returns>
        public async Task AddorUpdate(Entity.RemainSpaces remainSpace)
        {
            await FindOneAndUpdateAsync(x => x.MallID == remainSpace.MallID && x.ParkID == remainSpace.ParkID, remainSpace, true);
        }
    }
}
