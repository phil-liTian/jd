using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    public class ChosenController : BaseApiController
    {
        /// <summary>
        /// 获取聚合分类
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ResponseModel<List<ProductChosenModel>> GetProductChosenCategory(long mallId)
        {
            var result = new ResponseModel<List<ProductChosenModel>>();
            result.Data = ChosenService.GetInstance.GetProductChosenCategory(mallId);
            return result;
        }
    }
}
