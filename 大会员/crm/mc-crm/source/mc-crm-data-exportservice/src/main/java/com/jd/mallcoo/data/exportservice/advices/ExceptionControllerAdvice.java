package com.jd.mallcoo.data.exportservice.advices;

import com.alibaba.excel.exception.ExcelAnalysisException;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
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

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public Object methodArgumentNotValidExceptionHandler(MethodArgumentNotValidException e) {
        logger.error("ValidateErr", e);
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
        ResultVO<ErrorDataType> resultVO = new ResultVO<>(ResultCodeEnum.ERROR.getCode(), ex.toString() + ",stackTrace:" + getStackTrace(ex));
        return resultVO;
    }

    @ExceptionHandler(BizException.class)
    public Object errorHandler(BizException ex) {
        logger.error(ex.getMessage(), ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(ex.getCode(), ex.getMessage());
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }

    @ExceptionHandler(ExcelAnalysisException.class)
    public Object errorHandler(ExcelAnalysisException ex) {
        logger.error(ex.getMessage(), ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "文件解析失败，请上传正确的模板");
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }
}
