package com.jd.mallcoo.common.core.message.runner;

import com.jd.mallcoo.crm.enums.MessageSendTypeEnum;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;

/**
 * 执行器
 *
 * @author yuanchengman
 * @date 2021-07-26
 */
public interface MessageRunner {
    /**
     * 执行任务
     *
     * @param task 任务
     */
    void run(ApiInvokeTask task);

    MessageSendTypeEnum getSendType();
}
