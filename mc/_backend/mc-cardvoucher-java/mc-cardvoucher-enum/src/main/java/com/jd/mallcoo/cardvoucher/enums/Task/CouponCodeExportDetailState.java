package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券码导出-明细发送三态
 */
public enum CouponCodeExportDetailState implements CommonEnum {

    /**
     * 未发送
     */
    NotSent(0, "未发送"),

    /**
     * 发送成功
     */
    SendSuccess(1, "发送成功"),

    /**
     * 发送失败
     */
    SendFail(2, "发送失败");

    private final int code;
    private final String desc;

    CouponCodeExportDetailState(int code, String desc) {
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
