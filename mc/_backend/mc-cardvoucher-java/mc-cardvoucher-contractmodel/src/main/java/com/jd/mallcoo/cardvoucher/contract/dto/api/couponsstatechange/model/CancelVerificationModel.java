package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.entity.CouponInfoCancelVerificationModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * [核销撤销接口]返回结果
 */
@Data
@Schema(description = "[核销撤销接口]返回结果")
public class CancelVerificationModel {

    /**
     * 撤销券操作结果集合
     */
    @JsonProperty("CouponInfoList")
    @Schema(description = "撤销券操作结果集合")
    private List<CouponInfoCancelVerificationModel> couponInfoList;

    /**
     * 默认构造函数
     */
    public CancelVerificationModel() {
        couponInfoList = new ArrayList<>();
    }
}
