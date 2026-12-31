package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.client.clientuser.ClientUserClient;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetWaitApproveBonusRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetWaitApproveBonusLimitRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetFailPosTicketBonusRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.BonusLimitCModel;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.GetFailPosTicketBonusCModel;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.GetWaitApprovePTBonusCModel;
import com.jd.mallcoo.mp.common.client.gift.GiftClient;
import com.jd.mallcoo.mp.common.client.gift.dto.request.BaseMallIDRequest;
import com.jd.mallcoo.mp.common.client.gift.dto.response.TodoItemsModel;
import com.jd.mallcoo.mp.common.client.message.MessageServiceClient;
import com.jd.mallcoo.mp.common.client.message.request.SealTemplateCountRequest;
import com.jd.mallcoo.mp.common.client.paycenter.PayServiceApi;
import com.jd.mallcoo.mp.common.client.paycenter.dto.ApiResponse;
import com.jd.mallcoo.mp.common.client.paycenter.dto.request.ManualRefundOrderRequest;
import com.jd.mallcoo.mp.common.client.paycenter.dto.response.ManualRefundOrderResponse;
import com.jd.mallcoo.mp.common.client.tuan.TuanClient;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.AuditingOrderCountRequest;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.AuditingOrderCountModel;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.GetPromotionSignDTO;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CommentRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallQARepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionSignRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionRepo;

import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.User;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.concurrent.TimeUnit;

/**
 * 待处理事项数量 Business
 * 对应C#中的 Mc.BI.Library.Business.WaitTodoCountBusiness
 *
 * @author mallcoo
 */
@Service
public class WaitTodoCountBusiness {

    private static final String WAIT_AUDIT_TUAN_COUNT_KEY = "WaitAuditTuanCount";
    private static final String WAIT_AUDIT_ACTIVITY_SIGN_COUNT_KEY = "WaitAuditActivitySignCount";
    private static final String WAIT_AUDIT_PHOTOGRAPH_COUNT_KEY = "WaitAuditPhotographCount";
    private static final String ADD_OPINION_FEEDBACK_COUNT_KEY = "AddOpinionFeedbackCount";
    private static final String ADD_SHOP_COMMENT_COUNT_KEY = "AddShopCommentCount";
    private static final String WAIT_MANUAL_REFUND_COUNT_KEY = "WaitManualRefundCount";
    private static final String SEAL_TEMPLATE_COUNT_KEY = "SealTemplateCount";
    private static final String WAIT_APPROVE_BONUS_LIMIT_COUNT_KEY = "WaitApproveBonusLimitCount";
    private static final String WAIT_APPROVE_BONUS_LIMIT_URL_KEY = "WaitApproveBonusLimitUrl";
    private static final String FAIL_POS_TICKET_BONUS_COUNT_KEY = "GetFailPosTicketBonusCount";
    private static final String GIFT_REFUND_ORDER_COUNT_KEY = "GiftRefundOrderCount";

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;

    @Autowired
    private PromotionSignRepo promotionSignRepo;

    @Autowired
    private PromotionRepo promotionRepo;
    @Autowired
    private TuanClient tuanClient;
    @Autowired
    private ClientUserClient clientUserClient;
    @Autowired
    private MessageServiceClient messageServiceClient;
    @Autowired
    private PayServiceApi payServiceApi;
    @Autowired
    private MallQARepo mallQARepo;
    @Autowired
    private CommentRepo commentRepo;
    @Autowired
    private GiftClient giftClient;



