package com.jd.mallcoo.mp.user.pmsn.web.advices;

import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.validation.ObjectError;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

/**
 * @author damon
 * @date 2020-08-13
 */
@RestControllerAdvice
public class ExceptionControllerAdvice {
    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(Exception.class)
    public Object errorHandler(Exception ex) {
        logger.error("SystemErr", ex);
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.ERROR.getCode();

        String msg = ex.getMessage();
        if ("product".equals(env.getActiveProfiles()[0])) {
            msg="系统异常";
        }
        resultVO.msg = msg;
        return resultVO;
    }

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object MethodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        ObjectError objectError = e.getBindingResult().getAllErrors().get(0);
        // 然后提取错误提示信息进行返回
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.ERROR.getCode();
        resultVO.msg = objectError.getDefaultMessage();
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    public Object bizExceptionHandler(BizException e) {
        logger.error("BusinessErr", e.getMessage());
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = e.getCode();
        resultVO.msg = e.getMessage();
        return resultVO;
    }
}
