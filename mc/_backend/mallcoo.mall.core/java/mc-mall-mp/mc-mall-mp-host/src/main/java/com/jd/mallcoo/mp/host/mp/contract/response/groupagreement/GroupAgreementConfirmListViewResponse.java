package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.dto.GroupAgreementConfirmViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团协议确认列表视图响应
 */
@Data
@Schema(description = "集团协议确认列表视图响应")
public class GroupAgreementConfirmListViewResponse {

    @Schema(description = "协议确认列表")
    private List<GroupAgreementConfirmViewModel> agreementConfirmList;

    @Schema(description = "分页器HTML")
    private String pager;
}
