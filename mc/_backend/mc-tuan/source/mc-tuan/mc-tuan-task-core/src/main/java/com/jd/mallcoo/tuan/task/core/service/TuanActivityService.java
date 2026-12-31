package com.jd.mallcoo.tuan.task.core.service;


import com.jd.mallcoo.tuan.common.enums.BuyChanceBusinessType;
import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.task.core.client.MarketingApiClient;
import com.jd.mallcoo.tuan.task.core.client.request.AddQuotaChanceRequest;
import com.jd.mallcoo.tuan.task.core.client.request.RollBackOrderRequest;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.TimeUnit;

@Service
public class TuanActivityService {

    private static final Logger log = LoggerFactory.getLogger(TuanActivityService.class);

    @Autowired
    private MarketingApiClient marketingApiClient;
    @Autowired
    private RedissonClient redissonClient;

    /**
     * 执行增加营销活动用户机会任务
     *
     * @param message 任务运行信息
     * @return 是否成功
     */
    public boolean onAddTuanUserBuyChanceTask(TaskRunInfo message) {
        String orderId = message.getInfoId();
        long activityId = Long.parseLong(message.getContext().get("ActivityId").toString());
        long userId = Long.parseLong(message.getContext().get("UserId").toString());
        long mallId = Long.parseLong(message.getContext().get("MallID").toString());
        int buyChanceCount = Integer.parseInt(message.getContext().get("Count").toString());

        Object businessTypeItem = message.getContext().get("BusinessType");
        String businessCode = message.getContext().get("BusinessCode").toString();

        BuyChanceBusinessType businessType = BuyChanceBusinessType.valueOf(businessTypeItem.toString());

        if (message.isExpire()) {
            log.error("TuanActivityService新增团购购买机会过期, mallId:{}, userId:{}, count:{}, orderId:{},activityId:{}", mallId, userId, buyChanceCount, orderId, activityId);
            return true;
        }

        if (mallId <= 0 || activityId <= 0 || userId <= 0 || buyChanceCount <= 0 || StringUtils.isEmpty(orderId)) {
            return true;
        }

        String resourceId = String.format("UserExtraBuyChance%d_%d", mallId, userId);
        int expire = 100; // 锁过期时间

        RLock lock = redissonClient.getLock(resourceId);

        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }

            // 增加机会
            AddQuotaChanceRequest request = new AddQuotaChanceRequest();
            request.setUserId(userId);
            request.setMallID(mallId);
            request.setActivityId(activityId);
            request.setBusinessType(businessType.getCode());
            request.setBusinessOrderId(orderId);
            request.setCount(buyChanceCount);
            request.setBusinessCode(businessCode);

            var addBuyChanceResponse = marketingApiClient.addUserExtraBuyChance(request);

            // 1是增加成功，3是重复添加
            if (addBuyChanceResponse.code == 1 || addBuyChanceResponse.code == 3) {
                return true;
            } else {
                log.error("TuanActivityService，添加营销活动购买机会异常：mallId:{}, userId:{}, count:{}, orderId:{},activityId:{},{}", mallId, userId, buyChanceCount, orderId, activityId, addBuyChanceResponse.msg);
                return false;
            }
        } catch (Exception ex) {
            log.error("TuanActivityService，添加营销活动购买机会异常：mallId:{}, userId:{}, count:{}, orderId:{},activityId:{},{}", mallId, userId, buyChanceCount, orderId, activityId, ex.getMessage());
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 执行增加营销活动用户机会任务
     * 保证这个任务只是
     *
     * @param message 任务运行信息
     * @return 是否成功
     */
    public boolean onRollbackActivityOrderTask(TaskRunInfo message) {
        String orderId = message.getInfoId();
        long tuanId = Long.parseLong(message.getContext().get("tuanId").toString());
        long userId = Long.parseLong(message.getContext().get("userId").toString());
        long mallId = Long.parseLong(message.getContext().get("mallId").toString());
        boolean isAbnormalOrder = false;

        if (message.getContext().containsKey("abnormalOrder")) {
            isAbnormalOrder = (Boolean) message.getContext().get("abnormalOrder");
        }

        if (message.isExpire()) {
            log.error("TuanActivityService回滚营销活动订单过期, mallId:{}, userId:{}, tuanId:{}, orderId:{}", mallId, userId, tuanId, orderId);
            return true;
        }

        if (mallId <= 0 || tuanId <= 0 || userId <= 0 || StringUtils.isEmpty(orderId)) {
            return true;
        }

        String resourceId = String.format("RollbackActivityOrder_%d_%s", tuanId, orderId);
        int expire = 100; // 锁过期时间
        RLock lock = redissonClient.getLock(resourceId);

        try {
            if (!lock.tryLock(expire, TimeUnit.MILLISECONDS)) {
                return false;
            }

            RollBackOrderRequest request = new RollBackOrderRequest();
            request.setMallId(mallId);
            request.setGoodsId(tuanId);
            request.setBusinessType(1);
            request.setOrderNo(orderId);
            request.setAbnormalOrder(isAbnormalOrder);

            var activityOrderResponse = marketingApiClient.rollBackOrder(request);

            // 不是营销活动
            if (activityOrderResponse.code == 1002) {
                return true;
            }

            if (activityOrderResponse.code == 1 && activityOrderResponse.data != null &&
                    activityOrderResponse.data.isRollbackRes()) {
                return true;
            }

            log.error("TuanActivityService回滚营销活动订单失败, mallId:{}, orderId:{}，失败原因:{}", mallId, orderId,
                    activityOrderResponse.msg);
            return false;
        } catch (Exception e) {
            log.error("", e);
            return false;
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }
}
