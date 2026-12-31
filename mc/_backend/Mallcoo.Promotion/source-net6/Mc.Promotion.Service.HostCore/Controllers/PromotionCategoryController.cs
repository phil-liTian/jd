using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.Service.HostCore.Controllers
{
    [Route("[controller]/[action]")]
    public class PromotionCategoryController : BaseController
    {
        #region 业务
        private readonly PromotionService proService;
        public PromotionCategoryController(PromotionService proService)
        {
            this.proService = proService;
        }
        #endregion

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
