using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;

namespace Mc.Park.Service.Repository
{
    public class LimitRightSetRepo : BaseRepository<LimitRightSet, string>
    {
        public LimitRightSetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
