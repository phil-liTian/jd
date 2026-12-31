package com.jd.mallcoo.custom.common.exception;

import com.jd.mallcoo.custom.common.enums.CodeEnum;

/**
 * 无牌车业务异常类
 *
 * @author mallcoo
 */
public class UnlicensedException extends RuntimeException {
    
    private int code;
    private String plateNumber;
    private String operationType;

    public UnlicensedException(int code, String message) {
        super(message);
        this.code = code;
    }

    public UnlicensedException(String message) {
        super(message);
        this.code = 0;
    }

    public UnlicensedException(CodeEnum codeEnum) {
        this(codeEnum.getCode(), codeEnum.getDesc());
    }

    public UnlicensedException(int code, String message, String plateNumber, String operationType) {
        super(message);
        this.code = code;
        this.plateNumber = plateNumber;
        this.operationType = operationType;
    }

    public int getCode() {
        return code;
    }

    public String getPlateNumber() {
        return plateNumber;
    }

    public String getOperationType() {
        return operationType;
    }
}