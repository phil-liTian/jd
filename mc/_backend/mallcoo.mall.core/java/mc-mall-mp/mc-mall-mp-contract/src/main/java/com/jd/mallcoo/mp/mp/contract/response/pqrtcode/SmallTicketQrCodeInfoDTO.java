package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 小票二维码详情DTO
 */
@Data
@Schema(description = "小票二维码详情")
public class SmallTicketQrCodeInfoDTO {

    @Schema(description = "ID", example = "1")
    @JsonProperty("ID")
    private String id;

    @Schema(description = "小票二维码ID")
    @JsonProperty("STQCID")
    private Long smallTicketQrCodeID;

    @Schema(description = "投放渠道ID")
    @JsonProperty("PICID")
    private Long putInChannelID;

    @Schema(description = "投放ID")
    @JsonProperty("DPID")
    private Long deliveryPointID;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "微信带参二维码唯一ID")
    @JsonProperty("QrID")
    private String qrID;

    @Schema(description = "微信带参二维码内容")
    @JsonProperty("QrString")
    private String qrString;

    @Schema(description = "是否已经生成PDF")
    @JsonProperty("IsGeneratePDF")
    private Boolean isGeneratePDF;

    @Schema(description = "生成顺序")
    @JsonProperty("GenerateIndex")
    private Integer generateIndex;

    @Schema(description = "第三方ID")
    @JsonProperty("ThirdPartyID")
    private String thirdPartyID;

    @Schema(description = "扫码状态")
    @JsonProperty("ScanCodeState")
    private Integer scanCodeState;

    @Schema(description = "扫码状态描述")
    @JsonProperty("ScanCodeStateDesc")
    private String scanCodeStateDesc;

    @Schema(description = "领取用户ID")
    @JsonProperty("ReceiveUserID")
    private Long receiveUserID;

    @Schema(description = "领取状态")
    @JsonProperty("ReceiveState")
    private Integer receiveState;

    @Schema(description = "领取状态描述")
    @JsonProperty("ReceiveStateDesc")
    private String receiveStateDesc;

    @Schema(description = "领取时间")
    @JsonProperty("ReceiveTime")
    private LocalDateTime receiveTime;

    @Schema(description = "创建人ID")
    @JsonProperty("CreateID")
    private Long createID;

    @Schema(description = "创建人名称")
    @JsonProperty("CreateName")
    private String createName;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "是否锁定")
    @JsonProperty("IsLock")
    private Boolean isLock;

    @Schema(description = "锁创建时间")
    @JsonProperty("LockTime")
    private LocalDateTime lockTime;
}