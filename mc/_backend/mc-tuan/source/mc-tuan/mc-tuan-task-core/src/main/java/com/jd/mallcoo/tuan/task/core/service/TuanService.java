package com.jd.mallcoo.tuan.task.core.service;

import com.jd.mallcoo.tuan.common.enums.BuyLimitType;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.OrderStatus;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import com.jd.mallcoo.tuan.pojo.mongo.GroupItem;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.task.core.client.dto.PutInCouponEntity;
import com.jd.mallcoo.tuan.task.core.client.dto.PutInEntity;
import com.jd.mallcoo.tuan.task.core.client.request.PutInCouponsParam;
import com.jd.mallcoo.tuan.task.core.repository.mongo.*;
import com.jd.mallcoo.tuan.task.core.repository.redis.UserBuyCountRepository;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;

@Service
public class TuanService {

    private final static Logger log = LoggerFactory.getLogger(TuanService.class);

    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private UserBuyCountRepository userBuyCountRepository;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private GoodsInfoRepository goodsInfoRepository;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private GroupFoundRepository groupFoundRepository;
    @Autowired
    private GroupItemRepository groupItemRepository;
    @Autowired
    private TuanMarketRecordRepository tuanMarketRecordRep;

    /**
     * 运行返还券库存任务
     * @param message 任务运行信息
     * @return 是否成功
     */
    public boolean onReturnCouponStock(TaskRunInfo message) {
        if (message.isExpire()) {
            return true;
        }
        long tuanId = Long.parseLong(message.getInfoId());

        long mallId = Long.parseLong(message.getContext().get("MallID").toString());

        // 获取团购
        TuanOffer tuan = tuanRepository.getTuan(mallId, tuanId);
        if (tuan == null) {
            return true;
        }

        // 获取商品信息
        List<GoodsInfo> goodInfos = goodsInfoRepository.getGoodsInfo(tuanId);
        if (goodInfos == null) {
            return true;
        }

        // 返还券库存
        PutInCouponsParam param = new PutInCouponsParam();
        param.setMallID(tuan.getMallId());
        param.setUserID(tuan.getUpdateId());
        param.setUserName(tuan.getUpdator());
        param.setDeletePutInCoupon(getPutInCouponEntityList(tuan, goodInfos, tuan.getStock()));

        Map<String, PutInEntity> res = coupon2Service.initPutInV2(param);
        return res != null;
    }

