//using Mc.OpenPlatform.ClientApp.ContractModel;
//using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
//using Mc.OpenPlatform.ClientApp.Service.User;
//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web.Http;

//namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.User.Controllers.V1
//{
//    /// <summary>
//    /// 会员卡相关信息
//    /// </summary>
//    [Route("Customization/User/MemberCard/v1")]
//    public class MemberCardController : BaseController
//    {
//        #region 初始化
//        private MemberCardService menberCardSer = new MemberCardService();
//        #endregion

//        #region 根据手机号或者会员卡号查询对应卡等级和折扣率

//        /// <summary>
//        /// 根据手机号或者会员卡号查询对应卡等级和折扣率
//        /// </summary>
//        /// <param name="param">入参</param>
//        /// <returns></returns>
//        [HttpPost]
//        [Route("Get/ByMobileOrMallCardNo/")]
//        public async Task<APIResponse<GetMemberCardInfoModel>> GetByMobileOrMallCardNo([FromBody]GetMemberCardInfoParam param)
//        {
//            #region 参数判断
//            if (param==null)
//                return ResponseBuilder.Create<GetMemberCardInfoModel>(Code.ClientCode.ParamsError);
//            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.MallCardNo))
//                return ResponseBuilder.Create<GetMemberCardInfoModel>(Code.ClientCode.ParamsError);
//            #endregion

//            #region 获取基础信息
//            var basicInfo = GetBasicInfo();
//            if (basicInfo == null)
//                return ResponseBuilder.Create<GetMemberCardInfoModel>(Code.ClientCode.BasicInfoIsNull);
//            #endregion

//            #region 调用service
//            return await menberCardSer.GetMemberInfoByMobileOrMallCardNo(param: param, mallID: basicInfo.MallID);
//            #endregion
//        }
//        #endregion

//    }
//}
