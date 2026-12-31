using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酉无忌批量下单
    /// </summary>
    public class CustomBatchOrderController : BaseApiController
    {

        //[CheckPermission(PermissionType.JiuCustom)]
        [HttpPost]
        public async Task<Result> AddShoppingCartBatch()
        {
            AddShoppingCartBatctRequest request = new AddShoppingCartBatctRequest();
            var result = new Result();
            var req = HttpContext.Current.Request;
            request.MallID = Convert.ToInt64(req[nameof(request.MallID)]);
            request.UserID = Convert.ToInt64(req[nameof(request.UserID)]);
            request.WCFont = req[nameof(request.WCFont)];
            request.WTFont = req[nameof(request.WTFont)];
            request.WCFontSize = req[nameof(request.WCFontSize)];
            request.WTPreImg = req[nameof(request.WTPreImg)];
            request.WCPreImg = req[nameof(request.WCPreImg)];

            HttpFileCollection files = HttpContext.Current.Request.Files;
            if (files == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            var file = files[0];
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            string env = WebConfig.EnvironmentType == "2" ? "" : "-t";
            return await CustomOrderFlushBusiness.GetInstance.AddShoppingCartBatch(file.InputStream, currFileExtension, request.MallID, request.UserID, request, env);
        }


       
    }
}
