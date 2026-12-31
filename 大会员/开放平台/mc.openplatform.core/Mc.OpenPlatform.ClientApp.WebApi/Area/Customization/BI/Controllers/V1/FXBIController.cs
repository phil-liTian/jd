//using Mc.Mall.Code;
//using Mc.OpenPlatform.ClientApp.Code;
//using Mc.OpenPlatform.ClientApp.ContractModel;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.BI.Param;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Model;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param;
//using Mc.OpenPlatform.ClientApp.Service.Customization;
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
//    /// 复星BI接口
//    /// </summary>
//    [Route("Customization/BI/v1/FX")]
//    public class FXBIController : BaseController
//    {
//        static CustomService customService = new CustomService();

//        /// <summary>
//        /// 本年度各项目关键指标
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("AnnualMallKeyIndicator")]
//        public async Task<APIResponse<object>> AnnualMallKeyIndicator([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "AnnualMallKeyIndicator");
//        }

//        /// <summary>
//        /// 会员关键指标
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardKeyIndicator")]
//        public async Task<APIResponse<object>> MallcardKeyIndicator([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardKeyIndicator");
//        }

//        /// <summary>
//        /// 微信粉丝日关注/取关人数：
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("WXFansStatisticsDay")]
//        public async Task<APIResponse<object>> WXFansStatisticsDay([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "WXFansStatisticsDay");
//        }

//        /// <summary>
//        /// 各项目微信粉丝关注/取关人数
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("WXFansMallStatisticsDay")]
//        public async Task<APIResponse<object>> WXFansMallStatisticsDay([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "WXFansMallStatisticsDay");
//        }

//        /// <summary>
//        /// 会员新增渠道来源
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardDataSource")]
//        public async Task<APIResponse<object>> MallcardDataSource([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardDataSource");
//        }

//        /// <summary>
//        /// 会员新增(各项目)
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardMallNew")]
//        public async Task<APIResponse<object>> MallcardMallNew([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardMallNew");
//        }

//        /// <summary>
//        /// 会员活跃(各项目)
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardMallActive")]
//        public async Task<APIResponse<object>> MallcardMallActive([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardMallActive");
//        }

//        /// <summary>
//        /// 会员新增(总量)
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardNew")]
//        public async Task<APIResponse<object>> MallcardNew([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardNew");
//        }

//        /// <summary>
//        /// 会员活跃(总量)
//        /// </summary>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("MallcardActive")]
//        public async Task<APIResponse<object>> MallcardActive([FromBody]FXBIRequestParam request)
//        {
//            return await FXBIAPI(request, "MallcardActive");
//        }

//        private async Task<APIResponse<object>> FXBIAPI(FXBIRequestParam request, string action)
//        {
//            var result = new APIResponse<object>();
//            //var basicInfo = GetBasicInfo();
//            if (request == null)
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(request.StartDate))
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(request.EndDate))
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }
//            if (string.IsNullOrWhiteSpace(request.DateType))
//            {
//                result.Code = ClientCode.ParamsError.GetValue();
//                result.Message = ClientCode.ParamsError.GetDesc();
//                return result;
//            }
//            result = await CustomService.FXBIAPI(request, action);
//            return result;
//        }
//    }
//}
