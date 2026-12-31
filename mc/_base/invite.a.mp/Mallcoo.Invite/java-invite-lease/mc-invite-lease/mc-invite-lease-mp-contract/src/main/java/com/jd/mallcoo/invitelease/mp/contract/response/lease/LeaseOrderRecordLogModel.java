package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

 /**
  * 订单日志模型
  */
@Data
@Schema(description = "订单日志模型")
public class LeaseOrderRecordLogModel {

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private long updatorId;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    /**
     * 操作内容
     */
    @JsonProperty("Operation")
    @Schema(description = "操作内容")
    private String operation;

    /**
     * 修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "修改时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;

}