package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团用户协议列表视图响应
 */
@Data
@Schema(description = "集团用户协议列表视图响应")
public class GroupUserAgreementListViewResponse {

    @Schema(description = "用户协议列表")
    private List<GroupUserAgreementDTO> userAgreementList;

    @Schema(description = "分页器HTML")
    private String pager;
}
