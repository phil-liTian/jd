package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class HasUploadVideoRequest extends IdRequest {
    @JsonProperty(value = "HasUploadVideo")
    private boolean hasUploadVideo;

    public boolean isHasUploadVideo() {
        return hasUploadVideo;
    }

    public void setHasUploadVideo(boolean hasUploadVideo) {
        this.hasUploadVideo = hasUploadVideo;
    }
}
