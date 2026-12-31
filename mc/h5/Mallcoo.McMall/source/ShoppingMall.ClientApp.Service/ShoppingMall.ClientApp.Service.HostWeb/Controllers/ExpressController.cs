using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Express;
using System.Collections.Generic;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    public class ExpressController : BaseApiController
    {
        private ExpressService expressService;
        public ExpressController()
        {
            expressService = new ExpressService();
        }

        /// <summary>
        /// 所有的快递公司 包含禁用的
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public ResponseModel<List<ExpressCompany>> GetCompanys()
        {
            var data = ExpressBusiness.GetInstance.ExpressCompanys();
            ResponseModel<List<ExpressCompany>> result = new ResponseModel<List<ExpressCompany>>(data);
            return result;
        }

        /// <summary>
        /// 物流信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        [CheckUserToken]
        [System.Web.Http.HttpPost]
        public ResponseModel<ExpressList> GetList(long orderID)
        {
            var data = expressService.GetList(UID, orderID);

            ResponseModel<ExpressList> result = new ResponseModel<ExpressList>(data);
            return result;
        }

        /// <summary>
        /// 根据订单Id获取其对应的物流明细（新版使用）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        [CheckUserToken]
        [System.Web.Http.HttpPost]
        public ResponseModel<ExpressList> GetExpressFollowByExpressNumber_New(long orderId, long returnOrderId = 0, long expressId = 0, SourceType sourceType = SourceType.Shopping)
        {
            if (sourceType == 0)
            {
                sourceType = SourceType.Shopping;
            }
            var data = expressService.GetExpressFollowByExpressNumber_New(orderId, returnOrderId, expressId, sourceType);
            ResponseModel<ExpressList> response = new ResponseModel<ExpressList>(data);
            return response;
        }


        /// <summary>
        /// 根据物流单号获取其对应的物流明细（老版使用）
        /// </summary>
        /// <param name="companyCode">物流公司编码</param>
        /// <param name="expressNumber">物流单号</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpGet]
        public ResponseModel<ExpressList> GetExpressFollowByExpressNumber(string companyCode, string expressNumber)
        {
            var data = expressService.GetExpressFollowByExpressNumber(companyCode, expressNumber);
            ResponseModel<ExpressList> response = new ResponseModel<ExpressList>(data);
            return response;
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<ExpressFollowResponse> GetExpressList(ExpressFollowRequest request)
        {
            return expressService.GetExpressList(request);
        }

        /// <summary>
        /// 地址自动识别
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<ExpressParserModel> ExpressParser(ExpressParserRequest request)
        {
            return expressService.ExpressParser(request);
        }
    }
}