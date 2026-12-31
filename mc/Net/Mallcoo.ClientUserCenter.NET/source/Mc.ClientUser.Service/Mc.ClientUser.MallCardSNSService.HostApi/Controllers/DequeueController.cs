using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.EBService;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MallCardSNSService.HostApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DequeueController : ControllerBase
    {
        [HttpPost]
        public async Task<ResponseModel> Post(JobRequest<MallCardSNSTask> request)
        {
            ResponseModel res = new ResponseModel();
            if (request is null || request.Data is null)
            {
                res.Code = -1;
                res.Message = "Data is null";
                return res;//Json(JobResponse.Bad(request?.Data, "Data is null."));
            }
            if (request.Data.ID <= 0)
            {
                res.Code = -1;
                res.Message = "ID is invalid.";
                return res;
                //return Json(JobResponse.Bad(request?.Data, "ID is invalid."));
            }
            var response = await TSPMallCardSNSTaskService.MallCardSNSBusiness(request.Data);

            res.Code = response.Code;
            res.Message = response.Message;
            return res;
            //return Json(JobResponse.Ok(request.Data, "Success."));
        }
    }
}