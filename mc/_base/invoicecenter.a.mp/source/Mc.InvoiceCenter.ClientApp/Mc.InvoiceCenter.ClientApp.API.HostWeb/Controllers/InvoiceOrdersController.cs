using Mc.InvoiceCenter.ClientApp.Service;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers
{
    public class InvoiceOrdersController : ApiController
    {
        [HttpPost]
        [Route("InvoiceOrders/Invoice")]
        public async Task<HttpResponseMessage> Invoice(InvoiceRequest invoice)
        {
            try
            {
                string xmlParam = invoice.xmlParam;
                var EnvironmentType = Util.Config.EnvironmentType;
                HttpResponseMessage result = await InvoiceOrdersService.VerifySign(xmlParam, EnvironmentType);
                return result;
            }
            catch (System.Exception)
            {
                throw new System.Exception("参数异常!");
            }

        }
    }
}
