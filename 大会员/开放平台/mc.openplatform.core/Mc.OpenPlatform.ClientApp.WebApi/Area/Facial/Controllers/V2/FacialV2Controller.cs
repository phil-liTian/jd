//using Mc.OpenPlatform.ClientApp.Code;
//using Mc.OpenPlatform.ClientApp.ContractModel;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Param;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
//using Mc.OpenPlatform.ClientApp.Service.Facial;
//using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;
//using System.Web.Http;


//namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Facial.Controllers.V1
//{
//    /// <summary>
//    /// BI数据
//    /// </summary>
//    [Route("Facial/v2")]
//    public class FacialV2Controller : BaseController
//    {
//        #region 初始化

//        /// <summary>
//        /// 人脸识别服务
//        /// </summary>
//        private static FacialServiceV2 facialServiceV2 = new FacialServiceV2();


//        #endregion

//        /// <summary>
//        /// 绑定人脸与用户关系
//        /// </summary>
//        [HttpPost]
//        [Route("Bind/UserFace")]
//        public async Task<APIResponse<OpenUserModel>> BindUserFace([FromBody]BindUserFaceParamV2 param)
//        {
//            var basicInfo = GetBasicInfo();
//            if (basicInfo == null || basicInfo.MallID <= 0)
//            {
//                return ResponseBuilder.Create<OpenUserModel>(ClientCode.Error);
//            }

//            var result = await facialServiceV2.BindUserFace(basicInfo, param);

//            return result;
//        }

//        /// <summary>
//        /// 通过人脸获取用户信息
//        /// </summary>
//        [HttpPost]
//        [Route("Get/User/ByFace")]
//        public async Task<APIResponse<OpenUserModel>> GetUserByFace([FromBody]GetUserByFaceParamV2 param)
//        {
//            var basicInfo = GetBasicInfo();
//            if (basicInfo == null || basicInfo.MallID <= 0)
//            {
//                return ResponseBuilder.Create<OpenUserModel>(ClientCode.Error);
//            }

//            var result = await facialServiceV2.GetUserByFace(basicInfo, param);

//            return result;
//        }


//    }
//}
