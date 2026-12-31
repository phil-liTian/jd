package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.mp.contract.dto.AgreementConfirmViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 协议确认列表视图响应
 */
@Data
@Schema(description = "协议确认列表视图响应")
public class AgreementConfirmListViewResponse {

    @Schema(description = "协议确认列表")
    private List<AgreementConfirmViewModel> agreementConfirmList;

    @Schema(description = "分页器HTML")
    private String pager;
}
