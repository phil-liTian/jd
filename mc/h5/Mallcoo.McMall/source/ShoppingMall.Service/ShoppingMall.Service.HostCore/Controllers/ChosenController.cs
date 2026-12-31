using ShoppingMall.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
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
