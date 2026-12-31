using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallController : BaseApiController
    {
        private static MallConfigRepo mcRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public Service.ContractModel.MallGetResponse GetMall(long MallID)
        {
            MallGetRequest request = new MallGetRequest()
            {
                ID = MallID,
            };
            return ClientUser.Service.Client.APIClient.GetInstance.GetMall(request);
        }

        [HttpPost]
        public MallGetResponse Get([FromBody]long MallID)
        {
            MallGetRequest request = new MallGetRequest()
            {
                ID = MallID,
            };
            return Service.Client.APIClient.GetInstance.GetMall(request);
        }

        //[HttpGet]
        //public ResponseModel<string> Get2(string request)
        //{
        //    return new ResponseModel<string>() { Data = request };
        //}

        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallConfigResponse> GetMallConfig(GetMallConfigRequest request)
        {
            GetMallConfigResponse result = new GetMallConfigResponse();
            result.Data = new MallConfigCModel();
            //获取商场配置信息
            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC != null)
            {
                result.Data.CRMSNSTypeList = resMC.CRMSNSTypeList;
                result.Data.AliPaySNSTypeList = resMC.AliPaySNSTypeList;
                result.Data.OauthLogin = resMC.OauthLogin ?? new List<int>();
                result.Data.CanExportPersonalData = resMC.CanExportPersonalData;
                result.Data.EnableExportSmsCheck = resMC.EnableExportSmsCheck;
            }
            return result;
        }
    }
}