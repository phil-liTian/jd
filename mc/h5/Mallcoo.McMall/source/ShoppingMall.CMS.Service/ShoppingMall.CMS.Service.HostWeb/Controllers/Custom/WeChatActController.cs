using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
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
        public Result ImportExcelData(long mallID) {
            var result = new Result();
            if (this.CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser) {
                return result;
            }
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
            return WeChatActRuleBusiness.GetInstance.ImportExcelData(file.InputStream, currFileExtension, mallID, this.CurrentCMSUser.ID, this.CurrentCMSUser.Name);
        }

        /// <summary>
        /// 获取加企微参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public PageResult<List<GetWeChatActModel>> GetList(GetWeChatActRequest request) {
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
        public Result ImportJDExcelData(long mallID)
        {
            var result = new Result();
            if (this.CurrentCMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return result;
            }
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
            return WeChatActRuleBusiness.GetInstance.ImportJDExcelData(file.InputStream, currFileExtension, mallID, this.CurrentCMSUser.ID, this.CurrentCMSUser.Name);
        }
        #endregion
    }
}
