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
    /// 【电商】 获取普通分类
    /// </summary>
    [Route("Shopping/Category/v1")]
    public class CategoryController : BaseController
    {

        #region 初始化
        private ShoppingCategoryService shoppingCategoryService=new ShoppingCategoryService();
        #endregion

        /// <summary>
        /// 获取商品一级普通分类
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Parent/GetList")]
        public async Task<APIResponse<List<ParentCategoryModel>>> GetParentCategoryList()
        {
            var result = new APIResponse<List<ParentCategoryModel>>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<List<ParentCategoryModel>>(ClientCode.BasicInfoIsNull);
            }
            result = await shoppingCategoryService.GetParentCategoryList(basicInfo.MallID);
            return result;
        }

        /// <summary>
        /// 获取商品二级普通分类
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Child/GetList")]
        public async Task<APIResponse<List<ChildrenCategoryModel>>> GetChildrenCategoryList([FromBody] GetChildrenCategoryListParam param)
        {
            var result = new APIResponse<List<ChildrenCategoryModel>>();
            var basicInfo = GetBasicInfo();
            if (basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<List<ChildrenCategoryModel>>(ClientCode.BasicInfoIsNull);
            } else if (param.ParentID < 0) {
                return ResponseBuilder.Create<List<ChildrenCategoryModel>>(ClientCode.ParamsError);
            }
            result = await shoppingCategoryService.GetChildrenCategoryList(basicInfo.MallID, param.ParentID);
            return result;
        }
    }
}
