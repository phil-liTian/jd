using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 商品码
    /// </summary>
    public class CustomBarCodeController : BaseApiController
    {
        /// <summary>
        /// 获取当前批次最新的记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetNewestRecordDto> GetNewestRecord(GetNewestRecordRequest request)
        {
            return CustomBarCodeRecordBusiness.GetInstance.GetNewestRecord(request);
        }


        /// <summary>
        /// 条形码生成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result CreateBarCode(CreateCustomBarCodeRequest request)
        {
            return  CustomBarCodeRecordBusiness.GetInstance.CreateBarCode(request, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取导出记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public PageResult<List<CustomBarCodeRecord>> GetList(GetBarCodeRecordRequest request) {
            return CustomBarCodeRecordBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取商品库成功记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<CustomBarCodeRecord> GetInfo(long id,long mallId) {
            return CustomBarCodeRecordBusiness.GetInstance.GetOne(id,mallId);
        }


        /// <summary>
        /// 获取商品批次号列表
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetProductBatchDto>> GetProductBatch(long productId, long mallId) {
            return CustomBarCodeRecordBusiness.GetInstance.GetProductBatch(productId, mallId);
        }

    }
}
