package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 撤销核销记录列表 Model
 */
@Data
@Schema(description = "撤销核销记录列表Model")
public class GetCancelUseListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 记录ID
     */
    @Schema(description = "记录ID")
    @JsonProperty("ID")
    private Long id;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 券ID
     */
    @Schema(description = "券ID")
    @JsonProperty("CVIID")
    private Long cviiD;

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private Long cvrID;

    /**
     * 券码
     */
    @Schema(description = "券码")
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 撤销核销时间
     */
    @Schema(description = "撤销核销时间")
    @JsonProperty("CancelTime")
    private LocalDateTime cancelTime;

    /**
     * 撤销核销人ID
     */
    @Schema(description = "撤销核销人ID")
    @JsonProperty("CancelPeopleID")
    private Long cancelPeopleID;

    /**
     * 撤销核销人名称
     */
    @Schema(description = "撤销核销人名称")
    @JsonProperty("CancelPeople")
    private String cancelPeople;
}
