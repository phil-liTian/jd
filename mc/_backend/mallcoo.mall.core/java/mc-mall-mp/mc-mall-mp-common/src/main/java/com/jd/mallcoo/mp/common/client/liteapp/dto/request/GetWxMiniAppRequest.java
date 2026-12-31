package com.jd.mallcoo.mp.common.client.liteapp.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取微信小程序列表请求
 * 对应 C#: GetWxMiniAppRequest
 */
@Data
@Accessors(chain = true)
public class GetWxMiniAppRequest {
    
    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallId;
    
    /** 是否已发布 */
    @JsonProperty("IsPublish")
    private Boolean isPublish;
}