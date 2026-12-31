using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Service.Repository
{
    public class PlateNoAndUserLimitRightRepo : BaseRepository<Mc.Park.Entity.PlateNoAndUserLimitRight, string>
    {
        public PlateNoAndUserLimitRightRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }


    }
}
