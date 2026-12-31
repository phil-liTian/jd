package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券领取撤销接口 返回处理结果
 */
@Data
@Schema(description = "券领取撤销接口 返回处理结果")
public class CancelByBusinessIDModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     *
     * @deprecated 已废弃，改用 {@link #nodeID}
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID【已废弃，改用 NodeID】")
    private Long mallID;

    /**
     * 操作方节点ID（与券上 SendNodeID 匹配）
     */
    @JsonProperty("NodeID")
    @Schema(description = "操作方节点ID")
    private Long nodeID;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID")
    private String bussinessID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private String picmid;

    /**
     * 领券撤销返回状态
     */
    @JsonProperty("Code")
    @Schema(description = "领券撤销返回状态")
    private Integer code;

    /**
     * 领券撤销返回状态描述
     */
    @JsonProperty("CodeMsg")
    @Schema(description = "领券撤销返回状态描述")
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
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;
}
