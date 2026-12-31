package com.jd.mallcoo.custom.common.enums.jth;

import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseOrderStatusEnum;

/**
 * 嘉亭荟 券记录状态
 */
public enum CouponRecordStatusEnum implements CommonEnum {

    /**
     * 状态
     * 0：猫酷券发放成功，畅泊券待发放
     * 1：畅泊券发放中
     * 2: 畅泊券已发放
     * 3：畅泊券已核销，猫酷券待核销
     * 4：猫酷券核销中
     * 5：核销完成
     * 6: 核销失败
     */

    WAIT_SEND(0, "待发放"),
    SENDING(1, "发放中"),
    SENDED(2, "已发放"),
    WAIT_USE(3, "待核销"),
    USEING(4, "核销中"),
    USEED(5, "核销完成"),
    FAIL_USE(6, "核销失败"),
    ;

    private final int code;
    private final String desc;

    CouponRecordStatusEnum(int code, String desc) {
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


    public static String getDesc(int code) {
        CouponRecordStatusEnum[] prints = CouponRecordStatusEnum.values();
        for (CouponRecordStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static CouponRecordStatusEnum getEnum(int code) {
        CouponRecordStatusEnum[] o = CouponRecordStatusEnum.values();
        for (CouponRecordStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }

}
