package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 重设模板页面V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "重设模板页面V2响应")
public class ModifyTempContentV2Response {

    @Schema(description = "小票二维码")
    private SmallTicketQrCodeDTOV2 ticketEntity;
}
