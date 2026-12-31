using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive;
using Mc.OpenPlatform.ClientApp.Service.Incentive;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Incentive.Controllers.V1
{
    /// <summary>
    /// 满赠与消费对应关系
    /// </summary>
    [Route("Incentive/Consume/v1")]
    public class TradeController : BaseController
    {
        #region 上传不可参与线上满赠的消费数据
        /// <summary>
        /// 上传不可参与线上满赠的消费数据  1年没访问量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Upload/consume")]
        public async Task<APIResponse> UploadConsume([FromBody]UploadConsumeParam request)
        {
            APIResponse response = new APIResponse() { Code = (int)Code.ClientCode.Success };

            #region 入参及基础信息判断
            if (request == null || string.IsNullOrWhiteSpace(request.TransID) || request.TradeAmount <= 0
                || (request.McShopID <= 0 && string.IsNullOrWhiteSpace(request.DevShopID) && string.IsNullOrWhiteSpace(request.CrmShopID)))
            {
                response.Code = (int)Code.ClientCode.ParamsError;
                response.Message = Code.ClientCode.ParamsError.Description();
                return response;
            }

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.Fail.Description();
                return response;
            }
            #endregion

            response = await ConsumeService.GetInstance.UploadConsume(request, basicInfo);
            return response;
        }
        #endregion

        #region 查询消费数据是否参与过满赠（线上+线下）
        /// <summary>
        /// 查询消费数据是否参与过满赠（线上+线下）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ForJoin/")]
        public async Task<APIResponse<bool>> GetForJoin([FromBody]GetForJoinParam request)
        {
            APIResponse<bool> response = new APIResponse<bool> { Code = (int)ClientCode.Success };

            #region 入参及基础信息判断
            if (request == null || request.TradeAmount <= 0
                || (request.McShopID <= 0 && string.IsNullOrWhiteSpace(request.DevShopID) && string.IsNullOrWhiteSpace(request.CrmShopID)))
            {
                response.Code = (int)Code.ClientCode.ParamsError;
                response.Message = Code.ClientCode.ParamsError.Description();
                return response;
            }

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
            {
                response.Code = (int)ClientCode.BasicInfoIsNull;
                response.Message = ClientCode.Fail.Description();
                return response;
            }
            #endregion

            return await ConsumeService.GetInstance.GetForJoin(request, basicInfo);
        }
        #endregion
    }
}
