package com.jdd.mallcoo.risk.control.mp.web.advice;

import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.validation.ObjectError;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

/**
 * @author zzc
 * 全局异常处理
 */
@RestControllerAdvice
public class ExceptionControllerAdvice {

    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object methodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        logger.error("ValidateErr:" + e.getMessage(), e);
        // 从异常对象中拿到ObjectError对象
        ObjectError objectError = e.getBindingResult().getAllErrors().get(0);
        // 然后提取错误提示信息进行返回
        BizResult<ErrorDataType> bizResult = new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), objectError.getDefaultMessage());
        return new ResultVO<>(bizResult);
    }

    private static String getStackTrace(Exception e) {
        StringBuilder sb = new StringBuilder();
        StackTraceElement[] stackArray = e.getStackTrace();
        for (int i = 0; i < stackArray.length; i++) {
            StackTraceElement element = stackArray[i];
            sb.append(element.toString() + " ");
        }
        return sb.toString();
    }

    @ExceptionHandler(Exception.class)
    public Object errorHandler(Exception ex) {
        logger.error(ex.getMessage(), ex);

        String msg = ex + ",stackTrace:" + getStackTrace(ex);
        if ("product".equals(env.getActiveProfiles()[0])){
            msg = ex.toString();
        }
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(ResultCodeEnum.ERROR.getCode(), msg);
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        logger.error("BizErr:" + ex.getMessage(), ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(ex.getCode(), ex.getMessage());
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }

//    @ExceptionHandler(MyDuplicateKeyException.class)
//    public Object errorHandler(MyDuplicateKeyException ex) {
//        logger.error("DuplicateKeyException", ex);
//        BizResult<ErrorDataType> bizResult = new BizResult<>(BizCodeEnum.SUBMIT_DUPLICATE.getCode(), BizCodeEnum.SUBMIT_DUPLICATE.getDesc());
//        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
//        return resultVO;
//    }
}
