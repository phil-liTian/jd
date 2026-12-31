package com.jd.mallcoo.mp.pojo.entity.pqr;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 消息内容【小程序卡片、文本消息内容】
 */
@Data
public class PQRMessageContent {

    /**
     * 标题
     */
    @Field("Title")
    private String title;

    /**
     * 图片
     */
    @Field("ImgUrl")
    private String imgUrl;

    /**
     * 内容
     */
    @Field("Content")
    private String content;
}