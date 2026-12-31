package com.jdd.mallcoo.risk.control.common.exception;


import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;

/**
 * 业务异常
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public class BizException extends RuntimeException {
    private int code;

    private String message;

    public BizException(int code, String message) {
        super(message);
        this.code = code;
        this.message = message;
    }

    public BizException(BizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public BizException(MpBizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public int getCode() {
        return code;
    }
}
