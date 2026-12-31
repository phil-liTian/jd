package com.jd.mallcoo.open.api.web.client.message;

import com.jd.mallcoo.open.api.web.client.message.request.OpenBatchMessageRequest;
import com.jd.mallcoo.open.api.web.client.message.request.ParkEnterRequest;
import com.jd.mallcoo.open.api.web.client.message.request.SendTemplateMessageRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 消息API客户端封装
 */
@Component
public class MessageApiClient {

    private static final Logger logger = LoggerFactory.getLogger(MessageApiClient.class);

    @Resource
    private MessageApi messageApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    public Void sendTemplateMessage(SendTemplateMessageRequest request) {
        return execute("sendTemplateMessage", () -> messageApi.sendTemplateMessage(request));
    }

    public Void openBatchMessage(OpenBatchMessageRequest request) {
        return execute("openBatchMessage", () -> messageApi.openBatchMessage(request));
    }

    public Void memberChangeGrade(Object request) {
        return execute("memberChangeGrade", () -> messageApi.memberChangeGrade(request));
    }

    public Void memberUpGrade(Object request) {
        return execute("memberUpGrade", () -> messageApi.memberUpGrade(request));
    }

    public Void memberDownGrade(Object request) {
        return execute("memberDownGrade", () -> messageApi.memberDownGrade(request));
    }

    public Void parkEnter(ParkEnterRequest request) {
        return execute("parkEnter", () -> messageApi.parkEnter(request));
    }

    public Void weixinTemplateMessage(Object request) {
        return execute("weixinTemplateMessage", () -> messageApi.weixinTemplateMessage(request));
    }
}