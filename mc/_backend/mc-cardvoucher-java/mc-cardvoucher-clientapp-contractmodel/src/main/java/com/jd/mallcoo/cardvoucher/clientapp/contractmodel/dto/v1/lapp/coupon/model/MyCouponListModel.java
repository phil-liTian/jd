package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.MyCouponListCouponInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * [我的券包列表页面]返回结果
 */
@Data
public class MyCouponListModel {

    /**
     * 券详情集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "券详情集合")
    private List<MyCouponListCouponInfo> couponInfoList;

    /**
     * 数据总数量
     */
    @JsonProperty("Count")
    @Schema(description = "数据总数量")
    private Long count;

    /**
     * 默认构造函数
     */
    public MyCouponListModel() {
        couponInfoList = new ArrayList<>();
    }
}
