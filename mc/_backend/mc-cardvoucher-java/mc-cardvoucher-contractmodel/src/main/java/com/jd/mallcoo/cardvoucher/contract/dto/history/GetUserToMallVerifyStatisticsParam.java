package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取用户在商场的核销统计数据接口参数
 */
@Data
@Schema(description = "获取用户在商场的核销统计数据接口参数")
public class GetUserToMallVerifyStatisticsParam {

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
}
