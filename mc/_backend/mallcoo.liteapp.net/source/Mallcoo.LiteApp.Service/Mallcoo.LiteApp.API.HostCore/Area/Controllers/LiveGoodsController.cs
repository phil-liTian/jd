using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("LiveGoods")]
    public class LiveGoodsController : ApiControllerBase
    {
        private LiveGoodsService _liveGoodsService;


        public LiveGoodsController()
        {
            _liveGoodsService =  new LiveGoodsService();
        }

        [HttpPost]
        [Route("Add")]
        public async Task<APIResponse<AddLiveGoodsModel>> AddLiveGoods(AddLiveGoodsRequest request)
        {
            APIResponse<AddLiveGoodsModel> response = new APIResponse<AddLiveGoodsModel>();
            try
            {
                await _liveGoodsService.GoodsAdd(request);
            }
            catch(Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("ResetAudit")]
        public async Task<APIResponse<ResetAuditModel>> ResetAudit(ResetAuditRequest request)
        {
            APIResponse<ResetAuditModel> response = new APIResponse<ResetAuditModel>();
            try
            {
                await _liveGoodsService.ResetAudit(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }


        [HttpPost]
        [Route("Audit")]
        public async Task<APIResponse<AuditModel>> Audit(AuditRequest request)
        {
            APIResponse<AuditModel> response = new APIResponse<AuditModel>();
            try
            {
                await _liveGoodsService.Audit(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("Delete")]
        public async Task<APIResponse<DeleteModel>> Delete(DeleteRequest request)
        {
            APIResponse<DeleteModel> response = new APIResponse<DeleteModel>();
            try
            {
                await _liveGoodsService.Delete(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }


        [HttpPost]
        [Route("Update")]
        public async Task<APIResponse<UpdateLiveGoodsModel>> UpdateLiveGoods(UpdateLiveGoodsRequest request)
        {
            APIResponse<UpdateLiveGoodsModel> response = new APIResponse<UpdateLiveGoodsModel>();
            try
            {
                await _liveGoodsService.GoodsUpdate(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("AddRoomGoods")]
        public async Task<APIResponse<AddRoomGoodsModel>> AddRoomGoods(AddRoomGoodsRequest request)
        {
            APIResponse<AddRoomGoodsModel> response = new APIResponse<AddRoomGoodsModel>();
            try
            {
                await _liveGoodsService.AddRoomGoods(request);
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("CreateGetGoodsTask")]
        public async Task<APIResponse<CreateGetGoodsTaskModel>> CreateGetGoodsTask(CreateGetGoodsTaskRequest request)
        {
            APIResponse<CreateGetGoodsTaskModel> response = new APIResponse<CreateGetGoodsTaskModel>();
            try
            {
                await _liveGoodsService.CreateGetGoodsTask();
            }
            catch (Exception ex)
            {
                response.Code = ApiReponseCode.Fail;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
