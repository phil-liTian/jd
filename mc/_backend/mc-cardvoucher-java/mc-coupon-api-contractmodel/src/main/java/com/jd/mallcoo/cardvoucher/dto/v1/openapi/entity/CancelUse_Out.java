package com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 撤销核销实体-[撤销核销接口]【返回结果】
 */
@Data
@Schema(description = "撤销核销实体-[撤销核销接口]【返回结果】")
public class CancelUse_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 操作是否成功
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "操作是否成功")
    private Boolean isSuccess;

    /**
     * 操作描述
     */
    @JsonProperty("Msg")
    @Schema(description = "操作描述")
    private String msg;
}
