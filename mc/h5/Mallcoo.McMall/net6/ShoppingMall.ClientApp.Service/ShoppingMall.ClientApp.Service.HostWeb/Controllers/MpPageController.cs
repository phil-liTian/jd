using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// mp后台调用 解决跨域问题
    /// </summary>
    [Route("MP")]
    public class MpPageController : BaseApiController
    {

        /// <summary>
        /// 获取分类的名称--mp后台页面管理展示
        /// </summary>
        /// <param name="request"></param>
        [EnableCors("AllowMpOrigin")]
        [HttpPost("Category/GetCategoriesName")]
        public ResponseModel<List<PageCategoryBModel>> GetCategoriesName(PageCategoryRequest request)
        {
            var result = new ResponseModel<List<PageCategoryBModel>>();
            if (request == null)
            {
                return result;
            }
            result = CategoryService.GetInstance.GetCategoriesName(request);
            return result;
        }


        /// <summary>
        /// 商品信息列表 新
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Product/GetProductList")]
        [EnableCors("AllowMpOrigin")]
        public ResponseModel<ProductResponse> GetProductList([FromBody] GetProductListRequest request)
        {
            int page = 0;
            var data = ProductService.GetInstance.GetList(MallID, out page, request.categoryId, request.typeId, request.pi, request.ps, request.pNameLike, request.iCan, request.myBonus, request._sid, request.miniIndex, request.categoryType, request.parentCategoryID, request.refIds, request.refType, request.productID, request.Platform);
            ResponseModel<ProductResponse> response = new ResponseModel<ProductResponse>(data);
            response.Data.page = page;
            return response;
        }


        /// <summary>
        /// 首页 精选商品
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Chosen/GetList")]
        [EnableCors("AllowMpOrigin")]
        public ResponseModel<ChosenList> GetList(long? cid = 0)
        {
            return ChosenService.GetInstance.GetList(MallID, cid);
        }

        /// <summary>
        /// 获取商品拓展信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [EnableCors("AllowMpOrigin")]
        [Route("Product/GetExpandForList")]
        public async Task<ResponseModel<GetExpandForListModel>> GetExpandForList(GetProductLabelRequest request)
        {
            var result = new ResponseModel<GetExpandForListModel>();
            result.Data = await ProductService.GetInstance.GetExpandData(request);
            return result;
        }
    }
}
