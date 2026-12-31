package com.jd.mallcoo.tuan.common.enums;

public enum GroupMasterPriceType implements CommonEnum {
    None(0, "空"),
    HasMasterPrice(1, "是"),
    NotHasMasterPrice(2, "否");

    private final int code;
    private final String desc;

    GroupMasterPriceType(int code, String desc) {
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
