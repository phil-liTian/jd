using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.TnWy;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class TnWyController : ApiController
    {
        private TnWyService wsService => new TnWyService();

        [HttpPost]
        public async Task<IntelligentToiletListResponse> GetIntelligentToiletListMethod(IntelligentToiletRequest intelligentToilet)
        {
            var res = await wsService.IntelligentToiletListMethod(intelligentToilet);
            var list = new List<IntelligentToiletModel>();
            switch (intelligentToilet.Order)
            {
                case 1:
                    list = res.Data.OrderByDescending(r => r.vacancy_man).ToList();
                    break;
                case 2:
                    list = res.Data.OrderByDescending(r => r.vacancy_woman).ToList();
                    break;
                case 3:
                    list = res.Data.OrderByDescending(r => r.vacancy_baby).ToList();
                    break;
                case 4:
                    list = res.Data.OrderByDescending(r => r.vacancy_third).ToList();
                    break;
                default:
                    list = res.Data;
                    break;
            }
            res.Data = list;
            return res;
        }

        [HttpPost]
        public async Task<IntelligentToiletListResponseNew> GetIntelligentToiletListMethodNew(IntelligentToiletRequest intelligentToilet)
        {
            var res = await wsService.IntelligentToiletListMethodNew(intelligentToilet);
            var list = res.Data.OrderBy(r => r.floor).ToList();
            res.Data = list;
            return res;
        }
    }

}