using Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers;
using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb.Controllers
{
    public class InvoiceEmailController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel> SendEmail(SendEmailRequest request)
        {
            return await EmailService.sendEmail(request);
        }
    }
}
