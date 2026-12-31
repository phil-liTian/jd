using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户接口 mp后台再调用 暂时先不加登录验证
    /// </summary>
    public class MallShopApiController : BaseApiController
    {
        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        public Result<List<MallShopResponse>> GetShopList(MallShopRequest param) {
            var result = new Result<List<MallShopResponse>>();
            try
            {
                var list = MallShopBusiness.GetInstance.GetShops(param);
                result.Data = list;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }
    }
}
