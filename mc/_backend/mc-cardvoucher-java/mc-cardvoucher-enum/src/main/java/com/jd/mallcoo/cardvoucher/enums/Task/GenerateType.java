package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 二维码生成标志
 */
public enum GenerateType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 未开始
     */
    NotStart(1, "未开始"),

    /**
     * 生成中
     */
    GenerationIn(1, "生成中"),

    /**
     * 完成
     */
    complete(2, "完成");

    private final int code;
    private final String desc;

    GenerateType(int code, String desc) {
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
