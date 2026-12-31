package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 图片信息
 */
@Data
public class Photo implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 图片相对路径
     */
    @Field("Url")
    private String url;

    /**
     * 图片宽度
     */
    @Field("Width")
    private Integer width;

    /**
     * 图片高度
     */
    @Field("Height")
    private Integer height;
}
