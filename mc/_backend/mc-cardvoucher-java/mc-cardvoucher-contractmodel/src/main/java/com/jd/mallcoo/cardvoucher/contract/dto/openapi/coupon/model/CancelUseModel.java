package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.entity.CancelUseOut;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * [撤销核销接口]返回结果
 */
@Data
@Schema(description = "[撤销核销接口]返回结果")
public class CancelUseModel {

    /**
     * 撤销券操作结果集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "撤销券操作结果集合")
    private List<CancelUseOut> couponInfoList;

    /**
     * [撤销核销接口]返回结果
     */
    public CancelUseModel() {
        couponInfoList = new ArrayList<>();
    }
}
