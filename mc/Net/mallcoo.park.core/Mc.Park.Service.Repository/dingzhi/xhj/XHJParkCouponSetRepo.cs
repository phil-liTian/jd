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
    public class XHJParkCouponSetRepo : BaseRepository<XHJParkCouponSet, string>
    {
        public XHJParkCouponSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
