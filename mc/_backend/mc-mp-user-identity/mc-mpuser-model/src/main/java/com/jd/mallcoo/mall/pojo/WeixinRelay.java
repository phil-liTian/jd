package com.jd.mallcoo.mall.pojo;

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
    @Field("Photo")
    private String photo;

    /**
     * 转发标题
     */
    @Field("Title")
    private String title;

    /**
     * 转发内容
     */
    @Field("Content")
    private String content;
}
