using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 活动测试控制器
    /// </summary>
    public class PromotionTestController : BaseApiController
    {
        /// <summary>
        /// 活动业务数据
        /// </summary>
        private static ActivityService activitySer = new ActivityService();

        #region 报名Test 无资格核销
        [CheckUserToken]
        [HttpPost]
        public async Task<ActivitySubmitSignInfoResponse> SignUp(ActivitySignRequest request)
        {
            var result = new ActivitySubmitSignInfoResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            request.UID = UID;
            request.CompletePay_Url = Util.WebConfig.CompletePay_Url;
            request.Pay_Url = Util.WebConfig.Pay_Url;
            request.Pay_ExpireMintues = Util.WebConfig.Pay_ExpireMintues;
            return await activitySer.SignUpTest(request);
        }
        #endregion

    }
}
