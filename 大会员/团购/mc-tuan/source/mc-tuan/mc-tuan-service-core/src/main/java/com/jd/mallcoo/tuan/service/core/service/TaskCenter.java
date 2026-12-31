package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.tuan.common.mq.MqSendService;
import com.jd.mallcoo.tuan.common.task.*;
import com.jd.mallcoo.tuan.pojo.mongo.TaskEntity;
import jakarta.annotation.PostConstruct;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Service;

import java.util.HashMap;
import java.util.Map;

@Service
public class TaskCenter {
    private final Logger logger = LoggerFactory.getLogger(TaskCenter.class);
    @Autowired
    private MongoTemplate mongoTemplate;
    @Autowired
    private MqSendService mqSendService;

    private final Map<String, TaskRegisterInfo> registerDict = new HashMap<>();

    /**
     * 注册任务配置
     */
    public void register(TaskTimerConfig timerConfig, TaskStorageConfig storageConfig) {
        if (timerConfig == null || storageConfig == null) {
            throw new IllegalArgumentException("timerConfig||storageConfig");
        }
        if (StringUtils.isEmpty(timerConfig.getKey())) {
            throw new IllegalArgumentException("timerConfig.Key");
        }
        if (StringUtils.isEmpty(storageConfig.getKey())) {
            throw new IllegalArgumentException("storageConfig.Key");
        }
        String key = timerConfig.getKey();
        if (!key.equals(storageConfig.getKey())) {
            throw new IllegalArgumentException("timerConfig.Key diff from storageConfig.Key");
        }
        TaskRegisterInfo registerInfo = new TaskRegisterInfo();
        registerInfo.setKey(key);
        registerInfo.setStorageConfig(storageConfig);
        registerInfo.setTimerConfig(timerConfig);
        synchronized (registerDict) {
            registerDict.put(key, registerInfo);
        }
    }

    /**
     * 创建任务
     */
    public boolean createTask(TaskInfo taskInfo) {
        if (taskInfo == null || StringUtils.isEmpty(taskInfo.getKey())) {
            return false;
        }
        if (!registerDict.containsKey(taskInfo.getKey())) {
            return false;
        }
        TaskRegisterInfo registerInfo = registerDict.get(taskInfo.getKey());
        TaskEntity entity = createEntity(taskInfo, registerInfo.getTimerConfig());
        mongoTemplate.insert(entity, taskInfo.getKey());
        TaskRunInfo runInfo = createTaskRunInfo(taskInfo, registerInfo.getTimerConfig());
        return mqSendService.sendToQueue(taskInfo.getKey(), runInfo);
    }

    public TaskEntity createEntity(TaskInfo info, TaskTimerConfig timerConfig) {
        TaskEntity entity = new TaskEntity();
        entity.populate(info, timerConfig);
        entity.setExpireTime(entity.getExpireTime());
        if (entity.getExpireTime() != null && !entity.getRunTime().isBefore(entity.getExpireTime())) {
            return null;
        }
        return entity;
    }

    public TaskRunInfo createTaskRunInfo(TaskInfo info, TaskTimerConfig timerConfig) {
        TaskRunInfo runInfo = new TaskRunInfo();
        runInfo.populate(info, timerConfig);
        return runInfo;
    }

