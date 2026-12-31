package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券发放渠道禁用/启用请求
 */
@Data
@Schema(description = "券发放渠道禁用/启用请求")
public class PutInChannelDisableRequest {

    @Schema(description = "投放渠道ID", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long picid;

    @Schema(description = "目标状态：3=启用(Normal)，2=禁用(Freezed)", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer state;
}
