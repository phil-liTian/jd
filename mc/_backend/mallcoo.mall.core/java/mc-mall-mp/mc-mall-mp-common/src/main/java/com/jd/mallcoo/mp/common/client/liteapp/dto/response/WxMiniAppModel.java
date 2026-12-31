package com.jd.mallcoo.mp.common.client.liteapp.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 微信小程序模型
 * 对应 C#: WxMiniAppModel
 */
@Data
@Accessors(chain = true)
public class WxMiniAppModel {

    @JsonProperty("Name")
    private String name;

    @JsonProperty("AppID")
    private String appID;

    @JsonProperty("Version")
    private String version;

    @JsonProperty("IsCanJump")
    private Boolean isCanJump;

    @JsonProperty("MiniId")
    private Long miniId;

    @JsonProperty("LiteAppType")
    private Integer liteAppType;
}