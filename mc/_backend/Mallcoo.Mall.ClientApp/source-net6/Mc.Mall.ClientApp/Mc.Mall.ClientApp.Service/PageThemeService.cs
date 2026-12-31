using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class PageThemeService
    {
        private readonly PageThemeRepo pcRepo;

        public PageThemeService(PageThemeRepo pcRepo)
        {
            this.pcRepo = pcRepo;
        }

        public async Task<PageThemeResponse> Get(PageThemeRequest request)
        {
            PageThemeResponse result = new PageThemeResponse();
            result.Data = new PageThemeModel();
            //验证参数
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await pcRepo.GetThemeCss(request.MallID);
            if (item != null)
            {
                result.Data = ModelConverter.ConvertObject<PageTheme, PageThemeModel>(item);
            }
            return result;
        }
    }
}
