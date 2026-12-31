package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.client.api.*;
import com.jd.mallcoo.mall.client.request.*;
import com.jd.mallcoo.mall.client.response.*;
import com.jd.mallcoo.mall.dao.CommentDao;
import com.jd.mallcoo.mall.dao.MallQADao;
import com.jd.mallcoo.mall.dao.PromotionDao;
import com.jd.mallcoo.mall.dao.PromotionSignDao;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

@Component
public class WaitTodoCountService {

    @Autowired
    private TuanServiceApi tuanServiceApi;

    @Autowired
    private ClientUserServiceApi clientUserServiceApi;

    @Autowired
    private PayServiceApi payServiceApi;

    @Autowired
    private PromotionSignDao promotionSignDao;

    @Autowired
    private PromotionDao promotionDao;

    @Autowired
    private CommentDao commentDao;

    @Autowired
    private MallQADao mallQADao;

    @Autowired
    private GiftServiceApi giftServiceApi;

    private final Map<String, String> cache = new ConcurrentHashMap<>();

    public Long getWaitAuditTuanCount(long mallId) {
        AuditingOrderCountRequest request = new AuditingOrderCountRequest();
        request.setMallId(mallId);
        ResultVO<AuditingOrderCountModel> result = tuanServiceApi.auditingOrderCount(request);
        if (result != null && result.code == 1 && result.data != null) {
            return result.data.getAuditingOrderCount();
        }
        return 0L;
    }

    public GetPromotionSignDTO getPromotionSignCount(long mallId) {

            var list = promotionDao.getPromotionList(mallId);
            if (list == null || list.isEmpty()) {
                return null;
            }
            return promotionSignDao.getPromotionSignCount(mallId, list);
    }

    private boolean isNullOrEmpty(String str) {
        return str == null || str.isEmpty();
    }

    public long getWaitAuditPhotographCount(long mallId) {
        GetWaitApprovePTBonusRequest request = new GetWaitApprovePTBonusRequest();
        request.setMallId(mallId);
        ResultVO<GetWaitApprovePTBonusCModel> result = clientUserServiceApi.getWaitApprovePTBonus(request);
        if (result != null && result.code == 1 && result.data != null) {
            return result.data.getCount();
        }
        return 0L;
    }

    public long getAddOpinionFeedbackCount(long mallId) {
        return mallQADao.countByMallId(mallId);
    }

    public long getAddShopCommentCount(long mallId) {
        return commentDao.countByMallId(mallId);
    }

    public long getWaitManualRefundCount(long mallId) {
        ManualRefundOrderRequest request = new ManualRefundOrderRequest();
        request.setMallId(mallId);
        ApiResponse<ManualRefundOrderResponse> result = payServiceApi.getManualRefundOrder(request);
        if (result != null && result.getCode() == 1 && result.getData() != null) {
            return result.getData().getManualRefundOrderCount();
        }
        return 0L;
    }

    public BonusLimitCModel getWaitApproveBonusLimitCount(long mallId) {
        GetWaitApproveBonusLimitRequest request = new GetWaitApproveBonusLimitRequest();
        request.setMallId(mallId);
        ResultVO<BonusLimitCModel> result = clientUserServiceApi.getWaitApproveBonusLimit(request);
        if (result != null && result.code == 1 && result.data != null) {
            return result.data;
        }
        return null;
    }

    public long getFailPosTicketBonus(long mallId) {
        GetFailPosTicketBonusRequest request = new GetFailPosTicketBonusRequest();
        request.setMallId(mallId);
        ResultVO<GetFailPosTicketBonusCModel> result = clientUserServiceApi.getFailPosTicketBonus(request);
        if (result != null && result.code == 1 && result.data != null) {
            return result.data.getCount();
        }
        return 0L;
    }

    public long getGiftRefundOrderCount(Long mallId) {
        BaseMallIDRequest request = new BaseMallIDRequest();
        request.setMallID(mallId);
        ResultVO<TodoItemsModel> result = giftServiceApi.getTodoItemList(request);
        if (result != null && result.code == 1 && result.data != null) {
            return result.data.getAuditingRefundOrderCount();
        }
        return 0L;
    }
}
