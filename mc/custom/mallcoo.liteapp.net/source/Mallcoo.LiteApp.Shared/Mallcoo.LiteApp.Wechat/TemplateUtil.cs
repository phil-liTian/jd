using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    public class TemplateUtil
    {
        private ILitelog log;
        public TemplateUtil(ILitelog liteLog)
        {
            log = liteLog;
        }


        /// <summary>
        /// 获取草稿箱内的所有临时代码草稿
        /// </summary>
        /// <returns></returns>
        /// get

        public async Task<TemplateManagerResponse> GetTempleTemplate(TemplateManagerRequest request)
        {
            string url = string.Format(WechatLiteUrl.GETTEMPLATEDRAFTLIST, request.access_token);
            TemplateManagerResponse result = await NetUtil.NetGetRequest<TemplateManagerResponse>(url, log);
            return result;
        }


        /// <summary>
        /// 获取代码模版库中的所有小程序代码模版
        /// </summary>
        /// get
        ///   /// <returns></returns>
        public async Task<GetTemplateListResponse> GetTemplateList(GetTemplateListRequest request)
        {
            string url = string.Format(WechatLiteUrl.GETTEMPLATELIST, request.access_token);
            GetTemplateListResponse result = await NetUtil.NetGetRequest<GetTemplateListResponse>(url, log);
            return result;
        }


        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// post
        ///   /// <returns></returns>
        public async Task<AddTemplateResponse> AddTemplate(AddTemplateRequest request)
        {
            string url = string.Format(WechatLiteUrl.ADDTOTEMPLATE, request.access_token);
            AddTemplateResponse result = await NetUtil.NetPostRequest<AddTemplateResponse>(url, request, log);
            return result;
        }


        /// <summary>
        /// 删除指定小程序代码模版
        /// </summary>
        /// post
        ///   /// <returns></returns>
        public async Task<DeleteTemplateResponse> DeleteTemplate(DeleteTemplateRequest request)
        {
            string url = string.Format(WechatLiteUrl.DELETETEMPLATE, request.access_token);
            DeleteTemplateResponse result = await NetUtil.NetPostRequest<DeleteTemplateResponse>(url, request, log);
            return result;
        }

    }
}
