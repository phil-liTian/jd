using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    /// <summary>
    /// Mall
    /// </summary>
    public class MallController : ApiRouteControllerBase
    {
        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public GetMallResponse Get(GetMallRequest request)
        {
            GetMallResponse result = new GetMallResponse();

            Mc.Mall.Service.ContractModel.GetMallInfoRequest req = new Mc.Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = request.MallID
            };
            var resInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(req);
            if (resInfo.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resInfo.Code;
                result.Message = resInfo.Message;
                return result;
            }
            result.Data = new MallCModel();
            result.Data.ID = resInfo.Data.MallID;
            result.Data.Name = resInfo.Data.MallName;
            result.Data.Logo = resInfo.Data.MallLogo;
            result.Data.UserAgreementDiyDesc = "";

            return result;
        }

        /// <summary>
        /// 用户 注册 协议内容【用user.api接口】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<GetUserAgreementResponse> GetUserAgreement(GetMallRequest request)
        {
            GetUserAgreementResponse result = new GetUserAgreementResponse();

            Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest reqMCS = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest()
            {
                MallID= request.MallID
            };
            var resMCS= await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);
            if(resMCS.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMCS.Code;
                result.Message = resMCS.Message;
                return result;
            }
            //result.Data.UserAgreementContent = resMCS.Data.

            return result;
        }
    }
}