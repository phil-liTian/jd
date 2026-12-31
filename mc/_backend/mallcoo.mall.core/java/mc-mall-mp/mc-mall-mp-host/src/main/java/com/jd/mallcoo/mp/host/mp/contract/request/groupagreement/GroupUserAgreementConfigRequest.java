package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团用户协议管理请求
 */
@Data
@Schema(description = "集团用户协议管理请求")
public class GroupUserAgreementConfigRequest {

    @Schema(description = "集团ID", required = true)
    private Long mgroupId;
}