    @PostConstruct
    public void init() {
        // 初始化任务
        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeliveryCouponTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeliveryCouponTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.BatchDeliveryCouponTaskKey)
                        .setRetryInterval(50)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.BatchDeliveryCouponTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.PayCallbackTaskKey)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.PayCallbackTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.UnFreezeCouponTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.UnFreezeCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.FreezeCouponTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.FreezeCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeleteCouponTaskKey)
                        .setRetryInterval(60)
                        .setExpire(3600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeleteCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.SystemRefundTaskKey)
                        .setRetryInterval(1)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.SystemRefundTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackStockTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackStockTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackUserBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackUserBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireOrderTaskKey)
                        .setDelay(60 * 15)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireFlushOrderTaskKey)
                        .setDelay(60 * 3)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireFlushOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponExpiredRefundTaskKey)
                        .setExpire(60 * 60)
                        .setRetryInterval(30)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponExpiredRefundTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.AutomatemarketTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60 * 3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.AutomatemarketTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RefundFreezeCouponTaskKey)
                        .setRetryInterval(3)
                        .setExpire(60 * 3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RefundFreezeCouponTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireFoundGroupTaskKey)
                        .setRetryInterval(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireFoundGroupTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OfferedGroupSucceedTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60 * 15),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OfferedGroupSucceedTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackOfferedNumberTaskKey)
                        .setRetryInterval(5)
                        .setExpire(600)
                        .setDelay(2),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackOfferedNumberTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.EnoughPeopleToFoundGroupTaskKey)
                        .setRetryInterval(10)
                        .setExpire(60 * 60)
                        .setDelay(2),
                new TaskStorageConfig()
                        .setKey(TaskConstant.EnoughPeopleToFoundGroupTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ClosedOrderAtOnceTaskKey)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ClosedOrderAtOnceTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ReturnScoreTaskKey)
                        .setRetryInterval(10)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ReturnScoreTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeductScoreTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(60 * 60),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeductScoreTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OfferedGroupFailTaskKey)
                        .setRetryInterval(2)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OfferedGroupFailTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.GroupResultMessageTaskKey)
                        .setRetryInterval(2)
                        .setExpire(600)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.GroupResultMessageTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ReturnCouponStockTaskKey)
                        .setDelay(20 * 60)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ReturnCouponStockTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackActivityBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackActivityBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.AddUserExtraBuyChanceTaskKey)
                        .setRetryInterval(10)
                        .setExpire(3600)
                        .setDelay(3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.AddUserExtraBuyChanceTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackActivityOrderTaskKey)
                        .setRetryInterval(10)
                        .setExpire(3600)
                        .setDelay(3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackActivityOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponDeliveryStatusTaskKey)
                        .setRetryInterval(5)
                        .setExpire(36000)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponDeliveryStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackCyclicBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackCyclicBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderSendCouponStatusTaskKey)
                        .setRetryInterval(10)
                        .setExpire(36000)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderSendCouponStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareProfitTaskKey)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareProfitTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponAllUseddOrderShareTaskKey)
                        .setRetryInterval(60 * 10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponAllUseddOrderShareTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareRefundHandleTaskKey)
                        .setRetryInterval(3600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareRefundHandleTaskKey)
                        .setIsolated(true)
                        .setDurable(true));
        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeliveryCouponTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeliveryCouponTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.BatchDeliveryCouponTaskKey)
                        .setRetryInterval(50)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.BatchDeliveryCouponTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.PayCallbackTaskKey)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.PayCallbackTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.UnFreezeCouponTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.UnFreezeCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.FreezeCouponTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.FreezeCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeleteCouponTaskKey)
                        .setRetryInterval(60)
                        .setExpire(3600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeleteCouponTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.SystemRefundTaskKey)
                        .setRetryInterval(1)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.SystemRefundTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackStockTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackStockTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackUserBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackUserBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireOrderTaskKey)
                        .setDelay(60 * 15)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireFlushOrderTaskKey)
                        .setDelay(60 * 3)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireFlushOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponExpiredRefundTaskKey)
                        .setExpire(60 * 60)
                        .setRetryInterval(30)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponExpiredRefundTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.AutomatemarketTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60 * 3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.AutomatemarketTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RefundFreezeCouponTaskKey)
                        .setRetryInterval(3)
                        .setExpire(60 * 3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RefundFreezeCouponTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ExpireFoundGroupTaskKey)
                        .setRetryInterval(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ExpireFoundGroupTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OfferedGroupSucceedTaskKey)
                        .setRetryInterval(5)
                        .setExpire(60 * 15),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OfferedGroupSucceedTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackOfferedNumberTaskKey)
                        .setRetryInterval(5)
                        .setExpire(600)
                        .setDelay(2),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackOfferedNumberTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.EnoughPeopleToFoundGroupTaskKey)
                        .setRetryInterval(10)
                        .setExpire(60 * 60)
                        .setDelay(2),
                new TaskStorageConfig()
                        .setKey(TaskConstant.EnoughPeopleToFoundGroupTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ClosedOrderAtOnceTaskKey)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ClosedOrderAtOnceTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ReturnScoreTaskKey)
                        .setRetryInterval(10)
                        .setExpire(60000),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ReturnScoreTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.DeductScoreTaskKey)
                        .setRetryInterval(1)
                        .setDelay(1)
                        .setExpire(60 * 60),
                new TaskStorageConfig()
                        .setKey(TaskConstant.DeductScoreTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OfferedGroupFailTaskKey)
                        .setRetryInterval(2)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OfferedGroupFailTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.GroupResultMessageTaskKey)
                        .setRetryInterval(2)
                        .setExpire(600)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.GroupResultMessageTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.ReturnCouponStockTaskKey)
                        .setDelay(20 * 60)
                        .setRetryInterval(10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.ReturnCouponStockTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackActivityBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackActivityBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.AddUserExtraBuyChanceTaskKey)
                        .setRetryInterval(10)
                        .setExpire(3600)
                        .setDelay(3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.AddUserExtraBuyChanceTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackActivityOrderTaskKey)
                        .setRetryInterval(10)
                        .setExpire(3600)
                        .setDelay(3),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackActivityOrderTaskKey)
                        .setIsolated(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponDeliveryStatusTaskKey)
                        .setRetryInterval(5)
                        .setExpire(36000)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponDeliveryStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.RollbackCyclicBuyCountTaskKey)
                        .setRetryInterval(10)
                        .setExpire(600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.RollbackCyclicBuyCountTaskKey));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderSendCouponStatusTaskKey)
                        .setRetryInterval(10)
                        .setExpire(36000)
                        .setDelay(5),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderSendCouponStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareProfitTaskKey)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareProfitTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.CouponAllUseddOrderShareTaskKey)
                        .setRetryInterval(60 * 10),
                new TaskStorageConfig()
                        .setKey(TaskConstant.CouponAllUseddOrderShareTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey)
                        .setRetryInterval(30),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareDetailCouponStatusTaskKey)
                        .setIsolated(true)
                        .setDurable(true));

        register(new TaskTimerConfig()
                        .setKey(TaskConstant.OrderShareRefundHandleTaskKey)
                        .setRetryInterval(3600),
                new TaskStorageConfig()
                        .setKey(TaskConstant.OrderShareRefundHandleTaskKey)
                        .setIsolated(true)
                        .setDurable(true));
    }
}
