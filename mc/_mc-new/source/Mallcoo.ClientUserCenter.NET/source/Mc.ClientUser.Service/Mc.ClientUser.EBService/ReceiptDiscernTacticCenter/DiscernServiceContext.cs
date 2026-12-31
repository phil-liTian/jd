using Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.DiscernService;
using Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.Interface;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter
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
