package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 生成二维码V2 DTO
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "生成二维码")
public class GenerateQRCodeDTOV2 {

    @Schema(description = "ID", example = "1")
    private Long id;

    @Schema(description = "小票二维码ID")
    private Long smallTicketQrCodeId;

    @Schema(description = "投放ID")
    private Long putInCouponManageId;

    @Schema(description = "投放点ID")
    private Long deliveryPointId;

    @Schema(description = "是否已完成")
    private Boolean isComplate;

    @Schema(description = "失效时间")
    private LocalDateTime endTime;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "导出状态")
    private Integer status;

    @Schema(description = "导出状态描述")
    private String statusDesc;

    @Schema(description = "是否后台操作")
    private Boolean isBackGroudOpe;

    @Schema(description = "错误次数")
    private Integer errCount;

    @Schema(description = "描述")
    private String desc;
}
