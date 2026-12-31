package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券模板有效期类别
 */
public enum IndateType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 有效期为空
     */
    Empty(1, "无"),

    /**
     * 固定有效期
     */
    Fixed(2, "固定有效期"),

    /**
     * 相对有效期【多少天】
     */
    RelativeDays(3, "相对有效期【天数】"),

    /**
     * 相对有效期【当年、当月、当周】
     */
    RelativeCycle(4, "相对有效期【周期】");

    private final int code;
    private final String desc;

    IndateType(int code, String desc) {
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
