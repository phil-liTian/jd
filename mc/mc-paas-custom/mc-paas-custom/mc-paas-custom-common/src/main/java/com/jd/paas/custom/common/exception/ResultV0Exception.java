package com.jd.paas.custom.common.exception;

import com.jd.paas.custom.common.enums.CodeEnum;

/**
 * 业务异常类
 *
 * @author mallcoo
 */
public class ResultV0Exception extends RuntimeException {
    private int code;

    public int getCode() {
        return code;
    }

    public ResultV0Exception(int code, String message) {
        super(message);
        this.code = code;
    }

    public ResultV0Exception(CodeEnum codeEnum) {
        this(codeEnum.getCode(), codeEnum.getDesc());
    }

    public ResultV0Exception(String message) {
        this(CodeEnum.FAIL.getCode(), message);
    }
}
