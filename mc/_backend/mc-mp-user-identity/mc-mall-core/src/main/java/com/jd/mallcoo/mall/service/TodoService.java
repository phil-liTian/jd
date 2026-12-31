package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.client.response.BonusLimitCModel;
import com.jd.mallcoo.mall.dao.TodoDao;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallTodoDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class TodoService {

    @Autowired
    private TodoDao todoDao;


    @Autowired
    private WaitTodoCountService waitTodoCountService;

    public List<MallTodoDTO> getTodoItemByMallId(Long mallId) {
        var todoItemList = new ArrayList<MallTodoDTO>();
        var todoList = todoDao.findListByPage(1, 1, 9999);
        MallTodoDTO todoType;

        // 取数据
        for (var todoItem : todoList) {
            todoType = new MallTodoDTO();

            if ("1".equals(todoItem.getCode())) {
                // 待审核团购退单数量 - 客服+推广
                var waitAuditTuan = waitTodoCountService.getWaitAuditTuanCount(mallId);
                if (waitAuditTuan > 0) {
                    todoType.setCount(waitAuditTuan);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("推广部", "客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("2".equals(todoItem.getCode())) {
                // 获取待审核活动报名数量 - 推广部
                var promotionSignItem = waitTodoCountService.getPromotionSignCount(mallId);
                if (promotionSignItem != null && promotionSignItem.getCount() > 0) {
                    todoType.setCount(promotionSignItem.getCount());
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl()
                        .replace("{mallid}", String.valueOf(mallId))
                        .replace("{activityid}", String.valueOf(promotionSignItem.getActivityId())));
                    todoType.setDeptCodes(java.util.Arrays.asList("推广部", "客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("3".equals(todoItem.getCode())) {
                // 待审核拍照积分数量 - 客服部
                var getWaitApprovePTBonusRequest = waitTodoCountService.getWaitAuditPhotographCount(mallId);
                if (getWaitApprovePTBonusRequest > 0) {
                    todoType.setCount(getWaitApprovePTBonusRequest);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("4".equals(todoItem.getCode())) {
                // 获取新增意见反馈数量 - 客服部
                var mallQAFastReplyRepoCount = waitTodoCountService.getAddOpinionFeedbackCount(mallId);
                if (mallQAFastReplyRepoCount > 0) {
                    todoType.setCount(mallQAFastReplyRepoCount);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("5".equals(todoItem.getCode())) {
                // 获取新增用户评论数量 - 客服部
                var commentCount = waitTodoCountService.getAddShopCommentCount(mallId);
                if (commentCount > 0) {
                    todoType.setCount(commentCount);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("6".equals(todoItem.getCode())) {
                // 待手动退款订单 - 财务部
                var ManualRefundCount = waitTodoCountService.getWaitManualRefundCount(mallId);
                if (ManualRefundCount > 0) {
                    todoType.setCount(ManualRefundCount);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("财务部"));
                    todoItemList.add(todoType);
                }
            } else if ("8".equals(todoItem.getCode())) {
                // crm风控积分待审核 - 客服部
                BonusLimitCModel result = waitTodoCountService.getWaitApproveBonusLimitCount(mallId);
                if (result != null && result.getBonusLimitCount() > 0) {
                    todoType.setCount(result.getBonusLimitCount());
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(result.getRedirectUrl());
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }
            } else if ("9".equals(todoItem.getCode())) {
                // 获取待审核超上限积分数量 - 客服部
                var GetFailPosTicketBonus = waitTodoCountService.getFailPosTicketBonus(mallId);
                if (GetFailPosTicketBonus > 0) {
                    todoType.setCount(GetFailPosTicketBonus);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }
            }
            else if ("10".equals(todoItem.getCode()))
            {
                //获取积分换礼退单审核数量 - 客服+推广
                long giftRefundOrderCount = waitTodoCountService.getGiftRefundOrderCount(mallId);
                if (giftRefundOrderCount > 0) {
                    todoType.setCount(giftRefundOrderCount);
                    todoType.setName(todoItem.getName());
                    todoType.setUrl(todoItem.getUrl().replace("{mallid}", String.valueOf(mallId)));
                    todoType.setDeptCodes(java.util.Arrays.asList("客服部","客服+推广"));
                    todoItemList.add(todoType);
                }

            }
        }

        return todoItemList;
    }
}
