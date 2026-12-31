package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.dto.CustomAgreementViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 自定义协议确认详情响应
 */
@Data
@Schema(description = "自定义协议确认详情响应")
public class CustomAgreementConfirmDetailResponse {

    @Schema(description = "自定义协议列表")
    private List<CustomAgreementViewModel> customAgreementList;
}
