package com.jd.mallcoo.mp.host.mp.util;

/**
 * 客户端返回码枚举
 */
public enum ClientCode {

    // ==================== 公用 ====================

    /**
     * 接口超时
     */
    OVERTIME(-2, "接口超时"),

    /**
     * 未知异常
     */
    ERROR(-1, "未知异常"),

    /**
     * 失败
     */
    FAIL(0, "失败"),

    /**
     * 成功
     */
    SUCCESS(1, "成功"),

    /**
     * 参数异常
     */
    PARAMS_ERROR(2, "参数异常"),

    /**
     * 重复提交数据
     */
    REPEAT_SUBMIT(3, "重复提交数据"),

    /**
     * 请填写完整信息
     */
    MESSAGE_IS_NOT_FULL(4, "请填写完整信息"),

    /**
     * 配置错误
     */
    CONFIG_IS_ERROR(5, "配置错误"),

    /**
     * 暂无数据
     */
    DATA_IS_NULL(6, "暂无数据"),

    /**
     * 没有此权限
     */
    NO_PERMISSION(320, "没有此权限"),

    /**
     * 未购买服务市场插件
     */
    NO_SERVICE_MARKET_PERMISSION(321, "未购买服务市场插件");

    private final int code;
    private final String message;

    ClientCode(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return message;
    }
}
