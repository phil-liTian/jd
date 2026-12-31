using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System.Collections.Generic;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 加企微活动
    /// </summary>
    public class WeChatActController : BaseApiController
    {
        /// <summary>
        /// 加企微活动规则导入
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result ImportExcelData(long mallID)
        {
            var result = new Result();
            if (this.CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return result;
            }
            var files = Request.Form.Files;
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
            using (var stream = file.OpenReadStream())
            {
                return WeChatActRuleBusiness.GetInstance.ImportExcelData(stream, currFileExtension, mallID, this.CurrentCMSUser.ID, this.CurrentCMSUser.Name);
            }
        }

        /// <summary>
        /// 获取加企微参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public PageResult<List<GetWeChatActModel>> GetList(GetWeChatActRequest request)
        {
            if (this.CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return new PageResult<List<GetWeChatActModel>>();
            }

            return WeChatActRuleBusiness.GetInstance.GetList(request);
        }

        #region 酉无忌京东外呼


        /// <summary>
        /// 酉无忌京东外呼规则导入
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result ImportJDExcelData(long mallID)
        {
            var result = new Result();
            if (this.CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return result;
            }
            var files = Request.Form.Files;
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
            using (var stream = file.OpenReadStream())
            {
                return WeChatActRuleBusiness.GetInstance.ImportJDExcelData(stream, currFileExtension, mallID, this.CurrentCMSUser.ID, this.CurrentCMSUser.Name);
            }
        }
        #endregion
    }
}
