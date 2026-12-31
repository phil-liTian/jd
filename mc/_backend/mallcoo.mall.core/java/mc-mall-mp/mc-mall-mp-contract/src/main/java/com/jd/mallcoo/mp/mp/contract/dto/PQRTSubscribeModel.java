package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * PQR订阅模型
 */
@Data
@Schema(description = "PQR订阅模型")
public class PQRTSubscribeModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 场景名称
     */
    @JsonProperty("Scene")
    @Schema(description = "场景名称")
    private String scene;

    /**
     * 投放点类型
     * <p>枚举类型: PQRTPutInType</p>
     */
    @JsonProperty("BusinessType")
    @Schema(description = "投放点类型")
    private Integer businessType;

    /**
     * 投放点名称
     */
    @JsonProperty("Location")
    @Schema(description = "投放点名称")
    private String location;

    /**
     * 事件发生时间
     */
    @JsonProperty("EventStartTime")
    @Schema(description = "事件发生时间")
    private LocalDateTime eventStartTime;

    /**
     * 失效时间
     */
    @JsonProperty("FailureTime")
    @Schema(description = "失效时间")
    private LocalDateTime failureTime;
}
