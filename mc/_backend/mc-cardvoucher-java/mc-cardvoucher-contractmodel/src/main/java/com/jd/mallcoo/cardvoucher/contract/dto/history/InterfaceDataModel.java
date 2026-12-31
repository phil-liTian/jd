package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 抽奖、活动、优惠弹出
 */
@Data
@Schema(description = "抽奖、活动、优惠弹出")
public class InterfaceDataModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 类型
     */
    @JsonProperty("TypeName")
    @Schema(description = "类型")
    private String typeName;

    /**
     * 活动时间
     */
    @JsonProperty("TicketTime")
    @Schema(description = "活动时间")
    private String ticketTime;

    /**
     * 展示时间
     */
    @JsonProperty("DisplayTime")
    @Schema(description = "展示时间")
    private String displayTime;

    /**
     * 是否报名
     */
    @JsonProperty("IsSignUp")
    @Schema(description = "是否报名")
    private String isSignUp;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private String status;

}
