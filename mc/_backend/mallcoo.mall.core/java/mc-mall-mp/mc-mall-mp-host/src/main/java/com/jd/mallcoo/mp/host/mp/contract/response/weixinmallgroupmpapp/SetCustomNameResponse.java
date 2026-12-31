package com.jd.mallcoo.mp.host.mp.contract.response.weixinmallgroupmpapp;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置公众号自定义名称响应
 * 对应 .NET WeixinMallGroupMpAppController.SetCustomName 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设置公众号自定义名称响应")
public class SetCustomNameResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long mgroupId;

    @Schema(description = "公众号ID")
    private String appId;

    @Schema(description = "自定义名称")
    private String customName;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
