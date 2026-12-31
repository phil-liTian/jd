package com.jd.mallcoo.mp.common.enums.pqrt;

/**
 * 小票二维码下载类型枚举
 */
public enum PQRTDownloadType {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 全部下载
     */
    All(1, "全部下载"),

    /**
     * 未下载
     */
    NotDownLoad(2, "未下载"),

    /**
     * 选择区间
     */
    SelSection(3, "选择区间");

    private final int code;
    private final String desc;

    PQRTDownloadType(int code, String desc) {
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
