package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.CustomAgreementDto;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 用户协议编辑响应
 */
@Data
@Schema(description = "用户协议编辑响应")
public class UserAgreementEditResponse {

    @Schema(description = "自定义协议列表")
    private List<CustomAgreementDto> customAgreementList;

    @Schema(description = "用户协议")
    private UserAgreementDto userAgreement;

    @Schema(description = "处理人")
    private String handleUser;

    @Schema(description = "商场ID")
    private Long mallId;
}
