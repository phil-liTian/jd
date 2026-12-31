package com.jd.mallcoo.common.core.message.runner;

import com.jd.mallcoo.crm.enums.CodeEnum;
import com.jd.mallcoo.crm.enums.MessageSendTypeEnum;
import com.jd.mallcoo.crm.enums.TaskStatusEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;

/**
 * mq执行器
 *
 * @author yuanchengman
 * @date 2021-07-28
 */
@Component
public class MqMessageRunner extends AbstractMessageRunner {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Autowired
    private MqMessageRunner self;

    @Override
    public void run(ApiInvokeTask task) {
        try {
            logger.info("MqMessageRunner start, task info: " + JsonUtil.serialize(task));

            toRunningStateIfNot(task);

            buildCallable(task);
        } catch (Exception exception) {
            logger.error("MqMessageRunner exception", exception);

            BizResult result = new BizResult(CodeEnum.Error.getCode(), exception.getMessage());
            task.setCallResponse(JsonUtil.serialize(result));
            task.setBizRemark(exception.getMessage());
            task.setTaskStatus(TaskStatusEnum.FAIL.getCode());
        } finally {
            self.removeOrUpdateTask(task);
        }
    }

    @Override
    public MessageSendTypeEnum getSendType() {
        return MessageSendTypeEnum.MQ;
    }

    private void buildCallable(ApiInvokeTask task) {
        task.setInvokeTime(LocalDateTime.now());
        String[] rabbigMqConfigs = task.getRabbitMqConfig().split(",");

        rabbitTemplate.convertAndSend(rabbigMqConfigs[0], rabbigMqConfigs[1], task.getCallRequest());

        task.setCallResponse(JsonUtil.serialize(new BizResult<>()));
        task.setTaskStatus(TaskStatusEnum.Success.getCode());
    }
}
