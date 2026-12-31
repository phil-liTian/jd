package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券码导出-发放结果
 */
public enum CouponCodeExportSendResult implements CommonEnum {

    /**
     * 未开始
     */
    NotStarted(0, "未开始"),

    /**
     * 全部成功
     */
    AllSuccess(1, "全部成功"),

    /**
     * 部分成功
     */
    PartialSuccess(2, "部分成功"),

    /**
     * 全部失败
     */
    AllFail(3, "全部失败");

    private final int code;
    private final String desc;

    CouponCodeExportSendResult(int code, String desc) {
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
