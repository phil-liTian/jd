package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class RecordCountDto {
    /**
     * 已分享的数量
     */
    @JsonProperty(value = "ShareCount")
    @ApiModelProperty(value = "已分享的数量",name = "ShareCount")
    private long shareCount;
    /**
     * 已核销的数量
     */
    @JsonProperty(value = "UseCount")
    @ApiModelProperty(value = "已核销的数量",name = "UseCount")
    private long useCount;

    public long getShareCount() {
        return shareCount;
    }

    public void setShareCount(long shareCount) {
        this.shareCount = shareCount;
    }

    public long getUseCount() {
        return useCount;
    }

    public void setUseCount(long useCount) {
        this.useCount = useCount;
    }
}
