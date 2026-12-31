package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义协议确认详情请求
 */
@Data
@Schema(description = "自定义协议确认详情请求")
public class CustomAgreementConfirmDetailRequest {

    @Schema(description = "用户协议确认ID", required = true)
    private Long userAgreementCid;
}
