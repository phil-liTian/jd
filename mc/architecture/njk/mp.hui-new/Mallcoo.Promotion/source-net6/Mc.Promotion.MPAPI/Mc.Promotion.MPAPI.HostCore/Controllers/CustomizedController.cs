using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.MPAPI.HostCore.Controllers
{
    /// <summary>
    /// 活动定制
    /// </summary>
	[Route("Customized/[action]")]
    [ApiController]
    public class CustomizedController : BaseController
    {
        #region 构造
        private readonly ActCustomizedService actCustomizedService;
        /// <summary>
        /// 构造
        /// </summary>
        public CustomizedController(ActCustomizedService actCustomizedService)
        {
            this.actCustomizedService = actCustomizedService;
        }
        #endregion


        #region 获取活动列表
        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<GetActListResponse>> GetActList(GetActListRequest request)
        {
            return await actCustomizedService.GetActList(request);
        }

        #endregion


    }
}
