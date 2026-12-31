//using Mc.Mall.Code;
//using Mc.OpenPlatform.ClientApp.Code;
//using Mc.OpenPlatform.ClientApp.ContractModel;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
//using Mc.OpenPlatform.ClientApp.Service.Park;
//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web.Http;

//namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Park.Controllers.V1
//{
//    /// <summary>
//    /// 第三方优惠
//    /// </summary>
//    [Route("Customization/Discount/v1")]
//    public class DiscountController : BaseController
//    {
//        static DzDiscountService dzDiscountService = new DzDiscountService();

//        /// <summary>
//        /// 获取会员权益
//        /// </summary>
//        /// <param name="param"></param>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("GetMemberRight")]
//        public async Task<APIResponse<DzMemberRight>> GetMemberRight([FromBody]DzMemberRightsParam param)
//        {
//            var result = new APIResponse<DzMemberRight>();
//            var basicInfo = GetBasicInfo();

//            if (param == null)
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(param.CardNo) && string.IsNullOrWhiteSpace(param.Mobile))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：会员卡号和手机号必须二选一";
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(param.ParkCode))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：车场编号为空";
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(param.PlateNo))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：车牌号为空";
//                return result;
//            }

//            result = await dzDiscountService.GetMemberRight(basicInfo.MallID, param.CardNo, param.Mobile,param.ParkCode,param.PlateNo);

//            return result;
//        }

//        /// <summary>
//        /// 核销会员权益
//        /// </summary>
//        /// <param name="param"></param>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("UseMemberRight")]
//        public async Task<APIResponse> UseMemberRight([FromBody]UseDzMemberRightParam param)
//        {
//            var result = new APIResponse();
//            var basicInfo = GetBasicInfo();

//            if (param == null)
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }

//            if (string.IsNullOrWhiteSpace(param.RightID))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：权益ID";
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(param.CardNo) && string.IsNullOrWhiteSpace(param.Mobile))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：会员卡号和手机号必须二选一";
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(param.ParkCode))
//            {
//                result.Code = (int)ClientCode.ParamsError;
//                result.Message = "参数异常：车场编号为空";
//                return result;
//            }

//            result = await dzDiscountService.UseMemberRight(basicInfo.MallID, param.CardNo, param.Mobile, param.RightID, param.ParkCode);

//            return result;
//        }
//    }
//}
