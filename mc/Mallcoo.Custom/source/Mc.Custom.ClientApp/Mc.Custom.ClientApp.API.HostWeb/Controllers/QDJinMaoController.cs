using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.JinMao;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class QDJinMaoController : ApiController
    {
        [HttpPost]
        public async Task<TagsBonusTimesRespose> GetMemberTagsBonusTimes(TagsBonusTimesRequest request)
        {
            return await JinMaoService.GetTagsBonusTimes(request);
        }
    }
}
