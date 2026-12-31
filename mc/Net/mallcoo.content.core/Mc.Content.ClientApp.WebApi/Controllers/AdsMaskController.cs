using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 遮罩广告
    /// </summary>
    public class AdsMaskController : BaseApiController
    {
        private static PageLocationService pageLocationService = new PageLocationService();
        private static AdsMaskService adsMaskService = new AdsMaskService();

        #region 获取支持遮罩广告的页面列表

        /// <summary>
        /// 获取支持遮罩广告的页面列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageLocationListResponse> GetPageLocationList(PageLocationRequest request)
        {
            var result = new PageLocationListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await pageLocationService.GetList(request);

            return result;
        }

        /// <summary>
        /// 获取支持遮罩广告的页面列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<PageLocationListResponse> GetPageLocationList(long mid)
        {
            var result = new PageLocationListResponse();
            var pageLocationRequest = new PageLocationRequest() { Mid = mid };

            result = await pageLocationService.GetList(pageLocationRequest);

            return result;
        }

        #endregion

        #region  弹出遮罩广告

        /// <summary>
        /// 弹出遮罩广告
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AdsMaskResponse> AdsMaskShow(AdsMaskRequest request)
        {
            var result = new AdsMaskResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await adsMaskService.GetAdsMask(request);

            return result;
        }

        /// <summary>
        /// 弹出遮罩广告
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<AdsMaskResponse> AdsMaskShow(long mid,long pid,long uid,string uuid="")
        {
            var result = new AdsMaskResponse();
            var adsMaskRequest = new AdsMaskRequest() {Mid=mid,Pid=pid,UID=uid,uuid = uuid};

            result = await adsMaskService.GetAdsMask(adsMaskRequest);

            return result;
        }
        #endregion


    }
}
