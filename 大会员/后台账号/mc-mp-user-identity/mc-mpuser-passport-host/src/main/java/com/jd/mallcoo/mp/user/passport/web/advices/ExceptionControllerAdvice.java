package com.jd.mallcoo.mp.user.passport.web.advices;

import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.http.HttpStatus;
import org.springframework.validation.BindException;
import org.springframework.validation.ObjectError;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ControllerAdvice;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.ResponseBody;
import org.springframework.web.bind.annotation.ResponseStatus;

import javax.validation.ConstraintViolationException;

@ControllerAdvice
public class ExceptionControllerAdvice {
    private static final Logger logger = LoggerFactory.getLogger(ExceptionControllerAdvice.class);

    @Autowired
    private Environment env;

    @ExceptionHandler(Exception.class)
    @ResponseBody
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
    @ResponseBody
    public Object MethodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        ObjectError objectError = e.getBindingResult().getAllErrors().get(0);
        // 然后提取错误提示信息进行返回
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.VALIDATE_FAILED.getCode();
        resultVO.msg = objectError.getDefaultMessage();
        return resultVO;
    }


    @ExceptionHandler(MissingServletRequestParameterException.class)
    @ResponseBody
    public Object MissingServletRequestParameterException(MissingServletRequestParameterException e) {
        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        String message = e.getMessage();
        // 然后提取错误提示信息进行返回
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.VALIDATE_FAILED.getCode();
        resultVO.msg = message;
        return resultVO;
    }

    //处理Get请求中 使用@Valid 验证路径中请求实体校验失败后抛出的异常
    @ExceptionHandler(BindException.class)
    @ResponseBody
    public Object BindExceptionHandler(BindException e) {
        logger.error("ValidateErr", e);
        // 从异常对象中拿到ObjectError对象
        String message = e.getMessage();
        //.getBindingResult().getAllErrors().stream().map(DefaultMessageSourceResolvable::getDefaultMessage).collect(Collectors.joining());
        // 然后提取错误提示信息进行返回
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.VALIDATE_FAILED.getCode();
        resultVO.msg = message;
        return resultVO;
    }

    //处理请求参数格式错误 @RequestParam上validate失败后抛出的异常
    @ExceptionHandler(ConstraintViolationException.class)
    @ResponseBody
    public Object ConstraintViolationExceptionHandler(ConstraintViolationException e) {
        logger.error("ValidateErr", e);
        // 然后提取错误提示信息进行返回
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = ResultCodeEnum.VALIDATE_FAILED.getCode();
        resultVO.msg = e.getMessage();
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    @ResponseBody
    @ResponseStatus(HttpStatus.OK)
    public Object MyExceptionHandler(BizException e) {
        logger.error("BizException", e);
        ResultVO<Object> resultVO = new ResultVO<>();
        resultVO.code = e.getCode();
        resultVO.msg = e.getMessage();
        return resultVO;
    }
}

