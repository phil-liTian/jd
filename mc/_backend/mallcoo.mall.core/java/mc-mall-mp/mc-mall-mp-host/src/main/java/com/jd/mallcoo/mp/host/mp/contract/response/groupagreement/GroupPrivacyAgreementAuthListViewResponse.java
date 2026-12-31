package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupPrivacyAgreementAuthHistoryDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团隐私协议授权列表视图响应
 */
@Data
@Schema(description = "集团隐私协议授权列表视图响应")
public class GroupPrivacyAgreementAuthListViewResponse {

    @Schema(description = "隐私协议授权列表")
    private List<GroupPrivacyAgreementAuthHistoryDTO> privacyAgreementAuthList;

    @Schema(description = "分页器HTML")
    private String pager;
}
