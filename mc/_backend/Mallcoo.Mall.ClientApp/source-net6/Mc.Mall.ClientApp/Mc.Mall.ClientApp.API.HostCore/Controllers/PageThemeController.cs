using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PageThemeController : BaseApiController
    {
        private readonly PageThemeService pcService;

        public PageThemeController(PageThemeService pcService)
        {
            this.pcService = pcService;
        }

        [HttpPost]
        public Task<PageThemeResponse> GetThemeCss(PageThemeRequest request)
        {
            //PageThemeResponse result = new PageThemeResponse();
            //result.Data = new PageThemeModel();
            ////验证参数
            //if (request == null || request.MallID <= 0)
            //{
            //    result.Code = CodeEnum.ParamsError.GetValue();
            //    result.Message = CodeEnum.ParamsError.GetDesc();
            //    return result;
            //}
            //var theme = await pcService.Get(request);
            //string themeCode = (theme == null || theme.Data == null) ? "" : theme.Data.ThemeCode;

            return pcService.Get(request);
        }
    }
}
