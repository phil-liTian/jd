using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System.Web;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酉无忌批量下单
    /// </summary>
    public class CustomBatchOrderController : BaseApiController
    {

        [CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public async Task<Result> AddShoppingCartBatch([FromForm] AddShoppingCartBatctRequest request, IFormFile file)
        {
            //AddShoppingCartBatctRequest request = new AddShoppingCartBatctRequest();
            var result = new Result();
            //var req = HttpContext.Current.Request;
            //request.MallID = Convert.ToInt64(req[nameof(request.MallID)]);
            //request.UserID = Convert.ToInt64(req[nameof(request.UserID)]);
            //request.WCFont = req[nameof(request.WCFont)];
            //request.WTFont = req[nameof(request.WTFont)];
            //request.WCFontSize = req[nameof(request.WCFontSize)];
            //request.WTPreImg = req[nameof(request.WTPreImg)];
            //request.WCPreImg = req[nameof(request.WCPreImg)];

            //HttpFileCollection files = HttpContext.Current.Request.Files;
            if (file == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            //var file = files[0];
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            string env = WebConfig.EnvironmentType == "2" ? "" : "-t";
            using (var stream = file.OpenReadStream())
            {
                return await CustomOrderFlushBusiness.GetInstance.AddShoppingCartBatch(stream, currFileExtension, request.MallID, request.UserID, request, env);
            }
        }



    }
}
