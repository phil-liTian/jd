package com.jd.mallcoo.mp.mp.contract.response.cmbchina;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 招商银行授权信息页面响应DTO
 * 对应 .NET CmbchinaController.AuthInfo 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "招商银行授权信息页面响应")
public class AuthInfoResponse {

    @Schema(description = "视图名称")
    private String view;

}
