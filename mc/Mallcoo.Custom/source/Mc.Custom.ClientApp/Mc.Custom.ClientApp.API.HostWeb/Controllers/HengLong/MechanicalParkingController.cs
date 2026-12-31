using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.HengLong;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.HL;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers.HengLong
{
    /// <summary>
    /// 恒隆机械车位 会话系统
    /// </summary>
    public class MechanicalParkingController : BaseApiController
    {
        private MechanicalParkingService parkingService => new MechanicalParkingService();



        #region 恒隆 会话
        /// <summary>
        /// 查询消息列表（未完结，管理员查看）先查询未完结订单，根据订单号，批量查询，所有消息，取最新一条消息，返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<GetQAModel>>> GetQAList(GetQAListRequest request)
        {
            return await parkingService.GetQAList(request);
        }


        /// <summary>
        /// 根据订单 查询会话消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<GetQAModel>>> GetMessageList(GetMessageListRequest request)
        {
            return await parkingService.GetMessageList(request);
        }

        /// <summary>
        /// 发消息 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SendMessage(ParkingSendMessageRequest request)
        {
            return await parkingService.SendMessage(request);
        }

        /// <summary>
        /// 查询手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetAdminPhoneNumber(BaseMallIdRequest request)
        {
            return await parkingService.GetAdminPhoneNumber(request);
        }



        #endregion


    }


}