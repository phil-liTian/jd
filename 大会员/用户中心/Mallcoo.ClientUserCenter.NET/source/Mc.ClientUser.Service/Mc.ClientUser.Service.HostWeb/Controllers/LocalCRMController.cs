using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class LocalCRMController : BaseApiController
    {
        /// <summary>
        /// 本地crm等级变更发送mq
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MallCardUpGradeMQ(MallCardUpGradeMQRequest request)
        {
            var res = await LocalCRMService.MallCardUpGradeMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm会籍项目变更
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MallCardUpHjProjectIdMQ(MallCardUpHjProjectRequest request)
        {
            var res = await LocalCRMService.MallCardUpHjProjectIdMQ(request);
            return res;
        }

        /// <summary>
        /// 发送积分超上线发布订阅事件接口(暂提供给开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SendBonusLimitMQ(SendBonusLimitMQRequest request)
        {
            var res = await LocalCRMService.SendBonusLimitMQ(request);
            return res;
        }
        /// <summary>
        /// 积分变更事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ModifyVipBonusMQ(ModifyVipBonusMQRequest request)
        {
            var res = await LocalCRMService.ModifyVipBonusMQ(request);
            return res;
        }
        /// <summary>
        /// 修改线上用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeOnlineUserMobile(ChangeOnlineUserMobileRequest request)
        {
            var res = await LocalCRMService.ChangeOnlineUserMobile(request);
            return res;
        }
        /// <summary>
        /// 修改线上用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeUserMobileMQ(ChangeUserMobileMQRequest request)
        {
            var res = await LocalCRMService.ChangeUserMobileMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm修改会员状态事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeMallCardStatusMQ(ChangeMallCardStatusMQRequest request)
        {
            var res = await LocalCRMService.ChangeMallCardStatusMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm会员新增事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddMallCardMQ(AddMallCardMQRequest request)
        {
            var res = await LocalCRMService.AddMallCardMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm修改用户状态事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeUserStatusMQ(ChangeUserStatusMQRequest request)
        {
            var res = await LocalCRMService.ChangeUserStatusMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm修改用户资料事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeUserInfoMQ(ChangeUserInfoMQRequet request)
        {
            var res = await LocalCRMService.ChangeUserInfoMQ(request);
            return res;
        }

        /// <summary>
        /// 本地CRM消费积分事件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ConsumeBonusMQ(ConsumeBonusMQRequest request)
        {
            var res = await LocalCRMService.ConsumeBonusMQ(request);
            return res;
        }
        /// <summary>
        /// 本地CRM退货退积分事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ReturnConsumeMQ(ReturnConsumeMQRequest request)
        {
            var res = await LocalCRMService.ReturnConsumeMQ(request);
            return res;
        }
        /// <summary>
        /// 本地CRM消费积分作废事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DiscardConsBonusMQ(DiscardConsBonusMQRequest request)
        {
            var res = await LocalCRMService.DiscardConsBonusMQ(request);
            return res;
        }

        /// <summary>
        /// 本地CRM积分审核事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> BonusVerifyMQ(BonusVerifyMQRequest request)
        {
            var res = await LocalCRMService.BonusVerifyMQ(request);
            return res;
        }

        /// <summary>
        /// 本地crm用户黑白名单变更事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserRiskMQ(UserRiskMQRequest request)
        {
            var res = await LocalCRMService.UserRiskMQ(request);
            return res;

        }

        /// <summary>
        /// 会员卡等级保级成功提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MallCardGradeRetain(MallCardGradeRetainRequest request)
        {
            var res = await LocalCRMService.MallCardGradeRetain(request);
            return res;
        }

    }
}
