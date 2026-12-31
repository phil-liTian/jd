package com.jd.mallcoo.crm.mp.web.advices;

import com.alibaba.excel.exception.ExcelAnalysisException;
import com.jd.mallcoo.bizlock.core.ResubmitException;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.rpc.enums.ResultCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ErrorDataType;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.data.elasticsearch.RestStatusException;
import org.springframework.validation.BindingResult;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.LinkedList;
import java.util.List;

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
        BizResult<ErrorDataType> bizResult = new BizResult<>(ResultCodeEnum.VALIDATE_FAILED.getCode(), StringUtils.join(list, ","));
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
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
            //msg = ex.toString();
            msg="系统异常";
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

    @ExceptionHandler(ExcelAnalysisException.class)
    public Object errorHandler(ExcelAnalysisException ex) {
        logger.error(ex.getMessage(), ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "文件解析失败，请上传正确的模板");
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }

    @ExceptionHandler(ResubmitException.class)
    public Object errorHandler(ResubmitException ex) {
        logger.error("ResubmitException", ex);
        BizResult<ErrorDataType> bizResult = new BizResult<>(BizCodeEnum.SUBMIT_DUPLICATE.getCode(), BizCodeEnum.SUBMIT_DUPLICATE.getDesc());
        ResultVO<BizResult<ErrorDataType>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }

    @ExceptionHandler(RestStatusException.class)
    public Object esRestStatusExceptionHandler() {
        BizResult<Object> bizResult = new BizResult<>(BizCodeEnum.SUCCESS.getCode(), BizCodeEnum.SUCCESS.getDesc());
        ResultVO<BizResult<Object>> resultVO = new ResultVO<>(bizResult);
        return resultVO;
    }
}
