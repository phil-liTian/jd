package com.jd.mallcoo.cardvoucher.enums.Info;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 撤销核销原因的类型
 */
public enum CancelType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 其他
     */
    Orther(1, "其他"),

    /**
     * 由于服务人员失误，多核销了一张
     */
    MoreThanOne(2, "由于服务人员失误，多核销了一张"),

    /**
     * 核销错了，应该核销其他的券
     */
    Fault(3, "核销错了，应该核销其他的券");

    private final int code;
    private final String desc;

    CancelType(int code, String desc) {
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
