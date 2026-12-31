package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 优惠领取记录条件Model
 */
@Data
@Schema(description = "优惠领取记录条件Model")
public class PromotionReceiveExportModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 活动优惠ID
     */
    @JsonProperty("PromotionID")
    @Schema(description = "活动优惠ID")
    private Long promotionID;

    /**
     * 报名开始时间
     */
    @JsonProperty("ReceiveStartTime")
    @Schema(description = "报名开始时间")
    private LocalDateTime receiveStartTime;

    /**
     * 报名结束时间
     */
    @JsonProperty("ReceiveEndTime")
    @Schema(description = "报名结束时间")
    private LocalDateTime receiveEndTime;

    /**
     * 用户名称
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名称")
    private String userName;

    /**
     * 用户手机号
     */
    @JsonProperty("UserMobile")
    @Schema(description = "用户手机号")
    private String userMobile;

    /**
     * 领取状态
     */
    @JsonProperty("ReceiveStatus")
    @Schema(description = "领取状态")
    private int receiveStatus;
}
