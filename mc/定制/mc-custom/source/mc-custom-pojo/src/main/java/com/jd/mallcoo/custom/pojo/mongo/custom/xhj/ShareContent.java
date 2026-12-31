package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-06-25
 */
public class ShareContent {
    /**
     * 标题
     */
    @Field("Title")
    private String title;
    /**
     * 图片
     */
    @Field("Image")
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
