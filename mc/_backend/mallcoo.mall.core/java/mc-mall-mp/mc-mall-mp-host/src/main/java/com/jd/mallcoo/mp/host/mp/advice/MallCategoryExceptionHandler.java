package com.jd.mallcoo.mp.host.mp.advice;

import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.host.mp.controller.MallCategoryController;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.validation.BindException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.method.annotation.MethodArgumentTypeMismatchException;

/**
 * 业态接口的异常响应，保持与正常响应相同的 m/d/e 格式。
 */
@Order(Ordered.HIGHEST_PRECEDENCE)
@RestControllerAdvice(assignableTypes = MallCategoryController.class)
public class MallCategoryExceptionHandler {
    private static final Logger LOGGER = LoggerFactory.getLogger(MallCategoryExceptionHandler.class);

    /** 返回可直接展示的业务校验信息。 */
    @ExceptionHandler(IllegalArgumentException.class)
    public ApiResponse<Void> handleIllegalArgument(IllegalArgumentException ex, HttpServletResponse response) {
        return failure(messageOrDefault(ex.getMessage()), response);
    }

    /** 返回业务异常中的提示信息。 */
    @ExceptionHandler(BizException.class)
    public ApiResponse<Void> handleBizException(BizException ex, HttpServletResponse response) {
        return failure(messageOrDefault(ex.getMessage()), response);
    }

    /** 缺少必填参数时返回可读的提示。 */
    @ExceptionHandler(MissingServletRequestParameterException.class)
    public ApiResponse<Void> handleMissingParameter(MissingServletRequestParameterException ex,
            HttpServletResponse response) {
        return failure("缺少必填参数：" + ex.getParameterName(), response);
    }

    /** 参数类型不符合接口要求时统一返回参数错误。 */
    @ExceptionHandler(MethodArgumentTypeMismatchException.class)
    public ApiResponse<Void> handleTypeMismatch(MethodArgumentTypeMismatchException ex, HttpServletResponse response) {
        return failure("参数格式错误：" + ex.getName(), response);
    }

    /** 分页等对象参数绑定失败时返回出错字段。 */
    @ExceptionHandler(BindException.class)
    public ApiResponse<Void> handleBindException(BindException ex, HttpServletResponse response) {
        return failure(ex.getFieldError() == null ? "请求参数格式错误"
                : "参数格式错误：" + ex.getFieldError().getField(), response);
    }

    /** 请求体无法解析时统一返回参数错误。 */
    @ExceptionHandler(HttpMessageNotReadableException.class)
    public ApiResponse<Void> handleUnreadableBody(HttpMessageNotReadableException ex, HttpServletResponse response) {
        return failure("请求数据格式错误", response);
    }

    /** 记录其他异常，避免向前端暴露异常类名和堆栈。 */
    @ExceptionHandler(Exception.class)
    public ApiResponse<Void> handleException(Exception ex, HttpServletResponse response) {
        LOGGER.error("业态接口处理失败", ex);
        return failure("业态操作失败，请重试", response);
    }

    private ApiResponse<Void> failure(String message, HttpServletResponse response) {
        if (!response.isCommitted()) {
            response.reset();
        }
        return ApiResponse.fail(message);
    }

    private String messageOrDefault(String message) {
        return message == null || message.isBlank() ? "业态操作失败，请重试" : message;
    }
}
