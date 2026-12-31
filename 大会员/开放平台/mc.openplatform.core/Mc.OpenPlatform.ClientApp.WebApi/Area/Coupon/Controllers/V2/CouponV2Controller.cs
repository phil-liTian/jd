using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Coupon;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V2
{
    /// <summary>
    /// 券相关接口V2
    /// </summary>
    [Route("Coupon/v2")]
    public class CouponV2Controller : BaseController
    {
        #region 通过用户ID发券接口

        /// <summary>
        /// 通过用户ID发券接口 单日200
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByOpenUserID/")]
        public async Task<APIResponse<List<SendByOpenUserIDModel>>> SendByOpenUserID([FromBody]SendByOpenUserIDParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByOpenUserID(param, basicInfo, false);
        }

        #endregion

        #region 通过手机号码发券接口

        /// <summary>
        /// 通过手机号码发券接口 最近3个月没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByMobile/")]
        public async Task<APIResponse<List<SendByMobileModel>>> SendByMobile([FromBody]SendByMobileParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByMobile(param, basicInfo, false);
        }

        #endregion

        #region 通过猫酷会员卡号发券

        /// <summary>
        /// 通过猫酷会员卡号发券 最近3个月没有访问
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Send/ByMallCardNo/")]
        public async Task<APIResponse<List<SendByMallCardNoModel>>> SendByMallCardNo([FromBody]SendByMallCardNoParam param)
        {
            //获取基础信息
            var basicInfo = GetBasicInfo();
            return await CouponSendService.GetInstance.SendByMallCardNo(param, basicInfo, false);
        }

        #endregion
    }
}
