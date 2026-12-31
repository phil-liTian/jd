package com.jd.mallcoo.mp.host.mp.contract.response.agreement;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户协议列表视图响应
 */
@Data
@Schema(description = "用户协议列表视图响应")
public class UserAgreementListViewResponse {

    @Schema(description = "分页数据")
    private Pager<UserAgreementDto> pager;
}
