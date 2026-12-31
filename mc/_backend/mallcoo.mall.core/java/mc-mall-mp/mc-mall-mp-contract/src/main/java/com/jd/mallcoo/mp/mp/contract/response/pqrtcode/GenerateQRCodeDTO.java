package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 生成二维码 DTO
 */
@Data
@Schema(description = "生成二维码")
public class GenerateQRCodeDTO {

    @Schema(description = "ID", example = "1")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "小票二维码ID")
    @JsonProperty("SmallTicketQrCodeID")
    private Long smallTicketQrCodeID;

    @Schema(description = "投放ID")
    @JsonProperty("PutInCouponManageID")
    private Long putInCouponManageID;

    @Schema(description = "投放点ID")
    @JsonProperty("DeliveryPointID")
    private Long deliveryPointID;

    @Schema(description = "是否已完成")
    @JsonProperty("IsComplate")
    private Boolean isComplate;

    @Schema(description = "失效时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @Schema(description = "创建时间")
    @JsonProperty("CreatTime")
    private LocalDateTime creatTime;

    @Schema(description = "导出状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "导出状态描述")
    @JsonProperty("StatusDesc")
    private String statusDesc;

    @Schema(description = "是否后台操作")
    @JsonProperty("IsBackGroudOpe")
    private Boolean isBackGroudOpe;

    @Schema(description = "错误次数")
    @JsonProperty("ErrCount")
    private Integer errCount;

    @Schema(description = "描述")
    @JsonProperty("Desc")
    private String desc;
}