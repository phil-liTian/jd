using Mc.Mall.ClientApp.API.HostCore.Filters;
using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 首页
    /// </summary>
    public class HomeController : BaseApiController
    {
        private static MallService mallService = new MallService();
        private static HomeService homeService = new HomeService();
        
        [HttpPost]
        public async Task<HomeIndexAllResponse> GetIndexAll_toKey(HomeIndexRequest request)
        {
            HomeIndexAllResponse result = await homeService.GetIndexAll(request);
            if (result == null || result.Code != 1 || result.Data == null || result.Data.IndexPage == null)
            {
                request.PlatForm = Enum.PlatForm.WeiXin;
                result = await homeService.GetIndexAll(request);
            }

            if (result.Code == Convert.ToInt32(Code.CodeEnum.Success))
            {                
                //indexPage 获取商场名称
                if (result.Data.IndexPage == null)
                {
                    result.Code = Convert.ToInt32(Code.CodeEnum.MallNotExistOrNormal);
                    result.Message = "商场不存在或已被冻结";
                }
                var mallName = result.Data.IndexPage.MallName;
                if (string.IsNullOrWhiteSpace(mallName))
                {
                    var resMall = await mallService.Get(request.MallID);
                    if (resMall.Code == Convert.ToInt32(Code.CodeEnum.Success) && resMall.Data != null)
                    {
                        result.Data.IndexPage.MallName = resMall.Data.Name;
                    }
                }
            }

            return result;
        }
    }
}
