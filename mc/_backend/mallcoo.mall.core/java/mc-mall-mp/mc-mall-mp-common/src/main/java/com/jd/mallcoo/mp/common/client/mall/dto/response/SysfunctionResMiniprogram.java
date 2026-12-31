package com.jd.mallcoo.mp.common.client.mall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 小程序配置
 * 对应 C#: Mc.Mall.Service.ContractModel.SysfunctionResMiniprogram
 */
@Data
@Accessors(chain = true)
public class SysfunctionResMiniprogram {

    @JsonProperty("AppID")
    private String appID;

    @JsonProperty("Path")
    private String path;

    @JsonProperty("ExtraData")
    private String extraData;
}
