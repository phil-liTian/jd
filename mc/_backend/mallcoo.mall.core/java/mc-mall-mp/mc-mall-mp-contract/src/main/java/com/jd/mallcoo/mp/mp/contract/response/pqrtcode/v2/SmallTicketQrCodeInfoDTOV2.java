package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 小票二维码详情V2 DTO
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "小票二维码详情")
public class SmallTicketQrCodeInfoDTOV2 {

    @Schema(description = "ID", example = "1")
    private String id;

    @Schema(description = "小票二维码ID")
    private Long smallTicketQrCodeId;

    @Schema(description = "投放渠道ID")
    private Long putInChannelId;

    @Schema(description = "投放ID")
    private Long deliveryPointId;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "微信带参二维码唯一ID")
    private String qrId;

    @Schema(description = "微信带参二维码内容")
    private String qrString;

    @Schema(description = "是否已经生成PDF")
    private Boolean isGeneratePDF;

    @Schema(description = "生成顺序")
    private Integer generateIndex;

    @Schema(description = "第三方ID")
    private String thirdPartyId;

    @Schema(description = "扫码状态")
    private Integer scanCodeState;

    @Schema(description = "扫码状态描述")
    private String scanCodeStateDesc;

    @Schema(description = "领取用户ID")
    private Long receiveUserId;

    @Schema(description = "领取状态")
    private Integer receiveState;

    @Schema(description = "领取状态描述")
    private String receiveStateDesc;

    @Schema(description = "领取时间")
    private LocalDateTime receiveTime;

    @Schema(description = "创建人ID")
    private Long createId;

    @Schema(description = "创建人名称")
    private String createName;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "是否锁定")
    private Boolean isLock;

    @Schema(description = "锁创建时间")
    private LocalDateTime lockTime;
}
