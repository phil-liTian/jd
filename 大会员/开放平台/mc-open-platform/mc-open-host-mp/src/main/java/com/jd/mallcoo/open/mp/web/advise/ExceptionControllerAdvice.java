package com.jd.mallcoo.open.mp.web.advise;


import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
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
 * @author fanweihua3
 * 全局异常处理
 */
@RestControllerAdvice
public class ExceptionControllerAdvice {

    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object MethodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        //ObjectError objectError = e.getBindingResult().getAllErrors().get(0);
        BindingResult result = e.getBindingResult();
        List<String> list = new LinkedList<>();
        result.getFieldErrors().forEach(error -> {
            String field = error.getField();
            //Object value = error.getRejectedValue();
            String msg = error.getDefaultMessage();
            list.add(field + " " + msg);
        });
        // 然后提取错误提示信息进行返回
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(ResultCodeEnum.VALIDATE_FAILED.getCode(), StringUtils.join(list, ","));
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

    @ExceptionHandler(Throwable.class)
    public Object errorHandler(Throwable ex) {
        logger.error(ex.getMessage(), ex);

        String msg = ex + ",stackTrace:" + getStackTrace(ex);
        if ("product".equals(env.getActiveProfiles()[0])) {
            msg = ex.toString();
        }
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(ResultCodeEnum.ERROR.getCode(), msg);
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        logger.error(ex.getMessage(), ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(ex.getCode(), ex.getMessage());
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }

}
