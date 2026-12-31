package com.jd.mallcoo.track.rest.advices;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.apache.logging.log4j.Level;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import javax.servlet.http.HttpServletRequest;
import javax.validation.ConstraintViolationException;

@RestControllerAdvice(basePackages = {"com.jd.mallcoo.track.rest.controllers"})
public class ExceptionControllerAdvice {

    /**
     * 服务器错误消息
     */
    private final static String SERVERERROR = "服务器开小差了，请稍后再试";

    /**
     * 参数验证错误消息
     */
    private final static String ArgumentNotValid = "请求参数异常，请稍后再试";

    /**
     * 日志记录器
     */
    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    /**
     * 构造函数
     */
    public ExceptionControllerAdvice() {

    }

    /**
     * 处理参数验证异常
     * <p>捕获方法参数验证异常、约束违反异常和非法参数异常。</p>
     *
     * @param request HTTP 请求对象
     * @param ex 异常对象
     * @return 统一错误响应对象
     */
    @ExceptionHandler({MethodArgumentNotValidException.class, ConstraintViolationException.class, IllegalArgumentException.class})
    public Object argumentExceptionHandler(HttpServletRequest request, Exception ex) {
        LogException(Level.WARN, ex, request);
        return new ResultVO<>(5000, ArgumentNotValid);
    }

    /**
     * 处理通用异常
     * <p>捕获所有未被特定处理器捕获的异常。</p>
     *
     * @param request HTTP 请求对象
     * @param ex 异常对象
     * @return 统一错误响应对象
     */
    @ExceptionHandler(Exception.class)
    public Object exceptionHandler(HttpServletRequest request, Exception ex) {
        LogException(Level.ERROR, ex, request);
        return new ResultVO<>(5000, SERVERERROR);
    }

    /**
     * 获取异常堆栈信息
     *
     * @param e 异常对象
     * @return 堆栈信息字符串
     */
    private String getStackTrace(Exception e) {
        StringBuilder sb = new StringBuilder();
        StackTraceElement[] stackArray = e.getStackTrace();
        for (StackTraceElement element : stackArray) {
            sb.append(element.toString()).append(" ");
        }
        return sb.toString();
    }

    /**
     * 记录异常日志
     *
     * @param level 日志级别
     * @param ex 异常对象
     * @param request HTTP 请求对象
     */
    private void LogException(Level level, Exception ex, HttpServletRequest request) {
        // 格式化日志消息，包含请求 URI、查询参数、错误信息和堆栈信息
        var logMessage = String.format(
                "requestURI:%s\nqueryString:%s\nerror:%s\n%s",
                request.getRequestURI(),
                request.getQueryString(),
                (StringUtils.isNotBlank(ex.getMessage()) ? ex.getMessage() : ex.toString()),
                getStackTrace(ex)
        );
        if (level == Level.ERROR)
            logger.error(logMessage);
        else
            logger.warn(logMessage);
    }
}
