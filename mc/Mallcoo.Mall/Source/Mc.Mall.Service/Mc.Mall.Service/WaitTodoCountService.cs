using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Cache.MpIndex;
using Mc.Mall.MP.Repository;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 标准版商场信息处理
    /// </summary>
    public class WaitTodoCountService
    {
        #region 仓储
        private static PromotionSignRepo promotionSignRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>(); }
        }

        private static PromotionRepo promotionRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>(); }
        }

        private static MallQARepo mallQARepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallQARepo>(); }
        }

        private static CommentRepo commentRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CommentRepo>(); }
        }

        private static TodoRepo todoRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<TodoRepo>(); }
        }
        #endregion


        /// <summary>
        /// 根据商场ID获取待处理事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TodoResponse> GetTodo(GetTodoRequest request)
        {
            var todoResponse = new TodoResponse();
            var getTodoResponse = new GetTodoResponse();

            var todoItemList = new List<GetTodo>();
            var todoList = await todoRepo.GetList(1, 9999);
            GetTodo todoType;
            #region 取数据
            foreach (var todoItem in todoList.Item1)
            {
                todoType = new GetTodo();
                if (todoItem.Code == "1")
                {
                    try
                    {
                        // 待审核团购退单数量
                        var WaitAuditTuanCount = await WaitTodoCountCache.Instance.GetAsync("WaitAuditTuanCount" + request.MallID);
                        if (WaitAuditTuanCount <= 0)
                        {
                            var auditingOrderCountRequest = new Tuan.API.ContractModel.Refund.AuditingOrderCountRequest();
                            auditingOrderCountRequest.MallId = request.MallID;
                            var waitAuditTuan = await Mc.Tuan.Service.Client.APIClient.GetInstance.AuditingOrderCount(auditingOrderCountRequest);
                            WaitAuditTuanCount = waitAuditTuan.Data.AuditingOrderCount;
                            await WaitTodoCountCache.Instance.SetAsync("WaitAuditTuanCount" + request.MallID, WaitAuditTuanCount);
                        }
                        if (WaitAuditTuanCount>0) {
                            todoType.Count = WaitAuditTuanCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                            
                        
                        
                    }
                    catch (Exception e) {
                    }
                }
                else if (todoItem.Code == "2")
                {
                    try
                    {
                        //获取待审核活动报名数量
                        long count = 0;
                        long promotionId = 0;
                        var WaitAuditActivitySignCount = await WaitTodoCountCache.Instance.GetStringAsync("WaitAuditActivitySignCount" + request.MallID);
                        if (string.IsNullOrEmpty(WaitAuditActivitySignCount) || WaitAuditActivitySignCount.Split('|').Length != 2)
                        {
                            var list = await promotionRepo.GetPromotionList(request.MallID);
                            if (list != null && list.Count > 0)
                            {
                                var tupleItem = await promotionSignRepo.GetPromotionSignCount(request.MallID, list);
                                count = tupleItem.Item1;
                                promotionId = tupleItem.Item2;
                                if (tupleItem.Item1 > 0) {
                                    WaitAuditActivitySignCount = tupleItem.Item1 + "|" + tupleItem.Item2;
                                    await WaitTodoCountCache.Instance.SetAsync("WaitAuditActivitySignCount" + request.MallID, WaitAuditActivitySignCount);
                                }
                            }
                        }else
                        {
                            var arr = WaitAuditActivitySignCount.Split('|');
                            if (arr.Length == 2) {
                                count= Convert.ToInt64(arr[0]);
                                promotionId= Convert.ToInt64(arr[1]);
                            }

                        }

                        if (count > 0)
                        {
                            todoType.Count = count;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString()).Replace("{activityid}", promotionId.ToString());
                            todoItemList.Add(todoType);
                        }
                    }
                    catch (Exception e) {
                    }
                }
                else if (todoItem.Code == "3")
                {
                    try
                    {
                        // 待审核拍照积分数量
                        var WaitAuditPhotographCount = await WaitTodoCountCache.Instance.GetAsync("WaitAuditPhotographCount" + request.MallID);
                        if (WaitAuditPhotographCount <= 0)
                        {
                            var getWaitApprovePTBonusRequest = new ClientUser.Service.ContractModel.GetWaitApprovePTBonusRequest();
                            getWaitApprovePTBonusRequest.MallID = request.MallID;
                            var photographBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWaitApprovePTBonusAsync(getWaitApprovePTBonusRequest);
                            WaitAuditPhotographCount = photographBonus.Data.Count;
                            await WaitTodoCountCache.Instance.SetAsync("WaitAuditPhotographCount" + request.MallID, WaitAuditPhotographCount);
                        }
                        if (WaitAuditPhotographCount>0) {
                            todoType.Count = WaitAuditPhotographCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e) {
                    }
                }
                else if (todoItem.Code == "4")
                {
                    try
                    {
                        //获取新增意见反馈数量
                        var AddOpinionFeedbackCount = await WaitTodoCountCache.Instance.GetAsync("AddOpinionFeedbackCount" + request.MallID);
                        if (AddOpinionFeedbackCount <= 0)
                        {
                            AddOpinionFeedbackCount = await mallQARepo.GetMallQAReplyCount(request.MallID);
                            await WaitTodoCountCache.Instance.SetAsync("AddOpinionFeedbackCount" + request.MallID, AddOpinionFeedbackCount);
                        }
                        if (AddOpinionFeedbackCount>0) {
                            todoType.Count = AddOpinionFeedbackCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e) {
                    }
                }
                else if (todoItem.Code == "5")
                {
                    try
                    {
                        //获取新增用户评论数量
                        var AddShopCommentCount = await WaitTodoCountCache.Instance.GetAsync("AddShopCommentCount" + request.MallID);
                        if (AddShopCommentCount <= 0)
                        {
                            AddShopCommentCount = await commentRepo.GetCommentCount(request.MallID);
                            await WaitTodoCountCache.Instance.SetAsync("AddShopCommentCount" + request.MallID, AddShopCommentCount);
                        }
                        if (AddShopCommentCount>0) {
                            todoType.Count = AddShopCommentCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e) {
                    }
                }
                else if (todoItem.Code == "6")
                {
                    try
                    {
                        // 待手动退款订单数量
                        var WaitManualRefundCount = await WaitTodoCountCache.Instance.GetAsync("WaitManualRefundCount" + request.MallID);
                        if (WaitManualRefundCount <= 0)
                        {
                            var WaitManualRefund = await Mc.PayCenter.Client.PayService.Instance.GetManualRefundOrderAsync(new ManualRefundOrderRequest { MallId = request.MallID });
                            WaitManualRefundCount = WaitManualRefund.Data.ManualRefundOrderCount;
                            await WaitTodoCountCache.Instance.SetAsync("WaitManualRefundCount" + request.MallID, WaitManualRefundCount);
                        }
                        if (WaitManualRefundCount>0) {
                            todoType.Count = WaitManualRefundCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e)
                    {
                    }
                }
                else if (todoItem.Code == "7")
                {
                    try
                    {
                        // 模板消息被封提醒数量
                        var SealTemplateCount = await WaitTodoCountCache.Instance.GetAsync("SealTemplateCount" + request.MallID);
                        if (SealTemplateCount <= 0)
                        {
                            var result = await Mc.MessageCenter.Client.WechatMessageTemplateService.Instance.GetSealTemplateCount(new Mc.MessageCenter.Protocol.SealTemplateCountRequest()
                            {
                                MallId = request.MallID
                            });
                            SealTemplateCount = result.Data;
                            await WaitTodoCountCache.Instance.SetAsync("SealTemplateCount" + request.MallID, SealTemplateCount);
                        }
                        if (SealTemplateCount>0) {
                            todoType.Count = SealTemplateCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e)
                    {
                    }
                }

                else if (todoItem.Code == "8")
                {
                    try
                    {
                        // 模板消息被封提醒数量
                        var WaitApproveBonusLimitCount = await WaitTodoCountCache.Instance.GetAsync("WaitApproveBonusLimitCount" + request.MallID);
                        var url = await WaitTodoCountCache.Instance.GetStringAsync("WaitApproveBonusLimitUrl" + request.MallID);
                        if (WaitApproveBonusLimitCount <= 0 || url == "")
                        {
                            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWaitApproveBonusLimitAsync(new GetWaitApproveBonusLimitRequest() { MallID = request.MallID });
                            if (result.Code==1 && result.Data.BonusLimitSetting ==1) {
                                WaitApproveBonusLimitCount = result.Data.BonusLimitCount;
                                url = result.Data.RedirectUrl!=null? result.Data.RedirectUrl:"";
                            }
                            await WaitTodoCountCache.Instance.SetAsync("WaitApproveBonusLimitCount" + request.MallID, WaitApproveBonusLimitCount);
                            await WaitTodoCountCache.Instance.SetAsync("WaitApproveBonusLimitUrl" + request.MallID, url==null?"":url);
                        }
                        if (WaitApproveBonusLimitCount>0 && url!="") {
                            todoType.Count = WaitApproveBonusLimitCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = url;
                            todoItemList.Add(todoType);
                        }
                        
                    }
                    catch (Exception e)
                    {
                    }
                }
                else if (todoItem.Code == "9")
                {
                    try
                    {
                        var FailPosTicketBonusCount = await WaitTodoCountCache.Instance.GetAsync("GetFailPosTicketBonusCount" + request.MallID);
                       
                        if (FailPosTicketBonusCount <= 0 )
                        {
                            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetFailPosTicketBonusAsync(new GetFailPosTicketBonusRequest() { MallID = request.MallID });
                            if (result.Code == 1 && result.Data.Count >0)
                            {
                                FailPosTicketBonusCount = result.Data.Count;
                            }
                            await WaitTodoCountCache.Instance.SetAsync("GetFailPosTicketBonusCount" + request.MallID, FailPosTicketBonusCount);

                        }
                        if (FailPosTicketBonusCount > 0)
                        {
                            todoType.Count = FailPosTicketBonusCount;
                            todoType.Name = todoItem.Name;
                            todoType.Url = todoItem.Url.Replace("{mallid}", request.MallID.ToString());
                            todoItemList.Add(todoType);
                        }

                    }
                    catch (Exception e)
                    {
                    }
                }
            }
            #endregion 
            long sumCount = 0;
            foreach (var todoItem in todoItemList) {
                sumCount = sumCount + todoItem.Count;
            }
            getTodoResponse.TodoList = todoItemList;
            getTodoResponse.Count = sumCount;



            todoResponse.Code = 1;
            todoResponse.Message ="成功";
            todoResponse.Data = getTodoResponse;

            return todoResponse;
        }

    }
}
