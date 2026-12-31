package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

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
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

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
}
