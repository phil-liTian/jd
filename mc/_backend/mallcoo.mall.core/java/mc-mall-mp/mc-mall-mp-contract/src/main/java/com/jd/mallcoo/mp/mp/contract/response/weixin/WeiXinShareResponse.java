package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享响应DTO
 */
@Data
@Schema(description = "微信分享响应")
public class WeiXinShareResponse {

    @Schema(description = "微信转发信息")
    private WeixinRelayDto weixinRelay;

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;
}
