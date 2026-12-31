package com.jd.mallcoo.custom.common.exception;

import com.jd.mallcoo.custom.common.enums.CodeEnum;

public class BizExceptionEx extends BizException {
    private Object extendData;

    public Object getExtendData() {
        return extendData;
    }

    public void setExtendData(Object extendData) {
        this.extendData = extendData;
    }

    public BizExceptionEx(int code, String message, Object exData) {
        super(code, message);
        this.extendData = exData;
    }

    public BizExceptionEx(CodeEnum codeEnum, Object exData) {
        super(codeEnum);
        this.extendData = exData;
    }
}