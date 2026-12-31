using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 新城吾悦接口
    /// </summary>
    public class XCWYController : BaseApiController
    {

        private XCWYService xcwyService => new XCWYService();


        #region 报名配置
        [HttpPost]
        public async Task<ApplyConfigResponse> GetApplyConfigByMallID(ApplyRequest request)
        {
            var res = await xcwyService.GetApplyConfigByMallID(request);
            return res;
        }
        #endregion

        #region 报名信息
        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyResponse> GetApplyMessage(ApplyRequest request)
        {
            request.UserID = UID;
            var res = await xcwyService.GetApplyMessage(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ApplyMessageResponse> SaveApplyMessage(SaveApplyRequest request)
        {
            request.UserID = UID;
            var res = await xcwyService.SaveApplyMessage(request);
            return res;
        }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> RewardGames(ApplyRequest request)
        {
            request.UserID = UID;
            var res = await xcwyService.RewardGames(request);
            return res;
        }
        #endregion

        #region 无牌进出场接口
        /// <summary>
        /// 无牌进出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> NoCarNotify(NoCarNotifyRequest request)
        {
            var res = await xcwyService.NoCarNotify(request);
            return res;
        }
        #endregion

        #region 查询实时车牌
        /// <summary>
        /// 查询出口处实时车牌
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> GetRealTimePlateNo(NoCarNotifyRequest request)
        {
            return await xcwyService.GetRealTimePlateNo(request);
        }
        #endregion

        #region 出口处二码合二为一
        /// <summary>
        /// 合二为一
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> GetOutPlateNo(NoCarNotifyRequest request)
        {
            return await xcwyService.GetOutPlateNo(request);
        }
        #endregion
    }
}
