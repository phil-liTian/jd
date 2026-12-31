package com.jd.mallcoo.common.core.message.runner;

import com.jd.mallcoo.common.core.client.ApiClientProxy;
import com.jd.mallcoo.crm.common.utils.FastJsonUtil;
import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;

import javax.annotation.Resource;
import java.time.LocalDateTime;

/**
 * saas api执行器
 *
 * @author yuanchengman
 * @date 2021-08-05
 */
public class SaasApiMessageRunner extends AbstractApiMessageRunner {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Resource
    private ApiClientProxy apiClientProxy;

    @Autowired
    private SaasApiMessageRunner self;

    @Override
    public void run(ApiInvokeTask task) {
        try {
            logger.info("SaasApiMessageRunner start, task info: " + JsonUtil.serialize(task));

            super.toRunningStateIfNot(task);

            if (isFirstInvoke(task)) {
                super.doWithRetry(() -> runCore(task));
            } else {
                runCore(task);
            }
        } catch (Exception exception) {
            logger.error("SaasApiMessageRunner exception", exception);

            if (StringUtils.isEmpty(task.getCallResponse())) {
                BizResult result = new BizResult(CodeEnum.Error.getCode(), exception.getMessage());
                task.setCallResponse(JsonUtil.serialize(result));
            }

            task.setBizRemark(exception.getMessage());
            task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
        } finally {
            self.removeOrUpdateTask(task);
        }
    }

    private boolean isFirstInvoke(ApiInvokeTask task) {
        return task.getRetryTime().equals(task.getMaxRetryTime());
    }

    private boolean runCore(ApiInvokeTask task) {
        task.setInvokeTime(LocalDateTime.now());
        String responseJson = apiClientProxy.post(task.getApiUrl(), task.getCallRequest());
        task.setCallResponse(responseJson);

        if (StringUtils.isNotBlank(responseJson)) {
            Integer code = FastJsonUtil.eval(responseJson, "$.Code", Integer.class);
            if (code != null && code == 1) {
                task.setTaskStatus(TaskStatusEnum.Success.getCode());
            } else {
                task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
            }
        } else {
            task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
        }

        // 返回为true，代表需要重试。
        return task.getTaskStatus() != TaskStatusEnum.Success.getCode();
    }
}
