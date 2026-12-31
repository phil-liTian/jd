package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfo_CancelVerifi;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * [撤销核销接口]返回结果
 */
@Data
@Schema(description = "[撤销核销接口]返回结果")
public class CancelUseModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 撤销券操作结果集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "撤销券操作结果集合")
    private List<CouponInfo_CancelVerifi> couponInfoList;

    public CancelUseModel() {
        couponInfoList = new ArrayList<>();
    }
}
