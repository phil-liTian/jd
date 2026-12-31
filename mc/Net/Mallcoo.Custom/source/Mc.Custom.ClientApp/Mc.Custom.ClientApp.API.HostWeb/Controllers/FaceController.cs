using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Face;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class FaceController : BaseApiController
    {
        /// <summary>
        /// 消息订阅 - 绑定人脸与用户关系事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> MQFaceBinduserFace(MQFaceBinduserFaceRequest request)
        {
            return await FaceService.MQFaceBinduserFace(request);
        }
    }
}
