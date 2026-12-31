package com.jd.mallcoo.common.core.message.runner;

import cn.hutool.core.util.ArrayUtil;
import cn.hutool.core.util.ObjectUtil;
import com.jd.mallcoo.common.core.repository.ApiInvokeLogRepository;
import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeLog;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.interceptor.TransactionAspectSupport;

import java.time.Duration;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-08-05
 */
public abstract class AbstractMessageRunner implements MessageRunner {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    /**
     * 重试的间隔时间，单位：秒。
     */
    private static final Integer[] RETRY_INTERVAL_MINUTE_ARRAY = {12 * 3600, 6 * 3600, 3 * 3600, 1800, 300, 30, 10, 5};

    @Autowired
    protected ApiInvokeTaskRepository apiInvokeTaskRepository;
    @Autowired
    protected ApiInvokeLogRepository apiInvokeLogRepository;

    @Transactional(rollbackFor = Exception.class)
    protected void removeOrUpdateTask(ApiInvokeTask task) {
        try {
            ApiInvokeLog log = getApiInvokeLog(task);
            apiInvokeLogRepository.save(log);
            apiInvokeTaskRepository.removeById(task.getId());
        } catch (Exception exception) {
            logger.error("AbstractMessageRunner removeOrUpdateTask unexpected exception", exception);
            TransactionAspectSupport.currentTransactionStatus().setRollbackOnly();
        }
    }

    protected void toRunningStateIfNot(ApiInvokeTask task) {
        if (task.getTaskStatus().equals(TaskStatusEnum.READY.getCode())) {
            task.setTaskStatus(TaskStatusEnum.RUNNING.getCode());
            if (ObjectUtil.isNotNull(task.getLastTaskId()) && task.getLastTaskId().equals(0L)) {
                task.setLastTaskId(task.getId());
            }
            apiInvokeTaskRepository.updateById(task);
        }
    }

    private ApiInvokeLog getApiInvokeLog(ApiInvokeTask task) {
        ApiInvokeLog log = new ApiInvokeLog();
        log.setGroupId(task.getGroupId());
        log.setProjectId(task.getProjectId());
        log.setTaskId(task.getLastTaskId());
        log.setInvokeType(task.getCallType());
        log.setRequestType(task.getRequestType());
        log.setCallUrl(task.getApiUrl());
        log.setRabbitMqConfig(task.getRabbitMqConfig());
        log.setCallRequest(task.getCallRequest());
        log.setCallResponse(task.getCallResponse());
        log.setStartTime(task.getInvokeTime());
        log.setEndTime(LocalDateTime.now());
        log.setDuration(Duration.between(log.getStartTime(), LocalDateTime.now()).toMillis());
        log.setTaskStatus(task.getTaskStatus());

        // 失败时 设置相关字段，以便定时任务读取后重试
        boolean success = task.getTaskStatus() == TaskStatusEnum.Success.getCode();
        // 因为失败的数据相对较少，所以凡是成功的，或最后一次重试还是失败的，该字段皆赋值为1
        log.setIsResend(success || task.getRetryTime() == 0 ? 1 : 0);
        // retryJob 在写入ApiInvokeTask时，会将retryTime减1
        log.setMaxRetryTime(task.getMaxRetryTime());
        log.setRetryTime(task.getRetryTime());
        if (log.getRetryTime() > 0) {
            Integer[] tempIntervalArray = ArrayUtil.sub(RETRY_INTERVAL_MINUTE_ARRAY, 8 - task.getMaxRetryTime(), 8);
            // retryTime = 8，代表重试8次，与数组索引相差1
            int retryIndex = task.getRetryTime() - 1;
            log.setNextInvokeTime(LocalDateTime.now().plusSeconds(tempIntervalArray[retryIndex]));
        }
        return log;
    }
}
