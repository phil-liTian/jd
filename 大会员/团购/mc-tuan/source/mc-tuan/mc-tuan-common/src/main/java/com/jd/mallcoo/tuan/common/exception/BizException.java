package com.jd.mallcoo.tuan.common.exception;

import com.jd.mallcoo.tuan.common.enums.CodeEnum;

/**
 * 业务异常类
 *
 * @author mallcoo
 */
public class BizException extends RuntimeException {
    private int code;

    public BizException(CodeEnum codeEnum, String message) {
        super(message);
        this.code = codeEnum.getCode();
    }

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

    public BizException(String msg) {
        this(CodeEnum.FAIL.getCode(), msg);
    }
}
