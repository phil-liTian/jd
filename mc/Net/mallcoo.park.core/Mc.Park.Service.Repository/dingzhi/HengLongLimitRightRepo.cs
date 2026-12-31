using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Service.Repository
{
    public class HengLongLimitRightRepo : BaseRepository<HengLongLimitRight, string>
    {
        public HengLongLimitRightRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {

        }
    }

    public class HengLongMallSetRepo : BaseRepository<HengLongMallSet, string>
    {
        public HengLongMallSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {

        }
    }
}
