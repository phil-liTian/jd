using System.Threading.Tasks;
using System.Web.Http;
using Mc.DataAccess.Model.Callbacks;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.Service.BI;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.BI.Controllers.V2
{
	[Route("BI/Webhook/v2")]
	public class BIWebhookController : BaseController
	{
		private readonly BIWebhookService _webhookService = new BIWebhookService();
		
		/// <summary>
		/// µ•»’30
		/// </summary>
		/// <param name="param"></param>
		/// <returns></returns>
		[HttpPost]
		[Route("Callback")]
		public async Task<APIResponse> Callback([FromBody] CallbackRequest param)
		{
			if (param == null || string.IsNullOrWhiteSpace(param.Mode))
				return ResponseBuilder.Create(ClientCode.ParamsError);

			if (GetBasicInfo() == null)
				return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);

			return await _webhookService.CallbackAsync(param);
		}
	}
}