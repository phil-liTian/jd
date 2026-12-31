using System.Threading.Tasks;
using Mc.DataAccess.Model.Callbacks;
using Mc.OpenPlatform.ClientApp.ContractModel;

namespace Mc.OpenPlatform.ClientApp.Service.BI
{
	public sealed class BIWebhookService
	{
		public async Task<APIResponse> CallbackAsync(CallbackRequest param)
		{
			//var response = await Mc.DataAccess.Client.ApiClient.GetInstance.CallbackBIOpenApi(param);
			var response = await Mc.BIOpenApi.Client.ApiClient.GetInstance.CallbackBIOpenApi(param);
			return new APIResponse
			{
				Code = response.Code,
				Message = response.Message
			};
		}
	}
}