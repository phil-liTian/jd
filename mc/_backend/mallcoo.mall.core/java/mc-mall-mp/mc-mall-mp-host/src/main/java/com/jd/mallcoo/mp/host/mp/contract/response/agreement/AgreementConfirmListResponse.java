package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 协议确认列表响应
 */
@Data
@Schema(description = "协议确认列表响应")
public class AgreementConfirmListResponse {

    @Schema(description = "商场ID")
    private Long mallId;
}
