package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 微信小程序V2模型
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Accessors(chain = true)
@Schema(description = "微信小程序模型")
public class WxMiniAppModelV2 {

    @Schema(description = "名称")
    private String name;

    @Schema(description = "AppID")
    private String appId;

    @Schema(description = "版本")
    private String version;

    @Schema(description = "是否可跳转")
    private Boolean isCanJump;

    @Schema(description = "小程序ID")
    private Long miniId;

    @Schema(description = "小程序类型")
    private Integer liteAppType;
}
