package com.jd.mallcoo.open.api.web.controllers.aigc;

import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.aigc.GetChatRequest;
import com.jd.mallcoo.open.api.web.service.aigc.AigcChatService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.servlet.mvc.method.annotation.StreamingResponseBody;

import javax.servlet.http.HttpServletRequest;

/**
 * AI控制器
 */
@Slf4j
@RestController
@RequestMapping
@Api(tags = "AI聊天接口")
public class AIController extends BaseController {

    @Autowired
    private AigcChatService aigcChatService;

    /**
     * AI聊天接口
     *
     * @param request HTTP请求
     * @param data    聊天请求数据
     * @return 流式响应
     */
    @PostMapping(value = "/ai", produces = "application/json")
    @ApiOperation(value = "AI聊天", notes = "提供AI聊天流式响应功能")
    @OpenAuthCheck(clientName = "OpenApi")
    public StreamingResponseBody ai(HttpServletRequest request, @RequestBody GetChatRequest data) {

        String url = request.getRequestURI();
        log.info("AI聊天请求: {}", url);

        // 重定向判断
        String isRedirect = "0";
        String redirectHeader = request.getHeader("IsRedirect");
        if (redirectHeader != null) {
            isRedirect = redirectHeader;
        }

        // 获取基础信息
        Object basicInfo = getBasicInfo();
        String traceId = getTraceId();

        // 返回流式响应
        return outputStream -> {
            try {
                callChat(outputStream, data, traceId);
            } catch (Exception e) {
                log.error("AI聊天异常", e);
            }
        };
    }

    /**
     * 转发Chat
     *
     * @param outputStream 输出流
     * @param request      聊天请求
     * @param traceId      追踪ID
     */
    @PostMapping("/chat")
    @ApiOperation(value = "聊天接口", notes = "直接调用聊天服务")
    @OpenAuthCheck(clientName = "OpenApi")
    public void callChat(
            @RequestBody(required = false) java.io.OutputStream outputStream,
            @RequestBody GetChatRequest request,
            @RequestParam(required = false) String traceId) {

        try {
            aigcChatService.chat(outputStream, request, traceId, 0L);
        } catch (Exception e) {
            log.error("调用聊天服务异常", e);
        }
    }
}
