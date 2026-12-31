package com.jd.mallcoo.mp.mp.contract.response.account;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "获取微信二维码响应")
public class GetWeixinModel {

    @Schema(description = "二维码URL")
    private String url;
}
