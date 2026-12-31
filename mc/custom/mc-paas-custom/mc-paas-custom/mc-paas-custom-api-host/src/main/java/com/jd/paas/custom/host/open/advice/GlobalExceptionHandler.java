package com.jd.paas.custom.host.open.advice;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.common.exception.ResultV0Exception;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import com.jd.paas.custom.common.enums.CodeEnum;
import com.jd.paas.custom.common.enums.EnvironmentEnum;
import com.jd.paas.custom.common.exception.BizException;

import java.util.LinkedList;
import java.util.List;

/**
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = {"com.jd.paas.custom.host.open.controller"})
public class GlobalExceptionHandler {
    private static Logger LOGGER = LoggerFactory.getLogger(GlobalExceptionHandler.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object methodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        LOGGER.error("ValidateErr", e);

        BindingResult result = e.getBindingResult();

        List<String> list = new LinkedList<>();
        result.getFieldErrors().forEach(error -> {
            String field = error.getField();
            Object value = error.getRejectedValue();
            String msg = error.getDefaultMessage();
            list.add(field + " " + msg);
        });

        // 然后提取错误提示信息进行返回
        BizResult bizResult = new BizResult(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), StrUtil.join(",", list));
        return new ResultVO<>(bizResult);
    }

    @ExceptionHandler(Throwable.class)
    public Object errorHandler(Throwable ex) {
        // LOGGER.error(ex.getMessage(), ex);
        String msg = ex + ",stackTrace:" + getStackTrace(ex);
        if (EnvironmentEnum.PRODUCT.toString().equalsIgnoreCase(env.getActiveProfiles()[0])){
            msg = ex.toString();
        }
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(ResultCodeEnum.ERROR.getCode(), msg);
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        // LOGGER.error(ex.getMessage(), ex);
        return new ResultVO<>(new BizResult<>(ex.getCode(), ex.getMessage()));
    }

    @ExceptionHandler(ResultV0Exception.class)
    public Object errorResultV0Handler(ResultV0Exception ex) {
        return new ResultVO<>(ex.getCode(),ex.getMessage());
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
}
