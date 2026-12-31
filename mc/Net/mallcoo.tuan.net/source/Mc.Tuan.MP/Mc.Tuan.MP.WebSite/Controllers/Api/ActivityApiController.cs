using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.ContracModel;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers.Api
{
    //[AllowCrossSiteJsonApi]
    [EnableCors("Cors")]
    public class ActivityApiController : BasicApiController
    {
        /// <summary>
        /// 根据MallId查询营销活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TuanPager<TuanActivityModel>>> GetChanceActivityListByMallId(TuanActivityParam param)
        {
            var result= await TuanBusiness.GetChanceActivityListByMallId(param);
            return ResponseModel<TuanPager<TuanActivityModel>>.Success(result);
        }
    }
}
