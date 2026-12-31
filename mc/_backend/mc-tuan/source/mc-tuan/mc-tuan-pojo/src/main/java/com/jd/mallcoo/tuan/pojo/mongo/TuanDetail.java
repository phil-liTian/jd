package com.jd.mallcoo.tuan.pojo.mongo;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 团购详情
 */
@Data
@Document(collection = "TuanDetail")
public class TuanDetail {

    /**
     * 主键
     */
    @Id
    private long id;

    /**
     * 详情
     */
    @Field("Detail")
    private String detail;

    /**
     * 购买须知
     */
    @Field("Readme")
    private String readme;

    /**
     * 分享图片
     */
    @Field("SharePicture")
    private String sharePicture;

    /**
     * 分享标题
     */
    @Field("ShareTitle")
    private String shareTitle;

    /**
     * 分享内容
     */
    @Field("ShareContent")
    private String shareContent;

    /**
     * H5分享图
     */
    @Field("HSharePicture")
    private String hSharePicture;

    /**
     * H5分享标题
     */
    @Field("HShareTitle")
    private String hShareTitle;

    /**
     * H5分享内容
     */
    @Field("HShareContent")
    private String hShareContent;
}