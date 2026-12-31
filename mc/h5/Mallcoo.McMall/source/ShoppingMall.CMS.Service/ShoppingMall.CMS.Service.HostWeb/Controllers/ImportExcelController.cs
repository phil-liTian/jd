using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Flush;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ImportExcel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// excel导入相关
    /// </summary>
    public class ImportExcelController : BaseApiController
    {
        /// <summary>
        /// 获取批量发货记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.OrderList)]
        public Result<PageResult<List<ImportDeliveryTask>>> GetImportDeliveryRecords(ImportDeliveryRecordsSearch search)
        {
            var result = new Result<PageResult<List<ImportDeliveryTask>>>();
            result.Data = ImportExcelBusiness.GetInstance.GetRecords(search);
            return result;
        }

        /// <summary>
        /// 批量发货 导入数据 （仅支持单个文件导入）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.OrderList)]
        public Result ImportExcelData(long mallID,long posID)
        {
            var result = new Result();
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
            string userName = this.CurrentCMSUser.Name;
            long uid = this.CurrentCMSUser.ID;
            return ImportExcelBusiness.GetInstance.ImportExcelData(file.InputStream, currFileExtension, mallID, posID, uid, userName);
        }

        /// <summary>
        /// 批量导入商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public Result ProductImport(long mallId)
        {
            var result = new Result();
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
            return ProductImportBusiness.GetInstance.Import(file.InputStream, mallId, currFileExtension==".xlsx");
        }


        /// <summary>
        /// 批量导入商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public Result ProductImportUpdate(long mallId)
        {
            var result = new Result();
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
            return ProductImportBusiness.GetInstance.Import(file.InputStream, mallId, currFileExtension == ".xlsx",true);
        }


    }
}
