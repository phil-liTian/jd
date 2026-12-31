package com.jd.mallcoo.open.api.web.advise;


import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.contract.utils.OpenApiResponseBuilder;
import com.jd.mallcoo.open.core.mongo.open.service.ApiLogService;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.LinkedList;
import java.util.List;

/**
 * @author fanweihua3
 * 全局异常处理
 */
@RestControllerAdvice
public class ExceptionControllerAdvice {

    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    @Autowired
    private ApiLogService apiLogService;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object MethodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {

        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        BindingResult result = e.getBindingResult();
        List<String> list = new LinkedList<>();
        result.getFieldErrors().forEach(error -> {
            String field = error.getField();
            String msg = error.getDefaultMessage();
            list.add(field + " " + msg);
        });
        // 然后提取错误提示信息进行返回
        OpenApiResponse response = new OpenApiResponse(BizCodeEnum.PARAMS_ERROR.getCode(), StringUtils.join(list, ","));
        return response;
    }

    @ExceptionHandler(Throwable.class)
    public Object errorHandler(Throwable ex) {

        logger.error(ex.getMessage(), ex);
        OpenApiResponse response = OpenApiResponseBuilder.fail(BizCodeEnum.ERROR);
        return response;
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {

        logger.error(ex.getMessage(), ex);
        OpenApiResponse response = new OpenApiResponse(ex.getCode(), ex.getMessage());
        return response;
    }

}
