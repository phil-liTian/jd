package com.jd.mallcoo.task.advice;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.databind.exc.InvalidFormatException;
import com.jd.mallcoo.common.constant.SymbolConstant;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.EnvironmentEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.validation.BindException;
import org.springframework.validation.BindingResult;
import org.springframework.validation.FieldError;
import org.springframework.web.HttpMediaTypeNotSupportedException;
import org.springframework.web.HttpRequestMethodNotSupportedException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.Comparator;
import java.util.stream.Collectors;

/**
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.task.controller"})
public class GlobalExceptionHandler {
    private static Logger LOGGER = LoggerFactory.getLogger(GlobalExceptionHandler.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object methodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        LOGGER.error("[MethodArgumentNotValidExceptionHandler]", e);

        BindingResult result = e.getBindingResult();

        String errorMsg = result.getFieldErrors().stream()
                .sorted(Comparator.comparing(FieldError::getField).reversed())
                .map(FieldError::getDefaultMessage)
                .distinct()
                .collect(Collectors.joining(SymbolConstant.CHINA_SEMICOLON));

        // 然后提取错误提示信息进行返回
        BizResult<?> bizResult = new BizResult<>(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), errorMsg);
        return new ResultVO<>(bizResult);
    }

    @ExceptionHandler(Throwable.class)
    public Object errorHandler(Throwable ex) {
        LOGGER.error(ex.getMessage(), ex);
        String msg = ex + ",stackTrace:" + getStackTrace(ex);
        if (EnvironmentEnum.PRODUCT.toString().equalsIgnoreCase(env.getActiveProfiles()[0])) {
            msg = ex.toString();
        }
        return new ResultVO<ErrorDataType>(ResultCodeEnum.ERROR.getCode(), msg);
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        LOGGER.error(ex.getMessage(), ex);
        return new ResultVO<>(new BizResult<>(ex.getCode(), ex.getMessage()));
    }

    private static String getStackTrace(Throwable e) {
        StringBuilder sb = new StringBuilder();
        StackTraceElement[] stackArray = e.getStackTrace();
        for (int i = 0; i < stackArray.length; i++) {
            StackTraceElement element = stackArray[i];
            sb.append(element.toString() + " ");
        }
        return sb.toString();
    }

    /**
     * 处理 SpringMVC 请求参数类型错误
     * <p>
     * 例如说，接口上设置了 @RequestBody 实体中 xx 属性类型为 Integer，结果传递 xx 参数类型为 String
     */
    @ExceptionHandler(HttpMessageNotReadableException.class)
    public ResultVO<BizResult<?>> handleJsonParseError(HttpMessageNotReadableException ex) {
        LOGGER.warn("[HttpMessageNotReadableExceptionExceptionHandler]", ex);
        if (ex.getCause() instanceof InvalidFormatException) {
            InvalidFormatException invalidFormatException = (InvalidFormatException) ex.getCause();
            return new ResultVO<>(new BizResult<>(CodeEnum.BAD_REQUEST.getCode(), String.format("请求参数类型错误:%s", invalidFormatException.getValue())));
        }
        if (StrUtil.startWith(ex.getMessage(), "Required request body is missing")) {
            return new ResultVO<>(new BizResult<>(CodeEnum.BAD_REQUEST.getCode(), "请求参数类型错误: request body 缺失"));
        }
        return new ResultVO<>(new BizResult<>(CodeEnum.BAD_REQUEST.getCode(), "请求参数错误"));
    }

    /**
     * 处理 SpringMVC 参数绑定不正确，本质上也是通过 Validator 校验
     */
    @ExceptionHandler(BindException.class)
    public ResultVO<?> bindExceptionHandler(BindException ex) {
        LOGGER.error("[BindExceptionHandler]", ex);
        FieldError fieldError = ex.getFieldError();
        assert fieldError != null; // 断言，避免告警
        return new ResultVO<>(new BizResult<>(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), String.format("请求参数不正确:%s", fieldError.getDefaultMessage())));
    }

    /**
     * 处理 SpringMVC 请求方法不正确
     * <p>
     * 例如说，A 接口的方法为 GET 方式，结果请求方法为 POST 方式，导致不匹配
     */
    @ExceptionHandler(HttpRequestMethodNotSupportedException.class)
    public ResultVO<?> httpRequestMethodNotSupportedExceptionHandler(HttpRequestMethodNotSupportedException ex) {
        LOGGER.error("[httpRequestMethodNotSupportedExceptionHandler]", ex);
        return new ResultVO<>(new BizResult<>(CodeEnum.METHOD_NOT_ALLOWED.getCode(), String.format("请求方法不正确:%s", ex.getMessage())));
    }

    /**
     * 处理 SpringMVC 请求的 Content-Type 不正确
     * <p>
     * 例如说，A 接口的 Content-Type 为 application/json，结果请求的 Content-Type 为 application/octet-stream，导致不匹配
     */
    @ExceptionHandler(HttpMediaTypeNotSupportedException.class)
    public ResultVO<?> httpMediaTypeNotSupportedExceptionHandler(HttpMediaTypeNotSupportedException ex) {
        LOGGER.error("[httpMediaTypeNotSupportedExceptionHandler]", ex);
        return new ResultVO<>(CodeEnum.BAD_REQUEST.getCode(), String.format("请求类型不正确:%s", ex.getMessage()));
    }

}
