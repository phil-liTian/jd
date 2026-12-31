package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 投放点DTO
 */
@Data
@Schema(description = "投放点")
public class DeliveryPointDTO {

    @Schema(description = "ID", example = "1")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "投放点类型")
    @JsonProperty("DPType")
    private Integer dpType;

    @Schema(description = "投放点类型描述")
    @JsonProperty("DPTypeDesc")
    private String dpTypeDesc;

    @Schema(description = "小票二维码ID")
    @JsonProperty("STQCID")
    private Long smallTicketQrCodeID;

    @Schema(description = "第三方ID")
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;

    @Schema(description = "第三方名称")
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;

    @Schema(description = "投放库存总数")
    @JsonProperty("StoreCount")
    private Integer storeCount;

    @Schema(description = "已下载数量")
    @JsonProperty("DownloadCount")
    private Integer downloadCount;

    @Schema(description = "状态")
    @JsonProperty("State")
    private Integer state;

    @Schema(description = "状态描述")
    @JsonProperty("StateDesc")
    private String stateDesc;
}