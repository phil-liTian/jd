using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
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
    /// 保时捷基础设置
    /// </summary>
    public class PorscheBaseSetsRepo : BaseRepository<PorscheBaseSets, string>
    {
        public PorscheBaseSetsRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
