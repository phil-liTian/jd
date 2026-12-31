package com.jd.paas.custom.common.exception;

import com.jd.paas.custom.common.enums.CodeEnum;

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

    public BizException(CodeEnum codeEnum) {
        this(codeEnum.getCode(), codeEnum.getDesc());
    }

    public BizException(String message) {
        this(CodeEnum.FAIL.getCode(), message);
    }
}
