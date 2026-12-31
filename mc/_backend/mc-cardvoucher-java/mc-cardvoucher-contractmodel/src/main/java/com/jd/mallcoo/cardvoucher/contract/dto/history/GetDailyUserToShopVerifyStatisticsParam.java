package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 查询用户在商户的每日核销统计数据接口参数
 */
@Data
@Schema(description = "查询用户在商户的每日核销统计数据接口参数")
public class GetDailyUserToShopVerifyStatisticsParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("mallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("userID")
    private Long userID;

    /**
     * 商户ID
     */
    @Schema(description = "商户ID")
    @JsonProperty("shopID")
    private Long shopID;
}
