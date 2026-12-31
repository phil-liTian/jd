package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 核销明细列表 Model
 */
@Data
@Schema(description = "核销明细列表Model")
public class GetUseDetailListModel implements Serializable {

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
     * 核销时间
     */
    @Schema(description = "核销时间")
    @JsonProperty("UseTime")
    private LocalDateTime useTime;

    /**
     * 核销人ID
     */
    @Schema(description = "核销人ID")
    @JsonProperty("UsePeopleID")
    private Long usePeopleID;

    /**
     * 核销人名称
     */
    @Schema(description = "核销人名称")
    @JsonProperty("UsePeople")
    private String usePeople;

    /**
     * 商户ID
     */
    @Schema(description = "商户ID")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Schema(description = "商户名称")
    @JsonProperty("ShopName")
    private String shopName;
}
