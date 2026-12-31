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
    /// 浮动广告
    /// </summary>
    public class AdsFloatController : BaseApiController
    {
        private static PageLocationService pageLocationService = new PageLocationService();
        private static AdsFloatService adsFloatService = new AdsFloatService();

        #region 获取支持浮动广告的页面列表

        /// <summary>
        /// 获取支持浮动广告的页面列表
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

            result = await pageLocationService.GetListFloat(request);

            return result;
        }
        #endregion

        #region  弹出浮动广告

        /// <summary>
        /// 弹出浮动广告
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AdsFloatResponse> AdsFloatShow(AdsFloatRequest request)
        {
            var result = new AdsFloatResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await adsFloatService.GetAdsFloat(request);

            return result;
        }

        #endregion


    }
}
