using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    public class PromotionCategoryController:BaseController
    {
        private static PromotionService proService = new PromotionService();

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PromotionCategoryListResponse> GetList(PromotionCategoryListRequest request)
        {
            PromotionCategoryListResponse result = new PromotionCategoryListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await proService.GetCategoryList(request);
            return result;
        }
    }
}
