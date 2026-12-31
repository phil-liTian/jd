package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 券信息【核销撤销接口专用】【参数】
 */
@Data
public class CouponInfoCancelVerificationParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商家(商家帐号登录时传入)
     */
    @JsonProperty("ShopID")
    @Schema(description = "商家(商家帐号登录时传入)")
    private Long shopID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 撤销原因类型
     *
     * <p>枚举类型: CancelType</p>
     */
    @JsonProperty("CancelTypeList")
    @Schema(description = "撤销原因类型")
    private List<Integer> cancelTypeList;

    /**
     * 撤销核销原因描述
     */
    @JsonProperty("CancelDesc")
    @Schema(description = "撤销核销原因描述")
    private String cancelDesc;

    public CouponInfoCancelVerificationParam() {
        this.cancelTypeList = new ArrayList<>();
    }
}