    public ResponseModel<Void> increTuanSaled(Long tuanId, Integer saled) {
        try {
            tuanRepository.increSaled(tuanId, saled);
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("increTuanSaled error", ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        }
    }

    public ResponseModel<Integer> rollbackStock(long tuanId, int stock, String orderId) {
        String bizId = String.format("tuan_rollbackstock_%d_%s", tuanId, orderId);
        RLock bizIdLock = redissonClient.getLock(bizId);
        try {
            //未取到锁，返回待下一次执行
            if (!bizIdLock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }
            String resId = String.format("tuan_rollbackstock_resId_%d_%s", tuanId, orderId);
            RLock resIdLock = redissonClient.getLock(resId);
            try {
                if (!resIdLock.tryLock(1800, TimeUnit.MILLISECONDS)) {
                    return new ResponseModel<>(CodeEnum.ResourceBusy);
                }
                tuanRepository.increStock(tuanId, stock);
            } finally {
                if (resIdLock.isHeldByCurrentThread()) {
                    resIdLock.unlock();
                }
            }
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("RollbackStockAsync exception, tuanId:{}, orderId:{}, {}", tuanId, orderId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (bizIdLock.isHeldByCurrentThread()) {
                bizIdLock.unlock();
            }
        }
    }

    public ResponseModel<Integer> rollbackUserBuyLimit(long tuanId, long userId, int count, String orderId) {
        String bizId = String.format("tuan_rollbackuserbuycount_%d_%s_%d", tuanId, orderId, userId);
        RLock bizIdLock = redissonClient.getLock(bizId);
        try {
            //未取到锁，返回待下一次执行
            if (!bizIdLock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }

            String resId = String.format("tuan_rollbackuserbuycount_resId_%d_%s_%d", tuanId, orderId, userId);
            RLock resIdLock = redissonClient.getLock(resId);
            try {
                if (!bizIdLock.tryLock(1800, TimeUnit.MILLISECONDS)) {
                    return new ResponseModel<>(CodeEnum.ResourceBusy);
                }
                userBuyCountRepository.decreBuyCount(tuanId, userId, count);
            } finally {
                if (resIdLock.isHeldByCurrentThread()) {
                    resIdLock.unlock();
                }
            }
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("RollbackUserBuyLimitAsync exception, tuanId:{}, userId:{}, count:{}, orderId:{} {}", tuanId, userId, count, orderId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (bizIdLock.isHeldByCurrentThread()) {
                bizIdLock.unlock();
            }
        }
    }

    /**
     * 回滚团购周期性用户购买数量
     */
    public ResponseModel<Integer> rollbackTuanCyclicUserBuyLimit(long tuanId, long userId, int count, String orderId, BuyLimitType buyLimitType, LocalDateTime createTime) {
        String bizId = String.format("tuan_rollbackcyclicuserbuycount_%d_%s_%d", tuanId, orderId, userId);
        RLock bizIdLock = redissonClient.getLock(bizId);
        try {
            //未取到锁，返回待下一次执行
            if (!bizIdLock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }

            String resId = String.format("tuan_rollbackcyclicuserbuycount_resId_%d_%s_%d", tuanId, orderId, userId);
            RLock resIdLock = redissonClient.getLock(resId);
            try {
                if (!bizIdLock.tryLock(1800, TimeUnit.MILLISECONDS)) {
                    return new ResponseModel<>(CodeEnum.ResourceBusy);
                }
                userBuyCountRepository.decreTuanBuyCount(tuanId, userId, count, buyLimitType, createTime);
            } finally {
                if (resIdLock.isHeldByCurrentThread()) {
                    resIdLock.unlock();
                }
            }
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("RollbackCyclicUserBuyLimitAsync exception, tuanId:{}, userId:{}, count:{}, orderId:{} {}", tuanId, userId, count, orderId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (bizIdLock.isHeldByCurrentThread()) {
                bizIdLock.unlock();
            }
        }
    }

    /**
     * 拼团回滚参团人数
     */
    public ResponseModel<Integer> addSaledNumber(long tuanId, String orderId, int saledNumber) {
        String resourceId = String.format("tuan_AddSaledNumberSync_%d_%s", tuanId, orderId);
        int lockExpire = 200;

        RLock lock = redissonClient.getLock(resourceId);
        try {
            //未取到锁，返回待下一次执行
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }
            tuanRepository.increSaled(tuanId, saledNumber);
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("tuan_rollbackofferedNumber exception, tuanId:{}, orderId:{}, {}", tuanId, orderId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 回滚营销活动订单
     *
     * @param isAbnormalOrder 异常订单，如果是下单过程中取消，不希望参与营销活动团购订单数量显示，请传true
     */
    public void createRollbackActivityOrder(long tuanId, long userId, long mallId, String orderId, boolean isAbnormalOrder) {
        Map<String, Object> context = new HashMap<>();
        context.put("mallId", mallId);
        context.put("tuanId", tuanId);
        context.put("userId", userId);
        context.put("abnormalOrder", isAbnormalOrder);

        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackActivityOrderTaskKey);
        taskInfo.setId(orderId);
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    private List<PutInCouponEntity> getPutInCouponEntityList(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Integer stock) {
        List<PutInCouponEntity> putinCouponList = new ArrayList<>();

        goodsInfoList.forEach(gi -> {
            PutInCouponEntity entity = new PutInCouponEntity();
            entity.setCardVoucherRuleId(gi.getCvrId());
            entity.setPutInChannelId(4);
            entity.setStoreCount(stock != 0 ? stock : tuan.getStock());
            entity.setThirdPartyId(tuan.getId());
            entity.setThirdPartyName(tuan.getName());
            entity.setThirdPartyItemId(gi.getId());
            entity.setType(gi.getCardVoucherTypeId());
            entity.setEpMaxGet(tuan.getBuyLimit());
            entity.setId(gi.getCouponPutId());
            entity.setEdMaxGetInfinite(true);
            entity.setEpMaxGetInfinite(true);
            putinCouponList.add(entity);
        });

        return putinCouponList;
    }

    public void createRollbackUserBuyLimitTask(long tuanId, long userId, int count, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackUserBuyCountTaskKey);
        taskInfo.setId(orderId);

        Map<String, Object> context = new HashMap<>();
        context.put("userId", userId);
        context.put("tuanId", tuanId);
        context.put("count", count);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    public void createRollbackCyclicUserBuyLimitTask(long tuanId, long userId, int count, String orderId, OrderStatus expectedStatus, BuyLimitType buyLimitType) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackCyclicBuyCountTaskKey);
        taskInfo.setId(orderId);

        Map<String, Object> context = new HashMap<>();
        context.put("userId", userId);
        context.put("tuanId", tuanId);
        context.put("count", count);
        context.put("expStatus", expectedStatus.getCode());
        context.put("buyLimitType", buyLimitType.getCode());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    /**
     * 创建回滚库存任务
     * @param tuanId 团ID
     * @param stock 库存数量
     * @param orderId 订单ID
     * @param expectedStatus 预期状态
     */
    public void createRollbackStockTask(Long tuanId, Integer stock, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackStockTaskKey);
        taskInfo.setId(orderId);

        Hashtable<String, Object> context = new Hashtable<>();
        context.put("stock", stock);
        context.put("tuanId", tuanId);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    /**
     * 回滚参团人数任务
     * @param groupId 组ID
     * @param orderId 订单ID
     * @param expectedStatus 预期状态
     */
    public void createRollbackOfferedNumberTask(Long groupId, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackOfferedNumberTaskKey);
        taskInfo.setId(orderId);

        Hashtable<String, Object> context = new Hashtable<>();
        context.put("groupId", groupId);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    /**
     * 添加参团失败任务
     * @param groupId 组ID
     * @param tuanId 团ID
     * @param orderId 订单ID
     * @param mallId 商场ID
     */
    public void createOfferedGroupFailedTask(Long groupId, Long tuanId, String orderId, Long mallId) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.OfferedGroupFailTaskKey);
        taskInfo.setId(orderId);

        Hashtable<String, Object> context = new Hashtable<>();
        context.put("groupId", groupId);
        context.put("tuanId", tuanId);
        context.put("mallId", mallId);
        context.put("offeredFailedTime", LocalDateTime.now().toString());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    public void updateOpenGroupInfo(GroupFound group) {
        groupFoundRepository.updateOpenGroupInfo(group);

    }

    public void updateOfferedGroupInfo(GroupItem groupItem) {
        groupItemRepository.updateOfferedGroupInfo(groupItem);
    }

    /**
     * 拼团回滚参团人数
     * @param groupId 团ID
     * @param orderId 订单ID
     * @return 响应结果
     */
    public ResponseModel<Void> rollbackOfferedNumber(Long groupId, String orderId) {
        String resourceId = String.format("tuan_rollbackofferedNumber_%d", groupId);
        int lockExpire = 200;

        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }
            groupFoundRepository.deductOfferedNumber(groupId);
            return new ResponseModel<>();
        } catch (Exception ex) {
            log.error("tuan_rollbackofferedNumber exception, groupId:{}, orderId:{}, {}", groupId, orderId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 参团失败处理
     * @param groupItem 团购项目信息
     * @return 响应结果
     */
    public ResponseModel<Void> disposeOfferedGroupFailedResult(GroupItem groupItem) {
        String bizId = String.format("tuan_offeredgroupfail%s_%s", groupItem.getOrderId(), groupItem.getId());
        RLock bizlock = redissonClient.getLock(bizId);
        try {
            if (!bizlock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }
            String resId = String.format("tuan_offeredgroupfail_resId_%s_%s", groupItem.getOrderId(), groupItem.getId());
            RLock resLock = redissonClient.getLock(resId);
            try {
                if (!resLock.tryLock(1800, TimeUnit.MILLISECONDS)) {
                    return new ResponseModel<>(CodeEnum.ResourceBusy);
                }
                groupItemRepository.updateOfferedGroupFailedResult(groupItem);
                //_idempotentChecker.Set(bizId, null, 1800);
                return new ResponseModel<>();
            } finally {
                if (resLock.isHeldByCurrentThread()) {
                    resLock.unlock();
                }
            }
        } catch (Exception e) {
            log.error("DisposeOfferedGroupFailedResult exception, orderId:{}, groupItemId:{}, {}", groupItem.getOrderId(), groupItem.getId(), e);
            return new ResponseModel<>(CodeEnum.FAIL);
        } finally {
            if (bizlock.isHeldByCurrentThread()) {
                bizlock.unlock();
            }
        }
    }

    /**
     * 回滚营销活动用户购买数
     * @param tuanId 团ID
     * @param userId 用户ID
     * @param count 数量
     * @param orderId 订单ID
     * @param activityId 活动ID
     * @return 响应结果
     */
    public ResponseModel<Void> rollbackActivityUserBuyCount(Long tuanId, Long userId, Integer count, String orderId, Long activityId) {
        String bizId = String.format("tuan_rollbackactivitybuycount_%d_%s_%d_%d", tuanId, orderId, userId, activityId);
        RLock bizlock = redissonClient.getLock(bizId);
        try {
            if (!bizlock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return new ResponseModel<>(CodeEnum.ResourceBusy);
            }

            String resId = String.format("tuan_rollbackactivitybuycount_resId_%d_%s_%d_%d", tuanId, orderId, userId, activityId);
            RLock resLock = redissonClient.getLock(resId);
            try {
                if (!resLock.tryLock(1800, TimeUnit.MILLISECONDS)) {
                    return new ResponseModel<>(CodeEnum.ResourceBusy);
                }
                tuanMarketRecordRep.decreRecordTuanBuyCount(userId, tuanId, count, activityId);
                return new ResponseModel<>();
            } finally {
                if (resLock.isHeldByCurrentThread()) {
                    resLock.unlock();
                }
            }
        } catch (Exception ex) {
            log.error("tuan_rollbackactivitybuycount_ exception, tuanId:{}, userId:{}, count:{}, orderId:{},activityId:{},{}", tuanId, userId, count, orderId, activityId, ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        }
    }
}
