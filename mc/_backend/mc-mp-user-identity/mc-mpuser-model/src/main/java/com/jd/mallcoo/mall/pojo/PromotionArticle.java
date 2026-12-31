package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 活动图文
 */
@Data
public class PromotionArticle {

    /**
     * 图文内容
     */
    @Field("Desc")
    private String desc;

    /**
     * 图片地址
     */
    @Field("ImgUrl")
    private String imgUrl;
}
