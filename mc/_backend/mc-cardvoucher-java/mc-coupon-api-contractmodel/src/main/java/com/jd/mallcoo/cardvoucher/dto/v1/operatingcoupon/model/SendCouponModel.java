package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;

/**
 * 多券领取接口
 */
@Data
@Schema(description = "多券领取接口")
public class SendCouponModel {

    /**
     * 商场ID【已废弃，使用NodeID代替】
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "已废弃，使用NodeID代替", deprecated = true)
    private Long mallID;

    /**
     * 节点ID
     */
    @JsonProperty("NodeID")
    @Schema(description = "节点ID")
    private Long nodeID;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID")
    private String bussinessID;

    /**
     * 追踪ID
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID")
    private String traceID;

    /**
     * 投放ID（PutInCouponManage表ID）；RuleNo发券返回0
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID（PutInCouponManage表ID）；RuleNo发券返回0")
    private long picmid;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号")
    private String ruleNo;

    /**
     * 领券返回状态
     */
    @JsonProperty("Code")
    @Schema(description = "领券返回状态")
    private Integer code;

    /**
     * 领券返回状态描述
     */
    @JsonProperty("CodeMsg")
    @Schema(description = "领券返回状态描述")
    private String codeMsg;

    /**
     * 券ID
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID")
    private Long cviid;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 券码展示方式
     */
    @JsonProperty("ShowType")
    @Schema(description = "券码展示方式")
    private Integer showType;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTime;
}
