package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 隐私协议授权列表响应
 */
@Data
@Schema(description = "隐私协议授权列表响应")
public class PrivacyAgreementAuthListResponse {

    @Schema(description = "商场ID")
    private Long mallId;
}
