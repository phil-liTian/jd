package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 图形验证码图形表
 */
@Data
@Document(collection = "VCodeImage")
public class VCodeImage implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    

    /**
     * 验证码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 图形验证码图片
     */
    @Field("Image")
    private String image;
}
