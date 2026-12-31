package com.jd.mallcoo.rpc.exceptions;

/**
 * API 异常类
 * 从 mc-common-entity 迁移，消除 classpath 冲突
 */
public class APIException extends RuntimeException {

    private int code;
    private String msg;

    public APIException() {
    }

    public APIException(int code, String msg) {
        this.code = code;
        this.msg = msg;
    }

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}
