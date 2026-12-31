using System.Threading.Tasks;
using Mc.ClientUser.API.Business.DiscernService;
using Mc.ClientUser.API.Business.Interface;
using Mc.ClientUser.API.Repository;

namespace Mc.ClientUser.API.Business
{
    public static class DiscernServiceContext
    {
        private static RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        public static async Task<IDiscernService> GetDiscernService(long mallId)
        {
            var rvMallRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == mallId);
            if (rvMallRule != null)
            {
                switch (rvMallRule.DiscernServiceType)
                {
                    case Enum.DiscernServiceType.ThirdPartAI:
                        return new ThirdDiscernService();
                    case Enum.DiscernServiceType.ThirdPartAndSelfDevelopAI:
                        return new ThirdAndSelfDevDiscernService();
                    case Enum.DiscernServiceType.SelfDevelopAI:
                        return new SelfDevelopDiscernService();
                    default:
                        return new ThirdDiscernService();
                }
            }
            return new ThirdDiscernService();
        }
    }
}
