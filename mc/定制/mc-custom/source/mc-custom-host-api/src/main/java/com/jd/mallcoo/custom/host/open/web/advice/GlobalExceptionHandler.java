package com.jd.mallcoo.custom.host.open.web.advice;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.exception.BizExceptionEx;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.LinkedList;
import java.util.List;

/**
 * @author mallcoo
 */
@RestControllerAdvice(basePackages = {"com.jd.mallcoo.custom.host.open.web.controller"})
public class GlobalExceptionHandler {
    private static Logger LOGGER = LoggerFactory.getLogger(GlobalExceptionHandler.class);
    @Autowired
    private Environment env;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object methodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        LOGGER.warn("ValidateErr", e);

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

    //@ExceptionHandler(Throwable.class)
    //public Object errorHandler(Throwable ex) {
    //    LOGGER.warn(ex.getMessage(), ex);
    //    String errMsg = StrUtil.isNotEmpty(ex.getMessage()) ? ex.getMessage() : ex.toString();
    //    return new ResultVO<>(new BizResult<>(CodeEnum.FAIL.getCode(), errMsg + ",stackTrace:" + getStackTrace(ex)));
    //}

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        LOGGER.info(ex.getMessage(), ex);
        return new ResultVO<>(new BizResult<>(ex.getCode(), ex.getMessage()));
    }
    @ExceptionHandler(BizExceptionEx.class)
    public Object errorHandler(BizExceptionEx ex) {
        LOGGER.info(ex.getMessage(), ex);
        return new ResultVO<>(new BizResult<>(ex.getCode(), ex.getMessage(),ex.getExtendData()));
    }

    @ExceptionHandler(Throwable.class)
    public Object errorHandler(Throwable ex) {
        LOGGER.warn(ex.getMessage(), ex);

        String msg = ex + ",stackTrace:" + getStackTrace(ex);
        if ("product".equals(env.getActiveProfiles()[0])){
            msg = ex.toString();
        }
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(0, "系统错误");
        return resultVO;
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
