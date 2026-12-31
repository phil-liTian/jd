using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Express;
using System.Collections.Generic;
using System.Web.Http;
using System.Linq;
using ShoppingMall.Service.Express;
using ShoppingMall.ContractModel.ShoppingService.ExpressRequest;
using ShoppingMall.General.Kuaidi100.SDK.Response;
using System.Threading.Tasks;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class ExpressController : BaseApiController
    {

        /// <summary>
        /// 获取所有物流公司
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel<List<ExpressComponyResponse>> GetExpressCompony()
        {
            return ExpressService.GetInstance.GetExpressCompany();
        }

        /// <summary>
        /// 获取所有物流信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<ExpressFollowResponse> GetExpressFollows(ExpressFollowRequest request)
        {
            return ExpressService.GetInstance.GetExpressFollows(request);
        }

        /// <summary>
        /// 保存物流相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel SaveExpresses(ExpressRequest request)
        {
            return ExpressService.GetInstance.SaveExpresses(request);
        }


        /// <summary>
        /// 单号智能识别
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<AutoExpressNumberResponse>> AutoNumber(string num)
        {
            var result = new ResponseModel<AutoExpressNumberResponse>();
            var res = await ExpressService.GetInstance.AutoNumber(num);
            result.Code = res.Code;
            result.Message = res.Message;
            if (res.Data != null)
            {
                result.Data = Web.Util.ModelConverter.ConvertObject<AutoNumberResponse, AutoExpressNumberResponse>(res.Data);
            }
            return result;
        }
    }
}
