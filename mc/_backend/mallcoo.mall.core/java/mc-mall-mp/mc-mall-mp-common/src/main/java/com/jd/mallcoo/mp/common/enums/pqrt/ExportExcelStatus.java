package com.jd.mallcoo.mp.common.enums.pqrt;

/**
 * 导出Excel状态枚举
 */
public enum ExportExcelStatus {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 排队中
     */
    Queue(1, "排队中"),

    /**
     * 导出中
     */
    ExportIn(2, "导出中"),

    /**
     * 导出成功
     */
    ExportSuccess(3, "导出成功"),

    /**
     * 失败
     */
    Failure(4, "导出失败"),

    /**
     * 已失效
     */
    Expired(5, "已失效");

    private final int code;
    private final String desc;

    ExportExcelStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
