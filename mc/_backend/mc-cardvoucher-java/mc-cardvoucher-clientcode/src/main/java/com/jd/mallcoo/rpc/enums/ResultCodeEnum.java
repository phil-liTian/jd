package com.jd.mallcoo.rpc.enums;

/**
 * 返回码枚举
 * 从 mc-common-entity 迁移，消除 classpath 冲突
 */
public enum ResultCodeEnum {

    SUCCESS(200, "操作成功"),
    VALIDATE_FAILED(400, "参数校验失败"),
    ERROR(500, "服务器错误");

    private final int code;
    private final String msg;

    ResultCodeEnum(int code, String msg) {
        this.code = code;
        this.msg = msg;
    }

    public int getCode() {
        return code;
    }

    public String getMsg() {
        return msg;
    }
}
