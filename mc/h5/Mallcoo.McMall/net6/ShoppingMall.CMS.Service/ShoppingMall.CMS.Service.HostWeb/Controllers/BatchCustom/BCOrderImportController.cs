using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.BatchCustom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System.Web;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.BatchCustom
{
    /// <summary>
    /// 批量定制单 导入相关
    /// </summary>
    public class BCOrderImportController : BaseApiController
    {
        /// <summary>
        /// 获取批量定制单 导入详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public PageResult<List<GetBCImportDetailDto>> GetImportList(GetBCImportDetailRequest request)
        {
            return BatchCustomImportDetailBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 保存导入信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public async Task<Result> Import([FromForm] BCOrderImportRequest request, IFormFile file)
        {
            //BCOrderImportRequest request = new BCOrderImportRequest();
            var result = new Result();
            //var req = HttpContext.Current.Request;
            //request.MallID = Convert.ToInt64(req[nameof(request.MallID)]);
            //request.OrderNo = req[nameof(request.OrderNo)];
            //request.IsReset = Convert.ToBoolean(req[nameof(request.IsReset)]);
            //HttpFileCollection files = HttpContext.Current.Request.Files;
            //if (files == null)
            //{
            //    result.Code = CodeEnum.Error;
            //    result.Message = "文件不能为空";
            //    return result;
            //}
            //var file = files[0];
            if (file == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            using (var stream = file.OpenReadStream())
            {
                return await BatchCustomImportDetailBusiness.GetInstance.SaveImport(stream, currFileExtension, request, CurrentCMSUser);
            }
        }

        /// <summary>
        /// 获取酒标
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public Result<GetWineLabelDto> GetWineLabel(long mallId)
        {
            return BatchCustomImportDetailBusiness.GetInstance.GetWineLabel(mallId);
        }

        /// <summary>
        /// 更新导入明细 寄语相关
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public async Task<Result> UpdateBCWish(BCUpdateWishRequest request)
        {
            return await BatchCustomImportDetailBusiness.GetInstance.UpdateBCWish(request, WebConfig.Client_Base_Url, CurrentCMSUser);
        }


        /// <summary>
        /// 更新导入明细数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public Result UpdBCImportDetailQty(UpdBCImportDetailQtyRequest request)
        {
            return BatchCustomImportDetailBusiness.GetInstance.UpdBCImportDetailQty(request, CurrentCMSUser);
        }

        /// <summary>
        /// 更新导入明细 收货地址相关
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public async Task<Result> UpdBCImportDetailAddr(UpdBCImportDetailAddrRequest request)
        {
            return await BatchCustomImportDetailBusiness.GetInstance.UpdBCImportDetailAddr(request, CurrentCMSUser);
        }

        /// <summary>
        /// 更新导入记录的酒标或酒标背景
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public Result UpdBCImportDetailLabel(UpdBCImportDetailLabelRequest request)
        {
            return BatchCustomImportDetailBusiness.GetInstance.UpdBCImportDetailLabel(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public PageResult<List<GetImportHistoryDto>> GetImportHistory(GetImportHistoryRequest request)
        {
            return BatchCustomImportDetailBusiness.GetInstance.GetImportHistory(request);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public async Task<Result> Export(GetBCImportDetailRequest request)
        {
            return await BatchCustomImportDetailBusiness.GetInstance.Export(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, WebConfig.Client_Base_Url, this.CurrentCMSUser);
        }

    }
}
