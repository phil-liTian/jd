using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    public class UUIDInfoController: BaseApiController
    {
        protected static UUIDInfoService _UUIDInfoService = new UUIDInfoService();

        /// <summary>
        /// 创建用户uuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<AddUuidInfoResponse> AddUuidInfo(AddUuidInfoRequest request)
        {
            AddUuidInfoResponse res = new AddUuidInfoResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            request.UID = UID;
            res = await _UUIDInfoService.AddUuidInfo(request);

            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUUidInfoResponse> GetUuidInfo(GetUUidInfoRequest request)
        {
            GetUUidInfoResponse res = new GetUUidInfoResponse();
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.APPUUID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.AppType == 0)
            {
                request.AppType = 11;
            }
            res = await _UUIDInfoService.GetUuidInfo(request);

            return res;
        }

    }
}
