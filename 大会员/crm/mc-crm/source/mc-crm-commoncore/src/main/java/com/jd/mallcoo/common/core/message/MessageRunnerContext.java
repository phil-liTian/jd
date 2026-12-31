package com.jd.mallcoo.common.core.message;

import com.jd.mallcoo.common.core.message.runner.MessageRunner;
import com.jd.mallcoo.crm.enums.CommonEnum;
import com.jd.mallcoo.crm.enums.MessageSendTypeEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-07-26
 */
@Component
public class MessageRunnerContext {
    @Autowired
    private List<MessageRunner> runners;

    /**
     * 执行任务
     *
     * @param task 任务
     */
    public void run(ApiInvokeTask task) {
        getRunner(task.getCallType()).run(task);
    }

    /**
     * 获取消息发送器
     *
     * @param sendType 发送类型
     * @return
     */
    private MessageRunner getRunner(int sendType) {
        MessageSendTypeEnum sendTypeEnum;
        try {
            sendTypeEnum = CommonEnum.getEnum(sendType, MessageSendTypeEnum.class);
        } catch (Exception e) {
            throw new RuntimeException("message sendtype cannot convert to MessageSendTypeEnum.");
        }

        return this.getRunner(sendTypeEnum);
    }

    /**
     * 获取消息发送器
     *
     * @return
     */
    private MessageRunner getRunner(MessageSendTypeEnum sendTypeEnum) {
        for (MessageRunner runner : runners) {
            if (runner.getSendType().equals(sendTypeEnum)) {
                return runner;
            }
        }

        throw new RuntimeException("message runner was not found in beans.");
    }
}
