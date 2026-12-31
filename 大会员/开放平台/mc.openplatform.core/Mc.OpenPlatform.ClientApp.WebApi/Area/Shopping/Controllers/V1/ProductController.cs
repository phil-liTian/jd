using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param;
using Mc.OpenPlatform.ClientApp.Service.Shopping;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Shopping.Controllers.V1
{

    /// <summary>
    /// 【电商】商品相关
    /// </summary>
    [Route("Shopping/Product/v1")]
    public class ProductController: BaseController
    {
        #region 初始化
        private ShoppingProductService shoppingProductService = new ShoppingProductService();
        #endregion
        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<GetProductListModel>>> GetList([FromBody] GetProductListParam param) {
            var result = new APIResponse<List<GetProductListModel>>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<List<GetProductListModel>>(ClientCode.BasicInfoIsNull);
            }
            result = await shoppingProductService.GetList(basicInfo.MallID, param);
            return result;
        }

        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<GetProductDetailModel>> GetDetail([FromBody] GetProductDetailParam param) {
            var result = new APIResponse<GetProductDetailModel>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<GetProductDetailModel>(ClientCode.BasicInfoIsNull);
            }
            else if (param.ProductID <= 0 ) {
                return ResponseBuilder.Create<GetProductDetailModel>(ClientCode.ParamsError);
            }
            result = await shoppingProductService.GetDetail(basicInfo.MallID, param);
            return result;
        }


        /// <summary>
        /// 获取商品详情微信小程序 太阳码
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Wx/GetQRCode")]
        public async Task<APIResponse<GetProductDetailQRCodeModel>> GetDetailQRCode([FromBody] GetProductDetailQRCodeParam param)
        {
            var result = new APIResponse<GetProductDetailQRCodeModel>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<GetProductDetailQRCodeModel>(ClientCode.BasicInfoIsNull);
            }
            result = await shoppingProductService.GetDetailQRCode(basicInfo.MallID, param);
            return result;
        }

        /// <summary>
        /// 获取商品参与营销活动价格
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Activity/Price")]
        public async Task<APIResponse<List<GetProductActivityPriceModel>>> GetActivityPrice([FromBody]  GetProductActivityPriceParam param) {
            var result = new APIResponse<List<GetProductActivityPriceModel>>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<List<GetProductActivityPriceModel>>(ClientCode.BasicInfoIsNull);
            }
            result = await shoppingProductService.GetActivityPrice(basicInfo.MallID, param);
            return result;
        }
    }
}
