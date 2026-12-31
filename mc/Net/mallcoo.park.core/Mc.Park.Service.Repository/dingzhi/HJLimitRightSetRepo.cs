using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Service.Repository
{
    public class HJLimitRightSetRepo : BaseRepository<HJLimitRightSet, string>
    {
        public HJLimitRightSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {

        }
    }
}
