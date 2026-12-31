package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 */

public enum CodeEnum {
    /**
     * 未知异常
     */
    Error(-1, "未知异常"),
    /**
     * 失败
     */
    Fail(0, "失败"),
    /**
     * 成功
     */
    Success(1, "成功"),
    /**
     * 参数异常
     */
    ParamsError(2, "参数异常"),
    /**
     * 重复提交数据
     */
    RepeatSubmit(3, "重复提交数据"),
    /**
     * 请填写完整信息
     */
    MessageIsNotFull(4, "请填写完整信息"),
    /**
     * 配置错误
     */
    ConfigIsError(5, "配置错误"),
    /**
     * 暂无数据
     */
    DataIsNull(6, "暂无数据"),

    TimeOut(7, "接口超时"),

    SIGN_ERR(8,"验签错误"),

    REQUEST_EXPIRE(9,"请求过期"),
    PMS_FAILED(30000, "销控拦截");


    CodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private int code;
    private String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }
}
