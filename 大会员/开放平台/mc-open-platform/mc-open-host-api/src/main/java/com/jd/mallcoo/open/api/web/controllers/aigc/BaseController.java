package com.jd.mallcoo.open.api.web.controllers.aigc;

import io.swagger.annotations.Api;
import lombok.extern.slf4j.Slf4j;
import org.springframework.web.bind.annotation.RestController;

/**
 * 基础控制器
 */
@Slf4j
@RestController
@Api(tags = "基础控制器")
public class BaseController {

    /**
     * 获取基础信息
     * 注意：在实际使用中，这个方法应该从请求上下文或过滤器中获取认证信息
     *
     * @return 基础信息对象
     */
    protected Object getBasicInfo() {
        // TODO: 从ThreadLocal或Request Attribute中获取认证信息
        // 这里需要根据实际的认证机制来实现
        return null;
    }

    /**
     * 从请求上下文获取TraceID
     *
     * @return TraceID
     */
    protected String getTraceId() {
        // TODO: 从ThreadLocal或Request Attribute中获取TraceID
        return "";
    }
}
