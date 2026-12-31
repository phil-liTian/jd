package com.jd.mallcoo.crm.job.core;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.collection.ListUtil;
import com.jd.mallcoo.common.core.message.MessageRunnerContext;
import com.jd.mallcoo.common.core.repository.ApiInvokeLogRepository;
import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeLog;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;

@Service
public class AsyncTaskBiz {
    @Autowired
    private ApiInvokeTaskRepository apiInvokeTaskRepository;

    @Autowired
    private ApiInvokeLogRepository apiInvokeLogRepository;

    @Autowired
    private MessageRunnerContext messageRunnerContext;

    @Autowired
    private AsyncTaskBiz self;

    @Resource(name = "taskExecutor")
    private ExecutorService executor;

    private final Logger logger = LoggerFactory.getLogger(getClass());

    public void runTask(MessageTypeEnum messageTypeEnum) {
        try {
            List<ApiInvokeTask> taskList = apiInvokeTaskRepository.getLastTaskList(messageTypeEnum.getCode(), 1000);
            if (CollUtil.isEmpty(taskList)) {
                return;
            }

            List<List<ApiInvokeTask>> split = ListUtil.split(taskList, taskList.size() / 10 + 1);

            List<Callable<Object>> callables = new ArrayList<>();
            for (List<ApiInvokeTask> tasks : split) {
                Callable<Object> callable = () -> {
                    for (ApiInvokeTask task : tasks) {
                        messageRunnerContext.run(task);
                    }
                    return true;
                };
                callables.add(callable);
            }

            // 等待所有任务执行完成
            executor.invokeAll(callables);
        } catch (Exception exception) {
            logger.error("runTask exception", exception);
        }
    }

    /**
     * 重发失败的事件
     */
    public void resendTask() {
        try {
            List<ApiInvokeLog> logs = null;
            do {
                Long lastId = logs == null ? 0L : CollUtil.getLast(logs).getId();
                logs = apiInvokeLogRepository.getRetryLogList(lastId);
                for (ApiInvokeLog log : logs) {
                    self.resendTaskCore(log);
                }
            } while (CollUtil.isNotEmpty(logs));
        } catch (Exception e) {
            logger.error("resendTask exception", e);
        }
    }

    @Transactional(rollbackFor = Exception.class)
    public void resendTaskCore(ApiInvokeLog log) {
        ApiInvokeTask task = new ApiInvokeTask();
        task.setGroupId(log.getGroupId());
        task.setProjectId(log.getProjectId());
        task.setRetryTime(log.getRetryTime() - 1);
        task.setMaxRetryTime(log.getMaxRetryTime());
        task.setRequestType(log.getRequestType());
        task.setTaskStatus(TaskStatusEnum.READY.getCode());
        task.setApiUrl(log.getCallUrl());
        task.setRabbitMqConfig(log.getRabbitMqConfig());
        task.setInvokeTime(null);
        task.setCallType(log.getInvokeType());
        task.setCallRequest(log.getCallRequest());
        task.setCallResponse(null);
        task.setLastTaskId(log.getTaskId());
        task.setBizRemark("");
        task.setCreater("resend job");
        apiInvokeTaskRepository.save(task);

        log.setIsResend(1);
        apiInvokeLogRepository.updateById(log);
    }

    /**
     * 删除旧的记录
     */
    public void removeOldLogs() {
        try {
            int rows = 0;
            do {
                rows = apiInvokeLogRepository.removeOldLogs();
            } while (rows > 0);
        } catch (Exception e) {
            logger.error("removeOldLogs exception", e);
        }
    }
}