    /**
     * 待审核团购退单数量
     *
     * @param mallId 项目ID
     * @return 数量
     */
    public Long getWaitAuditTuanCount(Long mallId) {
        String cacheKey = WAIT_AUDIT_TUAN_COUNT_KEY + mallId;
        Long waitAuditTuanCount = getCacheValue(cacheKey);

        if (waitAuditTuanCount == null || waitAuditTuanCount <= 0) {
            try {
                AuditingOrderCountRequest request = new AuditingOrderCountRequest();
                request.setMallId(mallId);
                ResultVO<AuditingOrderCountModel> result = tuanClient.auditingOrderCount(request);
                if (result != null && result.code == 1 && result.data != null) {
                    waitAuditTuanCount = result.data.getAuditingOrderCount();
                } else {
                    waitAuditTuanCount = 0L;
                }
                setCacheValue(cacheKey, waitAuditTuanCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                waitAuditTuanCount = 0L;
            }
        }

        return waitAuditTuanCount;
    }

    /**
     * 鑾峰彇寰呭鏍告椿鍔ㄦ姤鍚嶆暟閲?
     *
     * @param mallId 鍟嗗満ID
     * @return Tuple<鏁伴噺, 鎬绘暟>
     */
    public GetPromotionSignDTO getPromotionSignCount(Long mallId) {
        String cacheKey = WAIT_AUDIT_ACTIVITY_SIGN_COUNT_KEY + mallId;
        String waitAuditActivitySignCount = getCacheString(cacheKey);

        if (waitAuditActivitySignCount == null || waitAuditActivitySignCount.split("\\|").length != 2) {
            var list = promotionRepo.getPromotionList(mallId);
            if (list == null || list.isEmpty()) {
                return new GetPromotionSignDTO(0L, 0L);
            }

            Tuple<Long, Long> tupleItem = promotionSignRepo.getPromotionSignCount(mallId, list);
            if (tupleItem != null && tupleItem.getFirst() != null && tupleItem.getFirst() > 0) {
                waitAuditActivitySignCount = tupleItem.getFirst() + "|" + tupleItem.getSecond();
                setCacheValue(cacheKey, waitAuditActivitySignCount, 5, TimeUnit.MINUTES);
            } else {
                return new GetPromotionSignDTO(0L, 0L);
            }
        }

        if (waitAuditActivitySignCount != null) {
            String[] arr = waitAuditActivitySignCount.split("\\|");
            if (arr.length == 2) {
                return new GetPromotionSignDTO(Long.parseLong(arr[0]), Long.parseLong(arr[1]));
            }
        }

        return new GetPromotionSignDTO(0L, 0L);
    }

    /**
     * 寰呭鏍告媿鐓хН鍒嗘暟閲?
     *
     * @param mallId 鍟嗗満ID
     * @return 鏁伴噺
     */
    public Long getWaitAuditPhotographCount(Long mallId) {
        String cacheKey = WAIT_AUDIT_PHOTOGRAPH_COUNT_KEY + mallId;
        Long waitAuditPhotographCount = getCacheValue(cacheKey);

        if (waitAuditPhotographCount == null || waitAuditPhotographCount <= 0) {
            try {
                GetWaitApproveBonusRequest request = new GetWaitApproveBonusRequest();
                request.setMallID(mallId);
                ResultVO<GetWaitApprovePTBonusCModel> result = clientUserClient.getWaitApprovePTBonus(request);
                if (result != null && result.code == 1 && result.data != null) {
                    waitAuditPhotographCount = result.data.getCount();
                } else {
                    waitAuditPhotographCount = 0L;
                }
                setCacheValue(cacheKey, waitAuditPhotographCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                waitAuditPhotographCount = 0L;
            }
        }

        return waitAuditPhotographCount;
    }

    /**
     * 鏂板鎰忚鍙嶉鏁伴噺
     *
     * @param mallId 鍟嗗満ID
     * @return 鏁伴噺
     */
    public Long getAddOpinionFeedbackCount(Long mallId) {
        String cacheKey = ADD_OPINION_FEEDBACK_COUNT_KEY + mallId;
        Long count = getCacheValue(cacheKey);
        if (count == null || count <= 0) {
            try {
                count = mallQARepo.getMallQAReplyCount(mallId);
                setCacheValue(cacheKey, count, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                count = 0L;
            }
        }
        return count;
    }

    /**
     * 鑾峰彇鏂板鍟嗘埛璇勮鏁伴噺
     *
     * @param mallId 鍟嗗満ID
     * @return 鏁伴噺
     */
    public Long getAddShopCommentCount(Long mallId) {
        String cacheKey = ADD_SHOP_COMMENT_COUNT_KEY + mallId;
        Long count = getCacheValue(cacheKey);
        if (count == null || count <= 0) {
            try {
                count = commentRepo.countNewShopCommentByMallId(mallId);
                setCacheValue(cacheKey, count, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                count = 0L;
            }
        }
        return count;
    }

    /**
     * 寰呮墜鍔ㄩ??娆捐鍗曟暟閲?
     *
     * @param mallId 鍟嗗満ID
     * @return 鏁伴噺
     */
    public Long getWaitManualRefundCount(Long mallId) {
        String cacheKey = WAIT_MANUAL_REFUND_COUNT_KEY + mallId;
        Long waitManualRefundCount = getCacheValue(cacheKey);

        if (waitManualRefundCount == null || waitManualRefundCount <= 0) {
            try {
                ManualRefundOrderRequest request = new ManualRefundOrderRequest();
                request.setMallId(mallId);
                ApiResponse<ManualRefundOrderResponse> result = payServiceApi.getManualRefundOrder(request);
                if (result != null && result.getCode() == 1 && result.getData() != null) {
                    waitManualRefundCount = result.getData().getManualRefundOrderCount();
                } else {
                    waitManualRefundCount = 0L;
                }
                setCacheValue(cacheKey, waitManualRefundCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                waitManualRefundCount = 0L;
            }
        }

        return waitManualRefundCount;
    }

    /**
     * 妯℃澘娑堟伅琚皝鎻愰啋鏁伴噺
     *
     * @param mallId 鍟嗗満ID
     * @return 鏁伴噺
     */
    public Long getSealTemplateCount(Long mallId) {
        String cacheKey = SEAL_TEMPLATE_COUNT_KEY + mallId;
        Long sealTemplateCount = getCacheValue(cacheKey);

        if (sealTemplateCount == null || sealTemplateCount <= 0) {
            try {
                SealTemplateCountRequest request = new SealTemplateCountRequest();
                request.setMallId(mallId);
                ResultVO<Long> result = messageServiceClient.getSealTemplateCount(request);
                if (result != null && result.code == 1 && result.data != null) {
                    sealTemplateCount = result.data;
                } else {
                    sealTemplateCount = 0L;
                }
                setCacheValue(cacheKey, sealTemplateCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                sealTemplateCount = 0L;
            }
        }

        return sealTemplateCount;
    }

    /**
     * 鑾峰彇寰呭鏍歌秴涓婇檺绉垎鏁伴噺
     *
     * @param mallId 鍟嗗満ID
     * @return Tuple<鏁伴噺, URL>
     */
    public Tuple<Long, String> getWaitApproveBonusLimitCount(Long mallId) {
        String countCacheKey = WAIT_APPROVE_BONUS_LIMIT_COUNT_KEY + mallId;
        String urlCacheKey = WAIT_APPROVE_BONUS_LIMIT_URL_KEY + mallId;

        Long waitApproveBonusLimitCount = getCacheValue(countCacheKey);
        String url = getCacheString(urlCacheKey);

        if (waitApproveBonusLimitCount == null || waitApproveBonusLimitCount <= 0 || url == null || url.isEmpty()) {
            try {
                GetWaitApproveBonusLimitRequest request = new GetWaitApproveBonusLimitRequest();
                request.setMallID(mallId);
                ResultVO<BonusLimitCModel> result = clientUserClient.getWaitApproveBonusLimit(request);
                if (result != null && result.code == 1 && result.data != null
                        && result.data.getBonusLimitSetting() != null && result.data.getBonusLimitSetting() == 1) {
                    waitApproveBonusLimitCount = result.data.getBonusLimitCount() != null ? result.data.getBonusLimitCount() : 0L;
                    url = result.data.getRedirectUrl() != null ? result.data.getRedirectUrl() : "";
                } else {
                    waitApproveBonusLimitCount = 0L;
                    url = "";
                }

                setCacheValue(countCacheKey, waitApproveBonusLimitCount, 5, TimeUnit.MINUTES);
                setCacheValue(urlCacheKey, url, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                waitApproveBonusLimitCount = 0L;
                url = "";
            }
        }

        return new Tuple<>(waitApproveBonusLimitCount, url);
    }

    /**
     * 获取POS小票积分失败数量
     *
     * @param mallId 商场ID
     * @return 数量
     */
    public Long getFailPosTicketBonus(Long mallId) {
        String cacheKey = FAIL_POS_TICKET_BONUS_COUNT_KEY + mallId;
        Long failPosTicketBonusCount = getCacheValue(cacheKey);

        if (failPosTicketBonusCount == null || failPosTicketBonusCount <= 0) {
            try {
                GetFailPosTicketBonusRequest request = new GetFailPosTicketBonusRequest();
                request.setMallID(mallId);
                ResultVO<GetFailPosTicketBonusCModel> result = clientUserClient.getFailPosTicketBonus(request);
                if (result != null && result.code == 1 && result.data != null
                        && result.data.getCount() != null && result.data.getCount() > 0) {
                    failPosTicketBonusCount = result.data.getCount();
                } else {
                    failPosTicketBonusCount = 0L;
                }
                setCacheValue(cacheKey, failPosTicketBonusCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                failPosTicketBonusCount = 0L;
            }
        }

        return failPosTicketBonusCount;
    }

    /**
     * 获取积分换礼退单审核数量
     *
     * @param mallId 商场ID
     * @return 数量
     */
    public long getGiftRefundOrderCount(Long mallId) {
        String cacheKey = GIFT_REFUND_ORDER_COUNT_KEY + mallId;
        Long giftRefundOrderCount = getCacheValue(cacheKey);

        if (giftRefundOrderCount == null || giftRefundOrderCount <= 0) {
            try {
                BaseMallIDRequest request = new BaseMallIDRequest();
                request.setMallID(mallId);
                ResultVO<TodoItemsModel> result = giftClient.getTodoItemList(request);
                if (result != null && result.code == 1 && result.data != null) {
                    giftRefundOrderCount = result.data.getAuditingRefundOrderCount();
                } else {
                    giftRefundOrderCount = 0L;
                }
                setCacheValue(cacheKey, giftRefundOrderCount, 5, TimeUnit.MINUTES);
            } catch (Exception e) {
                giftRefundOrderCount = 0L;
            }
        }

        return giftRefundOrderCount != null ? giftRefundOrderCount : 0L;
    }

    // ==================== 缓存操作工具方法 ====================

    @SuppressWarnings("unchecked")
    private Long getCacheValue(String key) {
        try {
            Object value = redisTemplate.opsForValue().get(key);
            if (value instanceof Number) {
                return ((Number) value).longValue();
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }

    private String getCacheString(String key) {
        try {
            Object value = redisTemplate.opsForValue().get(key);
            return value != null ? value.toString() : null;
        } catch (Exception e) {
            return null;
        }
    }

    private void setCacheValue(String key, Object value, long timeout, TimeUnit unit) {
        try {
            redisTemplate.opsForValue().set(key, value, timeout, unit);
        } catch (Exception e) {
            // 缓存设置失败不影响主流程
        }
    }
}
