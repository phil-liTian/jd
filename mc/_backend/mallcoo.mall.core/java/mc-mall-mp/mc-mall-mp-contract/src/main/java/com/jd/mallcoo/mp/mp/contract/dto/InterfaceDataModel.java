package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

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

    @JsonProperty("TypeID")
    @Schema(description = "类型ID")
    private int typeID;

    @JsonProperty("Url")
    @Schema(description = "链接")
    private String url;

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
    private int status;
}
