package com.jd.mallcoo.invitelease.common.exception;

import com.jd.mallcoo.invitelease.common.enums.CodeEnum;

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
}
