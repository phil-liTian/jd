package com.jd.mallcoo.tuan.task.core.service;

import com.jd.mallcoo.tuan.common.mq.MqSendService;
import com.jd.mallcoo.tuan.common.task.*;
import com.jd.mallcoo.tuan.pojo.mongo.TaskEntity;
import com.jd.mallcoo.tuan.task.core.objmapping.TaskInfoMapping;
import jakarta.annotation.PostConstruct;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.openxml4j.exceptions.InvalidOperationException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.function.Function;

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

    /**
     * 新天地自动化营销，添加至消息队列
     */
    public boolean sendAutomateMarketTaskToQueue(TaskInfo taskInfo) {
        if (taskInfo == null || StringUtils.isEmpty(taskInfo.getKey())) {
            return false;
        }
        if (!registerDict.containsKey(taskInfo.getKey())) {
            return false;
        }
        TaskRegisterInfo registerInfo = registerDict.get(taskInfo.getKey());
        if (taskInfo.getIsUseExchange()){
            return mqSendService.sendMessage(taskInfo.getKey(), taskInfo.getRouteKey(), taskInfo.getContext());
        } else {
            return mqSendService.sendToQueue(taskInfo.getKey(), taskInfo.getContext());
        }
    }

    /**
     * 注册任务运行
     */
    public boolean onTaskRun(String key, Function<TaskRunInfo, Boolean> taskRunner) {
        if (!registerDict.containsKey(key)) {
            throw new InvalidOperationException("请先调用Register方法");
        }
        TaskRegisterInfo regInfo = registerDict.get(key);
        regInfo.setRunner(taskRunner);
        TaskRunInfo runInfo = mqSendService.getFromQueue(key, TaskRunInfo.class);
        if (runInfo != null && runInfo.getRunTime().isBefore(LocalDateTime.now())) {
            //实时任务
            return runTask(runInfo);
        } else {
            //延时任务
            AtomicBoolean success = new AtomicBoolean(false);
            Query query = new Query(Criteria.where("RunTime").lte(LocalDateTime.now()));
            List<TaskEntity> taskEntities = mongoTemplate.find(query, TaskEntity.class, key);
            if (!CollectionUtils.isEmpty(taskEntities)) {
                taskEntities.forEach( task -> {
                    TaskRunInfo dto = TaskInfoMapping.INSTANCE.toDto(task);
                    success.set(runTask(dto));
                });
            }
            return success.get();
        }
    }

    public boolean runTask(TaskRunInfo task) {
        boolean success = false;
        TaskRegisterInfo registerInfo = registerDict.get(task.getKey());
        if (registerInfo.getRunner() != null) {
            try {
                success = registerInfo.getRunner().apply(task);
            } catch (Exception e) {
                Exception exception = e;
                if (task.getErrors() == null) {
                    task.setErrors(new ArrayList<>());
                }
                while (exception.getCause() != null) {
                    exception = (Exception) exception.getCause();
                }
                if (!task.getErrors().contains(exception.getMessage())) {
                    task.getErrors().add(exception.getMessage());
                }
                logger.error(exception.getMessage(), exception);
            }
        }
        if (success || task.getRetryInterval() <= 0 || task.isExpire()) {
            disposeTask(task, registerInfo.getStorageConfig());
        } else {
            retryTask(task, registerInfo.getStorageConfig());
        }
        return success;
    }

    public void disposeTask(TaskRunInfo runInfo, TaskStorageConfig storageConfig) {

//        if (storageConfig.isIsolated()) {
                findOneAndDelete(runInfo.getRunId(), storageConfig.getKey());
//        } else {
//            findOneAndDelete(runInfo.getRunId(), null);
//        }
    }

    public void findOneAndDelete(String id, String collectionName) {
        TaskEntity entity;
        if (StringUtils.isEmpty(collectionName)) {
            entity = mongoTemplate.findAndRemove(Query.query(Criteria.where("RunId").is(id)), TaskEntity.class);
        } else
            entity = mongoTemplate.findAndRemove(Query.query(Criteria.where("RunId").is(id)), TaskEntity.class, collectionName);
        if (entity != null) {
            try {
                mongoTemplate.insert(entity, "TaskEntityHistory");
            } catch (Exception ex) {
                entity.setId(entity.getId() + "01");
                mongoTemplate.insert(entity, "TaskEntityHistory");
            }
        }
    }

    public void retryTask(TaskRunInfo task, TaskStorageConfig storageConfig) {
        if (task.getRetryInterval() <= 0) {
            return;
        }
        task.setRunTime(LocalDateTime.now().plusSeconds(task.getRetryInterval()));
        task.setRetryCount(task.getRetryCount() + 1);
        task.setLocked(false);
        if (TaskConstant.DeliveryCouponTaskKey.equals(task.getKey())) {
            task.setRunTime(LocalDateTime.now().plusSeconds((long) task.getRetryInterval() * task.getRetryCount()));
        }
//        if (storageConfig.isIsolated()) {
             retry(task.getRunId(), task.getRunTime(), task.getErrors(), storageConfig.getKey());
//        } else {
//            retry(task.getRunId(), task.getRunTime(), task.getErrors(), null);
//        }
    }

    public void retry(String id, LocalDateTime runTime, List<String> errors, String collectionName) {
        Update update = new Update();
        update.set("RunTime", runTime)
                .inc("RetryCount", 1)
                .set("Errors", errors)
                .set("Locked", false);
        if (StringUtils.isEmpty(collectionName)) {
            mongoTemplate.updateFirst(Query.query(Criteria.where("RunId").is(id)), update, TaskEntity.class);
        } else {
            mongoTemplate.updateMulti(Query.query(Criteria.where("RunId").is(id)), update, collectionName);
        }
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
