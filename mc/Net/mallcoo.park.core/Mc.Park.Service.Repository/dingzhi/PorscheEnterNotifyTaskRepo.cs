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

namespace Mc.Park.Service.Repository.dingzhi
{
    /// <summary>
    /// 入场任务表
    /// </summary>
    public class PorscheEnterNotifyTaskRepo : BaseRepository<PorscheEnterNotifyTask, string>
    {
        public PorscheEnterNotifyTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
