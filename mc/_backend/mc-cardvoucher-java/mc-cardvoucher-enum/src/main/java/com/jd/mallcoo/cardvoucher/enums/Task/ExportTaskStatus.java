package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 导出状态
 */
public enum ExportTaskStatus implements CommonEnum {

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
    Failure(4, "失败"),

    /**
     * 已失效
     */
    Expired(5, "已失效");

    private final int code;
    private final String desc;

    ExportTaskStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
