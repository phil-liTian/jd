package com.jd.mallcoo.mp.common.client.mall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 自定义链接
 * 对应 C#: Mc.Mall.Service.ContractModel.CustomizeUrl
 */
@Data
@Accessors(chain = true)
public class CustomizeUrl {

    @JsonProperty("CustomUrlType")
    private Integer customUrlType;

    @JsonProperty("AppID")
    private String appID;

    @JsonProperty("Path")
    private String path;

    @JsonProperty("ExtraData")
    private String extraData;
}
