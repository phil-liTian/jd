package com.jd.mallcoo.mp.host.mp.contract.response.groupagreement;

import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupCustomAgreementDTO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团用户协议编辑响应
 */
@Data
@Schema(description = "集团用户协议编辑响应")
public class GroupUserAgreementEditResponse {

    @Schema(description = "用户协议")
    private GroupUserAgreementDTO userAgreement;

    @Schema(description = "集团自定义协议列表")
    private List<GroupCustomAgreementDTO> groupCustomAgreementList;

    @Schema(description = "处理人")
    private String handleUser;

    @Schema(description = "集团ID")
    private Long groupId;
}
