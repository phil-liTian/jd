using Mc.BI.Library.Model;
using Mc.BI.Library.Repository;
using Mc.CacheEntity;
using Mc.Mall.Cache;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Cache.MpIndex;
using Mc.Mall.MP.Repository;
using Mc.PayCenter.Protocol;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.BI.Library.Service
{
    /// <summary>
    /// 待处理事项数量
    /// </summary>
    public class WaitTodoCountService
    {

        private static PromotionSignRepo promotionSignRepo = new PromotionSignRepo();
        private static PromotionRepo promotionRepo = new PromotionRepo();
        private static MallQARepo mallQAReplyRepo = new MallQARepo();
        private static CommentRepo commentRepo = new CommentRepo();

        /// <summary>
        /// 待审核团购退单数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetWaitAuditTuanCount(long? mallId)
        {
            var WaitAuditTuanCount = await WaitTodoCountCache.Instance.GetAsync("WaitAuditTuanCount"+ mallId);
            if (WaitAuditTuanCount <= 0)
            {
                try
                {
                    var auditingOrderCountRequest = new Tuan.API.ContractModel.Refund.AuditingOrderCountRequest();
                    auditingOrderCountRequest.MallId = mallId.Value;
                    var waitAuditTuan = await Mc.Tuan.Service.Client.APIClient.GetInstance.AuditingOrderCount(auditingOrderCountRequest);
                    WaitAuditTuanCount = waitAuditTuan.Data.AuditingOrderCount;
                    await WaitTodoCountCache.Instance.SetAsync("WaitAuditTuanCount" + mallId, WaitAuditTuanCount);
                }
                catch (Exception e) {
                }
            }
            
            return WaitAuditTuanCount;
        }

        /// <summary>
        /// 获取待审核活动报名数量
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long,long>> GetPromotionSignCount(long mallId)
        {
            var WaitAuditActivitySignCount = await WaitTodoCountCache.Instance.GetStringAsync("WaitAuditActivitySignCount"+ mallId);
            if (string.IsNullOrEmpty(WaitAuditActivitySignCount) || WaitAuditActivitySignCount.Split('|').Length!=2)
            {
                var list = await promotionRepo.GetPromotionList(mallId);
                if (list==null||list.Count<1) {
                    return new Tuple<long, long>(0, 0);
                }
                var tupleItem = await promotionSignRepo.GetPromotionSignCount(mallId, list);
                if (tupleItem.Item1 > 0)
                {
                    WaitAuditActivitySignCount = tupleItem.Item1 + "|" + tupleItem.Item2;
                    await WaitTodoCountCache.Instance.SetAsync("WaitAuditActivitySignCount" + mallId, WaitAuditActivitySignCount);
                }
            }
            if (!string.IsNullOrEmpty(WaitAuditActivitySignCount))
            {
                var arr = WaitAuditActivitySignCount.Split('|');
                if (arr.Length == 2)
                {
                    return new Tuple<long, long>(Convert.ToInt64(arr[0]), Convert.ToInt64(arr[1]));
                }
                else
                {
                    return new Tuple<long, long>(0, 0);
                }
            }
            else
            {
                return new Tuple<long, long>(0, 0);
            }
            //if (WaitAuditActivitySignCount <= 0) {
            //    WaitAuditActivitySignCount = await promotionSignRepo.GetPromotionSignCount(mallId);
            //}
            //await WaitTodoCountCache.Instance.SetAsync("WaitAuditActivitySignCount"+ mallId, WaitAuditActivitySignCount);
            //return WaitAuditActivitySignCount;
        }

        /// <summary>
        /// 待审核拍照积分数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetWaitAuditPhotographCount(long? mallId)
        {
            var WaitAuditPhotographCount = await WaitTodoCountCache.Instance.GetAsync("WaitAuditPhotographCount"+ mallId);
            if (WaitAuditPhotographCount <=0)
            {
                try
                {
                    var getWaitApprovePTBonusRequest = new ClientUser.Service.ContractModel.GetWaitApprovePTBonusRequest();
                    getWaitApprovePTBonusRequest.MallID = mallId.Value;
                    var photographBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWaitApprovePTBonusAsync(getWaitApprovePTBonusRequest);
                    WaitAuditPhotographCount = photographBonus.Data.Count;
                    await WaitTodoCountCache.Instance.SetAsync("WaitAuditPhotographCount" + mallId, WaitAuditPhotographCount);
                }
                catch (Exception e) {
                }
            }
           
            return WaitAuditPhotographCount;
        }

        /// <summary>
        /// 新增意见反馈
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetAddOpinionFeedbackCount(long mallId)
        {
            var AddOpinionFeedbackCount = await WaitTodoCountCache.Instance.GetAsync("AddOpinionFeedbackCount"+ mallId);
            if (AddOpinionFeedbackCount <= 0)
            {
                AddOpinionFeedbackCount = await mallQAReplyRepo.GetMallQAReplyCount(mallId);
                await WaitTodoCountCache.Instance.SetAsync("AddOpinionFeedbackCount" + mallId, AddOpinionFeedbackCount);
            }
            
            return AddOpinionFeedbackCount;
        }

        /// <summary>
        /// 获取新增商户评论数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetAddShopCommentCount(long mallId)
        {
            var AddShopCommentCount = await WaitTodoCountCache.Instance.GetAsync("AddShopCommentCount"+ mallId);
            if (AddShopCommentCount <= 0)
            {
                AddShopCommentCount = await commentRepo.GetCommentCount(mallId);
                await WaitTodoCountCache.Instance.SetAsync("AddShopCommentCount" + mallId, AddShopCommentCount);
            }
            
            return AddShopCommentCount;
        }

        /// <summary>
        /// 待手动退款订单数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetWaitManualRefundCount(long? mallId)
        {
            var WaitManualRefundCount = await WaitTodoCountCache.Instance.GetAsync("WaitManualRefundCount" + mallId);
            if (WaitManualRefundCount <= 0)
            {
                try
                {
                    var WaitManualRefund= await Mc.PayCenter.Client.PayService.Instance.GetManualRefundOrderAsync(new ManualRefundOrderRequest {MallId=mallId.Value});
                    WaitManualRefundCount = WaitManualRefund.Data.ManualRefundOrderCount;
                    await WaitTodoCountCache.Instance.SetAsync("WaitManualRefundCount" + mallId, WaitManualRefundCount);
                }
                catch (Exception e)
                {
                }
            }

            return WaitManualRefundCount;
        }

        /// <summary>
        /// 模板消息被封提醒数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<long> GetSealTemplateCount(long? mallId)
        {
            var SealTemplateCount = await WaitTodoCountCache.Instance.GetAsync("SealTemplateCount" + mallId);
            if (SealTemplateCount <= 0)
            {
                try
                {
                    var result = await Mc.MessageCenter.Client.WechatMessageTemplateService.Instance.GetSealTemplateCount(new Mc.MessageCenter.Protocol.SealTemplateCountRequest()
                    {
                        MallId = mallId.Value
                    });
                    SealTemplateCount = result.Data;
                    await WaitTodoCountCache.Instance.SetAsync("SealTemplateCount" + mallId, SealTemplateCount);
                }
                catch (Exception e)
                {
                }
            }

            return SealTemplateCount;
        }

        /// <summary>
        /// 获取待审核超上限积分数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Tuple<long, string>> GetWaitApproveBonusLimitCount(long mallId)
        {
            var WaitApproveBonusLimitCount = await WaitTodoCountCache.Instance.GetAsync("WaitApproveBonusLimitCount" + mallId);
            var url = await WaitTodoCountCache.Instance.GetStringAsync("WaitApproveBonusLimitUrl" + mallId);
            if (WaitApproveBonusLimitCount <= 0 || url=="")
            {
                try
                {
                    var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWaitApproveBonusLimitAsync(new GetWaitApproveBonusLimitRequest() { MallID = mallId });
                    if (result.Code == 1 && result.Data.BonusLimitSetting == 1) {
                        WaitApproveBonusLimitCount = result.Data.BonusLimitCount;
                        url = result.Data.RedirectUrl!=null? result.Data.RedirectUrl:"";
                    }
                    await WaitTodoCountCache.Instance.SetAsync("WaitApproveBonusLimitCount" + mallId, WaitApproveBonusLimitCount);
                    await WaitTodoCountCache.Instance.SetAsync("WaitApproveBonusLimitUrl" + mallId, url == null ? "" : url);
                }
                catch (Exception e)
                {
                }
            }
            return new Tuple<long, string>(WaitApproveBonusLimitCount, url);
        }

        public async Task<long> GetFailPosTicketBonus(long mallId)
        {
            var FailPosTicketBonusCount = await WaitTodoCountCache.Instance.GetAsync("GetFailPosTicketBonusCount" + mallId);
            if (FailPosTicketBonusCount <= 0)
            {
                try
                {
                    var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetFailPosTicketBonusAsync(new GetFailPosTicketBonusRequest() { MallID = mallId });
                    if (result.Code == 1 && result.Data.Count >0)
                    {
                        FailPosTicketBonusCount = result.Data.Count;
                    }
                    await WaitTodoCountCache.Instance.SetAsync("GetFailPosTicketBonusCount" + mallId, FailPosTicketBonusCount);
                }
                catch (Exception e)
                {
                }
            }
            return FailPosTicketBonusCount;
        }

    }


}
