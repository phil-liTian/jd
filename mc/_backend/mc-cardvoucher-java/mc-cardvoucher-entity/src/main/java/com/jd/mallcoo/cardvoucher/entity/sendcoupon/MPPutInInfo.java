package com.jd.mallcoo.cardvoucher.entity.sendcoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

/**
 * 投放信息
 */
@Data
public class MPPutInInfo {

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    private long putInCouponManageID;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherID")
    private long cardVoucherID;

    /**
     * 券名称
     */
    @JsonProperty("CouponName")
    private String couponName;

    /**
     * 券编号
     */
    @JsonProperty("CouponRuleNo")
    private String couponRuleNo;

    /**
     * 每人领取数量
     */
    @JsonProperty("EPMaxGet")
    private int epMaxGet;

    /**
     * 状态
     */
    @JsonProperty("State")
    private int state;

    /**
     * 默认构造函数
     */
    public MPPutInInfo() {
        state = State.Normal.getCode();
    }
}