package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing
 * @date 2022-12-25
 * @description
 */
public class RecommendArticleRequest extends BaseMallIDRequest {
    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    @ApiModelProperty(name = "ChannelId",value = "塘Id")
    private Long channelId;

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }
}
