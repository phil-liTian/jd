package com.jd.mallcoo.mp.user.common.exceptions;

/**
 * 业务异常类
 *
 * @author damon
 * @date 2020-08-19
 */
public class BizException extends RuntimeException {
    private Integer code;

    private String message;

    public BizException(Integer code, String message) {
        super(message);
        this.code = code;
    }

    public BizException(ExceptionEnum exceptionEnum){
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public int getCode() {
        return code;
    }
}
