package com.jd.mallcoo.open.common.exception;


import com.jd.mallcoo.open.enums.BizCodeEnum;

/**
 * 业务异常
 *
 * @author fanweihua3
 */
public class BizException extends RuntimeException {
    private int code;

    private String message;

    public BizException(int code, String message) {
        super(message);
        this.code = code;
    }

    public BizException(BizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }


    public int getCode() {
        return code;
    }
}
