package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享请求DTO
 */
@Data
@Schema(description = "微信分享请求")
public class WeiXinShareRequest {

    @Schema(description = "微信转发JSON字符串")
    private String weixinRelay;
}
