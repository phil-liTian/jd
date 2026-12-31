package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.CouponDetail;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class PayResult {
    @JsonProperty("Payed")
    private boolean payed;

    @JsonProperty("Coupons")
    private List<CouponDetail> coupons;

    @JsonProperty("GroupId")
    private long groupId;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    @JsonProperty("TuanId")
    private long tuanId;

    /**
     * 积分抵扣状态
     */
    @Schema(description = "积分抵扣状态")
    @JsonProperty("ScoreStatus")
    private Integer scoreStatus;

    /**
     * 是否使用积分
     */
    @Schema(description = "是否使用积分")
    @JsonProperty("IsUsedScore")
    private boolean isUsedScore;
}
