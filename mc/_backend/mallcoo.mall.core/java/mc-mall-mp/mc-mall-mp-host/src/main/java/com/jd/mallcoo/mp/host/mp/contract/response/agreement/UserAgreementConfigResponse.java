package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementConfigDto;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户协议管理响应
 */
@Data
@Schema(description = "用户协议管理响应")
public class UserAgreementConfigResponse {

    @Schema(description = "当前用户协议")
    private UserAgreementDto curUserAgreement;

    @Schema(description = "用户协议配置")
    private UserAgreementConfigDto userAgreementConfig;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "集团ID")
    private Long groupId;
}
