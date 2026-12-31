package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.PrivacyAgreementAuthHistoryDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 隐私协议授权列表视图响应
 */
@Data
@Schema(description = "隐私协议授权列表视图响应")
public class PrivacyAgreementAuthListViewResponse {

    @Schema(description = "隐私协议授权列表")
    private List<PrivacyAgreementAuthHistoryDto> privacyAgreementAuthList;

    @Schema(description = "分页器HTML")
    private String pager;
}
