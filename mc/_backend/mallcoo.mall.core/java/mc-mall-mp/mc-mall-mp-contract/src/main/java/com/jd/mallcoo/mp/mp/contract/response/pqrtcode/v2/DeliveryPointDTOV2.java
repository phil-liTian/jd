package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 投放点V2 DTO
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "投放点")
public class DeliveryPointDTOV2 {

    @Schema(description = "ID", example = "1")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "投放点类型")
    private Integer dpType;

    @Schema(description = "投放点类型描述")
    private String dpTypeDesc;

    @Schema(description = "小票二维码ID")
    private Long smallTicketQrCodeId;

    @Schema(description = "第三方ID")
    private String thirdPartyId;

    @Schema(description = "第三方名称")
    private String thirdPartyName;

    @Schema(description = "投放库存总数")
    private Integer storeCount;

    @Schema(description = "二维码已生成数量")
    private Long generateCount;

    @Schema(description = "二维码已下载数量")
    private Long downloadCount;

    @Schema(description = "二维码生成任务；未创建时为空")
    private GenerateQRCodeDTOV2 generateTask;

    @Schema(description = "状态")
    private Integer state;

    @Schema(description = "状态描述")
    private String stateDesc;
}
