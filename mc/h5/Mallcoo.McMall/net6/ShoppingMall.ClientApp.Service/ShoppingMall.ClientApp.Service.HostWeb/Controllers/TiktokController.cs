using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音小程序相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class TiktokController : BaseApiController
    {

        /// <summary>
        /// 获取抖音手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<TiktokGetPhoneNumModel>> GetPhoneNumber(TiktokGetPhoneNumRequest request)
        {

            return await TiktokBusiness.GetInstance.GetPhoneNumber(request);
        }

        /// <summary>
        /// 获取抖音号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<TiktokConfigModel> GetConfig(long mallId)
        {
            return TiktokBusiness.GetInstance.GetTiktokConfig(mallId);
        }
    }
}
