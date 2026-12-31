package com.jd.mallcoo.sms.center.common.exception;

import com.jd.mallcoo.sms.center.common.enums.CodeEnum;

/**
 * @author lxq
 * @date 2023-05-23
 */
public class AllowException extends RuntimeException {
    private int code;

    public int getCode() {
        return code;
    }

    public AllowException(int code, String message) {
        super(message);
        this.code = code;
    }

    public AllowException(CodeEnum codeEnum) {
        this(codeEnum.getCode(), codeEnum.getDesc());
    }

    public AllowException(String message) {
        this(0, message);
    }
}
