package com.jd.mallcoo.tuan.common.enums;

public enum TuanWithdrawStatus implements CommonEnum {
    None(0, ""),
    CannotWithdraw(1, "不可提现"),
    Withdrawable(2, "可提现");

    private final int code;
    private final String desc;

    TuanWithdrawStatus(int code, String desc) {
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
