package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 卡组
 */
@Data
@Schema(description = "卡组")
class CardGroupModel {
    /**
     * 卡组ID
     */
    @JsonProperty("CardID")
    @Schema(description = "卡组ID")
    private Long cardID;

    /**
     * 卡组名称
     */
    @JsonProperty("CardTitle")
    @Schema(description = "卡组名称")
    private String cardTitle;

    /**
     * 卡组照片
     */
    @JsonProperty("CardPhoto")
    @Schema(description = "卡组照片")
    private String cardPhoto;

    /**
     * 券组
     */
    @JsonProperty("CouponGroupList")
    @Schema(description = "券组")
    private List<CouponGroupModel> couponGroupList;
}