using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class XHJBonusRightSetRepo : BaseRepository<XHJBonusRightSet, string>
    {
        public XHJBonusRightSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
