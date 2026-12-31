package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class DeliveryErrorRecordDto {

    /**
     * Code值
     */
    @Schema(description = "Code值")
    @JsonProperty("ErrorCode")
    private Integer errorCode;

    /**
     * 失败原因
     */
    @Schema(description = "失败原因")
    @JsonProperty("ErrorMsg")
    private String errorMsg;

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private Long pICMID;

    /**
     * 事务ID
     */
    @Schema(description = "事务ID")
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 发券结果状态
     */
    @Schema(description = "发券结果状态")
    @JsonProperty("SendResult")
    private Integer sendResult;
}
