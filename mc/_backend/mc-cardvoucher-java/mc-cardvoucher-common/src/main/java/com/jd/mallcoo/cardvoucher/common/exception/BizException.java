package com.jd.mallcoo.cardvoucher.common.exception;


/**
 * 业务异常类
 *
 * @author mallcoo
 */
public class BizException extends RuntimeException {
    private int code;

    public int getCode() {
        return code;
    }

    public BizException(int code, String message) {
        super(message);
        this.code = code;
    }

    public BizException(com.jd.mallcoo.cardvoucher.enums.CodeEnum codeEnum) {
        this(codeEnum.getCode(), codeEnum.getDesc());
    }
}
