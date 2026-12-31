using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    ///OA使用接口
    /// </summary>
    public class CustomOAController : BaseApiController
    {
        private CustomOAService oaService => new CustomOAService();

        #region 港汇恒隆 绿宝地锁
      
        /// <summary>
        ///  管理员获取车位列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FloorLockListModelResponse> AdminGetFloorLockList(GetMemberProfileRequest request)
        {
            var res = await oaService.AdminGetFloorLockList(request);
            return res;
        }

        /// <summary>
        /// 管理员确认降锁:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AdminConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            var res = await oaService.AdminConfirmFloorLockUpdownState(request);
            return res;
        }
        /// <summary>
        /// 降锁记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FloorLockLiftRecordResponse> AdminGetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            var res = await oaService.AdminGetFloorLockLiftRecord(request);
            return res;
        }
        #endregion

    }
}
