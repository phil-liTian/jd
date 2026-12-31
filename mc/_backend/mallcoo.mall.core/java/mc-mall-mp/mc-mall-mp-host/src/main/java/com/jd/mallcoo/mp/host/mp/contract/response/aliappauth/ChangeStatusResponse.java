package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改状态响应
 * 对应 .NET AliAppAuthController.ChangeStatus 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "修改状态响应")
public class ChangeStatusResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;
}