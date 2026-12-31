package com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-06-25
 */
public class ShareContentDto {
    /**
     * 标题
     */
    @JsonProperty("Title")
    private String title;
    /**
     * 图片
     */
    @JsonProperty("Image")
    private String image;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }
}
