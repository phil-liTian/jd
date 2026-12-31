package com.jd.paas.custom.pojo.mongo.formatcontent;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 业态内容
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FormatContent")
public class FormatContent extends BaseEntity {

    /**
     * 主标题
     */
    @Field("MainTitle")
    private String mainTitle;

    /**
     * 背景图
     */
    @Field("BackgroundImage")
    private String backgroundImage;

    /**
     * 简介标题
     */
    @Field("IntroTitle")
    private String introTitle;

    /**
     * 简介说明
     */
    @Field("IntroDescription")
    private String introDescription;

    /**
     * 数据状态
     */
    @Field("Status")
    private Integer status;
}
