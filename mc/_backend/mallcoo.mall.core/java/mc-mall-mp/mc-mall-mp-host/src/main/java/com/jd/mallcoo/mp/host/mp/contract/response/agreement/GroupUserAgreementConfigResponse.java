package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团用户协议配置响应
 */
@Data
@Schema(description = "集团用户协议配置响应")
public class GroupUserAgreementConfigResponse {

    @Schema(description = "集团用户协议")
    private UserAgreementDto userAgreement;
}
