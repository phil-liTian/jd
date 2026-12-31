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
    public class InterfaceRepo : BaseRepository<InterfaceConfig, string>
    {
        public InterfaceRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<InterfaceConfig> GetConfig(long mid)
        {
            var config = await GetAsync(c => c.MallID == mid);
            if ((config.MappingMallID != 0) && (config.MappingMallID != mid))
                config = await GetAsync(c => c.MallID == config.MappingMallID);

            return config;
        }
    }
}
