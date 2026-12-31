package com.jd.mallcoo.mp.host.mp.contract.response.ics;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 更新账号状态响应
 * 对应 .NET IcsController.UpdateAccountStatus 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "更新账号状态响应")
public class UpdateAccountStatusResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "账号ID")
    private Long accountId;

    @Schema(description = "账号状态")
    private Integer status;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
