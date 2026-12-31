using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.HostCore.Filters;

namespace ShoppingMall.Service.HostCore.Controllers.ThirdPlatform
{
    /// <summary>
    /// 消息池
    /// </summary>
    [Route("msgPool")]
    [ApiController]
    [OpenApiExceptionFilter]
    public class MsgPoolController : ControllerBase
    {

        /// <summary>
        /// 消息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("query/message")]
        public ResponseModel<List<GetMsgBatchForCQModel>> QueryMessage([FromBody] GetMsgBatchForCQRequest request)
        {

            return CQMessageService.GetInstance.QueryMessage(request);
        }

        /// <summary>
        /// 消息批量删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("message/delete/batch")]
        public async Task<ResponseModel> DeleteMsg([FromBody] DeletMsgBatchForCQRequest request)
        {
            return await CQMessageService.GetInstance.DeletMsg(request);
        }
    }
}
