package com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券发放统计明细（分页，每日发放明细） 实体
 */
@Data
public class GetDetailSendStatisticsListOut {

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券副标题
     */
    @JsonProperty("SubTitle")
    @Schema(description = "券副标题")
    private String subTitle;

    /**
     * 发券时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "发券时间")
    private LocalDateTime createTime;

    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "用户昵称")
    private String nickName;

    /**
     * 券类别
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类别")
    private Integer type;
}
