package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 下载类型
 */
public enum DownLoadType implements CommonEnum {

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

    DownLoadType(int code, String desc) {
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
