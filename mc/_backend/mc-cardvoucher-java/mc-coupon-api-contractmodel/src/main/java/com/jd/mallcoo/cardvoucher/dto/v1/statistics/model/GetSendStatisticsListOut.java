package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 券发放统计列表输出实体
 */
@Data
@Schema(description = "券发放统计列表输出实体")
public class GetSendStatisticsListOut implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "记录ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "用户ID")
    @JsonProperty("UserID")
    private Long userID;

    @Schema(description = "券ID")
    @JsonProperty("CVIID")
    private Long cviiD;

    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private Long cvrID;

    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "发放时间")
    @JsonProperty("SendTime")
    private LocalDateTime sendTime;

    @Schema(description = "发放渠道")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;

    @Schema(description = "发放平台")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;
}
