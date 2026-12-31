using Mc.MemberPro.Entity;

namespace Mc.MemberPro.MP.Repository
{
    public class IdCardAppConfigRepo : BaseETRepo<IdCardAppConfig, long>
    {
        public IdCardAppConfigRepo(OperationLogRepo operationLogRepo) : base(operationLogRepo)
        {
        }
    }
}
