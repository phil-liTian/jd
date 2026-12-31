package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 活动场次视图模型
 */
@Data
@Schema(description = "活动场次视图模型")
public class ActivitySessionViewModel {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("FlagID")
    @Schema(description = "标识ID")
    private String flagID;

    /**
     * 所在商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "所在商场ID")
    private Long mallID;

    /**
     * 所在商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "所在商场名称")
    private String mallName;

    /**
     * 活动id
     */
    @JsonProperty("PromotionID")
    @Schema(description = "活动id")
    private Long promotionID;

    /**
     * 活动名称
     */
    @JsonProperty("PromotionName")
    @Schema(description = "活动名称")
    private String promotionName;

    /**
     * 场次时间
     */
    @JsonProperty("SessionStartDate")
    @Schema(description = "场次时间")
    private LocalDateTime sessionStartDate;

    /**
     * 场次开始时间
     */
    @JsonProperty("SessionStartTime")
    @Schema(description = "场次开始时间")
    private LocalDateTime sessionStartTime;

    /**
     * 场次结束时间
     */
    @JsonProperty("SessionEndTime")
    @Schema(description = "场次结束时间")
    private LocalDateTime sessionEndTime;

    /**
     * 入场开始时间
     */
    @JsonProperty("EnterStartTime")
    @Schema(description = "入场开始时间")
    private LocalDateTime enterStartTime;

    /**
     * 入场结束时间
     */
    @JsonProperty("EnterEndTime")
    @Schema(description = "入场结束时间")
    private LocalDateTime enterEndTime;

    /**
     * 总名额
     */
    @JsonProperty("TotalCount")
    @Schema(description = "总名额")
    private int totalCount;

    /**
     * 剩余名额
     */
    @JsonProperty("RemainCount")
    @Schema(description = "剩余名额")
    private int remainCount;

    @JsonProperty("SessionStatStr")
    @Schema(description = "场次开始字符串")
    private String sessionStatStr;

    @JsonProperty("SessionEndStr")
    @Schema(description = "场次结束字符串")
    private String sessionEndStr;

    @JsonProperty("EnterStartStr")
    @Schema(description = "入场开始字符串")
    private String enterStartStr;

    @JsonProperty("EnterEndStr")
    @Schema(description = "入场结束字符串")
    private String enterEndStr;
}
