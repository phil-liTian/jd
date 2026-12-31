package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.client.tuan.dto.response.GetPromotionSignDTO;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.TodoRepo;
import com.jd.mallcoo.mp.mp.contract.response.TodoItem;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.index.Todo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * 待处理数据业务
 * 对应C#: Mc.Mall.MP.Business.TodoViewBusiness
 *
 * @author mallcoo
 */
@Service
public class TodoViewBusiness {

    @Autowired
    private TodoRepo todoRepo;

    @Autowired
    private WaitTodoCountBusiness waitTodoCountBusiness;

    /**
     * 通过MallID取待处理事项的相关数据
     *
     * @param mallId 商场ID
     * @return 待处理事项列表
     */
    public List<TodoItem> getTodoItemByMallId(Long mallId) {
        List<TodoItem> todoItemList = new ArrayList<>();
        List<Todo> todoList = todoRepo.findList(1, 9999);

        for (Todo todo : todoList) {
            TodoItem todoType = new TodoItem();
            String code = todo.getCode();

            switch (code) {
                case "1":
                    // 待审核团购退单数量 - 客服+推广
                    Long waitAuditTuan = waitTodoCountBusiness.getWaitAuditTuanCount(mallId);
                    if (waitAuditTuan != null && waitAuditTuan > 0) {
                        todoType.setCount(waitAuditTuan);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "2":
                    // 获取待审核活动报名数量 - 推广部
                    GetPromotionSignDTO promotionSignItem = waitTodoCountBusiness.getPromotionSignCount(mallId);
                    if (promotionSignItem != null && promotionSignItem.getCount() > 0) {
                        todoType.setCount(promotionSignItem.getCount());
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ?
                            todo.getUrl().replace("{mallid}", String.valueOf(mallId))
                                          .replace("{activityid}", String.valueOf(promotionSignItem.getActivityId())) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "3":
                    // 待审核拍照积分数量 - 客服部
                    Long waitApprovePTBonus = waitTodoCountBusiness.getWaitAuditPhotographCount(mallId);
                    if (waitApprovePTBonus != null && waitApprovePTBonus > 0) {
                        todoType.setCount(waitApprovePTBonus);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "4":
                    // 获取新增意见反馈数量 - 客服部
                    Long mallQAFastReplyRepoCount = waitTodoCountBusiness.getAddOpinionFeedbackCount(mallId);
                    if (mallQAFastReplyRepoCount != null && mallQAFastReplyRepoCount > 0) {
                        todoType.setCount(mallQAFastReplyRepoCount);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "5":
                    // 获取新增用户评论数量 - 客服部
                    Long commentCount = waitTodoCountBusiness.getAddShopCommentCount(mallId);
                    if (commentCount != null && commentCount > 0) {
                        todoType.setCount(commentCount);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "6":
                    // 待手动退款订单数量 - 财务部
                    Long manualRefundCount = waitTodoCountBusiness.getWaitManualRefundCount(mallId);
                    if (manualRefundCount != null && manualRefundCount > 0) {
                        todoType.setCount(manualRefundCount);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "7":
                    // 获取消息模板被封数量 - 推广部
                    Long sealTemplateCount = waitTodoCountBusiness.getSealTemplateCount(mallId);
                    if (sealTemplateCount != null && sealTemplateCount > 0) {
                        todoType.setCount(sealTemplateCount);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "8":
                    // crm风控积分待审核 - 客服部
                    Tuple<Long, String> waitApproveBonusLimit = waitTodoCountBusiness.getWaitApproveBonusLimitCount(mallId);
                    if (waitApproveBonusLimit != null && waitApproveBonusLimit.getFirst() > 0) {
                        todoType.setCount(waitApproveBonusLimit.getFirst());
                        todoType.setName(todo.getName());
                        todoType.setUrl(waitApproveBonusLimit.getSecond() != null ? waitApproveBonusLimit.getSecond() : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "9":
                    // 获取POS小票积分失败数量 - 客服部
                    Long failPosTicketBonus = waitTodoCountBusiness.getFailPosTicketBonus(mallId);
                    if (failPosTicketBonus != null && failPosTicketBonus > 0) {
                        todoType.setCount(failPosTicketBonus);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                case "10":
                    // 获取积分换礼退单审核数量 - 客服+推广
                    long giftRefundOrderCount = waitTodoCountBusiness.getGiftRefundOrderCount(mallId);
                    if (giftRefundOrderCount > 0) {
                        todoType.setCount(giftRefundOrderCount);
                        todoType.setName(todo.getName());
                        todoType.setUrl(todo.getUrl() != null ? todo.getUrl().replace("{mallid}", String.valueOf(mallId)) : "");
                        todoItemList.add(todoType);
                    }
                    break;

                default:
                    // 未知类型，跳过
                    break;
            }
        }

        return todoItemList;
    }
}
