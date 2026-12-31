package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户协议编辑请求
 */
@Data
@Schema(description = "用户协议编辑请求")
public class UserAgreementEditRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "协议ID")
    private Long id;

    @Schema(description = "是否复制", example = "false")
    private Boolean isCopy = false;
}
