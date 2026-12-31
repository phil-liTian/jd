package com.jd.mallcoo.mp.host.mp.contract.response.ics;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除智能客服账号响应
 * 对应 .NET IcsController.DeleteIcsAccount 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "删除智能客服账号响应")
public class DeleteIcsAccountResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "账号ID")
    private Long accountId;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
