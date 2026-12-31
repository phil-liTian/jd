package com.jd.mallcoo.mp.pojo.entity.common;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 微信分享
 */
@Data
public class WeixinRelay {

    /**
     * 分享图片
     */
    @JsonProperty("Photo")
    @Field("Photo")
    private String photo;

    /**
     * 转发标题
     */
    @JsonProperty("Title")
    @Field("Title")
    private String title;

    /**
     * 转发内容
     */
    @JsonProperty("Content")
    @Field("Content")
    private String content;
}
