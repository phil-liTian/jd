using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;

using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

/****************************************************************

*   作者：景江涛
*   创建时间：2017/12/18 13:48:31
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.Service.Message
{
    /// <summary>
    ///  单日80000
    /// </summary>
    public class WeiXinMessageService
    {

        #region 实例化

        private static readonly Lazy<WeiXinMessageService> lazy = new Lazy<WeiXinMessageService>(() => { return new WeiXinMessageService(); });
        public static WeiXinMessageService Instance
        {
            get
            {
                return lazy.Value;
            }
        }

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();



        #endregion

        public async Task<APIResponse> SendTemplateMessage(WeiXinTemplateMsgParam request, long mallID)
        {
            var response = new APIResponse() { Code = (int)ClientCode.Success };
            UserBatchCModel user = null;
            if (string.IsNullOrEmpty(request.Data) || string.IsNullOrEmpty(request.TemplateID) || string.IsNullOrEmpty(request.Url))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常";
                return response;
            }
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userService.GetUser(mallID, 2, request.Mobile);
            }
            else if (!string.IsNullOrEmpty(request.MallCardNo))
            {
                user = await userService.GetUser(mallID, 3, request.MallCardNo);
            }
            else
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常";
                return response;
            }
            if (user == null)
            {
                response.Code = (int)ClientCode.Error;
                response.Message = "会员信息获取失败";
                return response;
            }
            try
            {
                var req = new Mc.OPService.ContractModel.SendTemplateMessageRequest();
                req.data = HttpUtility.UrlDecode(request.Data, System.Text.Encoding.UTF8);
                req.MallID = mallID;
                req.PlatForm = Mc.OPService.Enum.PlatForm.WeiXin;
                req.templateID = request.TemplateID;
                req.url = request.Url;
                req.OpenID = user.WXOauthID;
                //req.userID = user.UserID;//接口调整不在支持UserID
                if (!string.IsNullOrWhiteSpace(request.PagePath) && request.PagePath.StartsWith("http"))
                {
                    request.PagePath = "pages/index/index?q=" + HttpUtility.UrlEncode(request.PagePath);
                }
                req.miniprogram = new OPService.ContractModel.TempleteModel_MiniProgram
                {
                    appid = request.AppId,
                    pagepath = request.PagePath
                };
                var res = await Mc.OPService.Client.APIClient.GetInstance.SendTemplateMessageAsync(req);
                response.Code = (int)res.Code;
                response.Message = res.Message;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = "内部出错";
                return response;
            }




        }

    }
}
