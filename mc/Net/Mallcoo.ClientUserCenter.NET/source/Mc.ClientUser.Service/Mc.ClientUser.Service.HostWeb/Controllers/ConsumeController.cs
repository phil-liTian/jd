using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class ConsumeController : BaseApiController
    {
        [HttpPost]
        public async Task<ConsumeBonusCheckResponse> ConsumeBonusCheck(ConsumeBonusCheckResquest request)
        {
            return await ConsumeService.ConsumeBonusCheck(request);
        }

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// code：3002 代表待审核状态，2104：订单已经被其他用户使用
        /// </summary>
        [HttpPost]
        public async Task<GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(GetConsumeHistoryCheckRequest request)
        {
            return await ConsumeService.GetConsumeHistoryCheck(request);
        }

        [HttpPost]
        public async Task<GetConsumeBonusResponse> GetConsumeBonus(GetConsumeBonusRequest request)
        {
            return await ConsumeService.GetConsumeBonus(request);
        }

        #region RegisterPosTicket
        /// <summary>
        /// 拍照积分登记
        /// </summary>
        [HttpPost]
        public async Task<ResponseModel> RegisterPosTicket(RegisterPosTicketRequest request)
        {
            return await ConsumeService.RegisterPosTicket(request);
        }
        #endregion 

        /// <summary>
        /// 获取消费积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeConfigResponse> GetConsumeConfig(GetConsumeConfigRequest request)
        {
            return await ConsumeService.GetConsumeConfig(request);
        }

        /// <summary>
        /// 消费退
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        [HttpPost]
        public async Task<ReturnConsumeResponse> ReturnConsume(ReturnConsumeRequest request)
        {
            return await ConsumeService.ReturnConsume(request);
        }
        /// 批量标记消费积分满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateConBonusResponse> UpdateConBonus(UpdateConBonusRequest request)
        {
            return await ConsumeService.UpdateConBonus(request);
        }

        /// <summary>
        /// 获取消费订单详情以及退货详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeOrderResponse> GetConsumeOrderDetail(GetConsumeOrderRequest request)
        {
            return await ConsumeService.GetConsumeOrderDetail(request);
        }

        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeBonusModelResponse> GetConsumeBonusList(GetConsumeBonusModelRequest request)
        {
            return await ConsumeService.GetConsumeBonusList(request);
        }
        /// <summary>
        /// 获取集团消费积分记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetConsumeBonusModelResponse> GetGroupConsumeBonusList(GetGroupConsumeBonusModelRequest request)
        {
            return await ConsumeService.GetGroupConsumeBonusList(request);
        }
        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ReturnConsumeResponse> ReturnConsumeForOpen(ReturnConsumeForOpenRequest request)
        {
            return await ConsumeService.ReturnConsumeForOpen(request);
        }

        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ReturnConsumeAndDiscardResponse> ReturnConsumeAndDiscard(ReturnConsumeAndDiscardRequest request)
        {
            return await ConsumeService.ReturnConsumeAndDiscard(request);
        }

        /// <summary>
        /// 消费作废接口（仅作废不退货，成都IFS核查定制用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ConsumeDiscard(ConsumeDiscardRequest request)
        {
            return await ConsumeService.ConsumeDiscard(request);
        }

        [HttpPost]
        /// <summary>
        /// 检查消费数据是否参与消费积分或满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConsBonusFullGiftResponse> CheckIsConsBonusOrFullGift(ConsBonusFullGiftRequest request)
        {
            return await ConsumeService.CheckIsConsBonusOrFullGift(request);
        }

        /// <summary>
        /// 消费奖励退(生成退货单据)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        [HttpPost]
        public async Task<ReturnConsumeResponse> ReturnConsumeReward(ReturnConsumeRequest request)
        {
            return await ConsumeService.ReturnConsumeReward(request);
        }

        /// <summary>
        /// 拍照积分登记(暂MP后台调用&&返回Dto对象字段ID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RegisterPosTicketBonusResponse> RegisterPosTicketBonus(RegisterPosTicketBonusRequest request)
        {
            return await ConsumeService.RegisterPosTicketBonus(request);
        }

        /// <summary>
        /// 获取高级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAdvanceConfigResponse> GetAdvanceConfig(GetAdvanceConfigRequest request)
        {
            return await ConsumeService.GetAdvanceConfig(request);
        }

        [HttpPost]
        public async Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(Service.ContractModel.GetConsumeBoostRuleRequest request)
        {
            return await ConsumeService.GetConsumeBoostRule(request);
        }

        [HttpPost]
        public async Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(Service.ContractModel.GetConsumeBoostRuleBatchRequest request)
        {
            return await ConsumeService.GetConsumeBoostRuleBatch(request);
        }

        [HttpPost]
        public async Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(Service.ContractModel.GetShopConsumeBoostRuleRequest request)
        {
            return await ConsumeService.GetShopConsumeBoostRule(request);
        }

    }
}
