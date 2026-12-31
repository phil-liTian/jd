using Mc.BI.Library.Model;
using Mc.BI.Library.Service;
using Mc.Mall.MP.Repository.Index;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 待处理数据
    /// </summary>
    public class TodoViewBusiness
    {
        private static TodoRepo todoRepo = new TodoRepo();
        private static WaitTodoCountService waitTodoCountService = new WaitTodoCountService();

        /// <summary>
        /// 通过MallID取待处理事项的相关数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<List<TodoItem>> GetTodoItemByMallID(long mallId)
        {
            var todoItemList = new List<TodoItem>();
            var todoList = await todoRepo.GetList(1, 9999);
            TodoItem todoType;
            #region 取数据
            foreach (var todoItem in todoList.Item1)
            {
                todoType = new TodoItem();
                if (todoItem.Code == "1")
                {
                    // 待审核团购退单数量
                    var waitAuditTuan = await waitTodoCountService.GetWaitAuditTuanCount(mallId);
                    if (waitAuditTuan > 0)
                    {
                        todoType.Count = waitAuditTuan;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "2")
                {
                    //获取待审核活动报名数量
                    var promotionSignItem = await waitTodoCountService.GetPromotionSignCount(mallId);
                    if (promotionSignItem.Item1 > 0)
                    {
                        todoType.Count = promotionSignItem.Item1;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString()).Replace("{activityid}", promotionSignItem.Item2.ToString());
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "3")
                {
                    // 待审核拍照积分数量
                    var getWaitApprovePTBonusRequest = await waitTodoCountService.GetWaitAuditPhotographCount(mallId);
                    if (getWaitApprovePTBonusRequest > 0)
                    {
                        todoType.Count = getWaitApprovePTBonusRequest;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "4")
                {
                    //获取新增意见反馈数量
                    var mallQAFastReplyRepoCount = await waitTodoCountService.GetAddOpinionFeedbackCount(mallId);
                    if (mallQAFastReplyRepoCount > 0)
                    {
                        todoType.Count = mallQAFastReplyRepoCount;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "5")
                {
                    //获取新增用户评论数量
                    var commentCount = await waitTodoCountService.GetAddShopCommentCount(mallId);
                    if (commentCount > 0)
                    {
                        todoType.Count = commentCount;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }

                }
                else if (todoItem.Code == "6")
                {
                    //获取新增用户评论数量
                    var ManualRefundCount = await waitTodoCountService.GetWaitManualRefundCount(mallId);
                    if (ManualRefundCount > 0)
                    {
                        todoType.Count = ManualRefundCount;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }

                }
                else if (todoItem.Code == "7")
                {
                    //获取消息模板被封数量
                    var SealTemplateCount = await waitTodoCountService.GetSealTemplateCount(mallId);
                    if (SealTemplateCount > 0)
                    {
                        todoType.Count = SealTemplateCount;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }

                }
                else if (todoItem.Code == "8") {
                    //获取待审核超上限积分数量
                    var WaitApproveBonusLimit = await waitTodoCountService.GetWaitApproveBonusLimitCount(mallId);
                    if (WaitApproveBonusLimit.Item1 > 0)
                    {
                        todoType.Count = WaitApproveBonusLimit.Item1;
                        todoType.Name = todoItem.Name;
                        todoType.Url = WaitApproveBonusLimit.Item2;
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "9")
                {
                    //获取待审核超上限积分数量
                    var GetFailPosTicketBonus = await waitTodoCountService.GetFailPosTicketBonus(mallId);
                    if (GetFailPosTicketBonus > 0)
                    {
                        todoType.Count = GetFailPosTicketBonus;
                        todoType.Name = todoItem.Name;
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString()); ;
                        todoItemList.Add(todoType);
                    }
                }
                else if (todoItem.Code == "10")
                {
                    //获取积分换礼退单审核数量
                    var RefundOrderCount = await Mc.Gift.Client.APIClient.GetInstance.GetTodoItemList(new Gift.ClientApp.Service.ContractModel.BaseMallIDRequest() { MallID = mallId });
                    if (RefundOrderCount != null && RefundOrderCount.Code == 1 && RefundOrderCount.Data != null && RefundOrderCount.Data.AuditingRefundOrderCount > 0)
                    {
                        todoType.Count = RefundOrderCount.Data.AuditingRefundOrderCount;
                        todoType.Name = todoItem.Name;
                        //todoType.Url = RefundOrderCount.Data.RefundOrderListUrl ; 接口中也返回了数据，暂时不用接口中的数据
                        todoType.Url = todoItem.Url.Replace("{mallid}", mallId.ToString());
                        todoItemList.Add(todoType);
                    }
                }
            }
            #endregion 

            return todoItemList;
        }

    }
}
