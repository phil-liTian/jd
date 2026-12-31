package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 微信图文
 */
@Data
public class WeixinArticle {

    /**
     * 关联表的id
     */
    @Field("RefID")
    private Long refID;

    /**
     * 目标页类型
     * <p>枚举类型: TargetPageType</p>
     */
    @Field("TargetPageType")
    private Integer targetPageType;

    /**
     * 活动类型
     * <p>枚举类型: ActivityType</p>
     */
    @Field("Type")
    private Integer type;

    /**
     * 活动优惠一级分类ID
     */
    @Field("CategoryID")
    private Long categoryID;

    /**
     * 活动优惠二级分类ID
     */
    @Field("SubCategoryID")
    private Long subCategoryID;

    /**
     * 缩略图
     */
    @Field("Thumb")
    private String thumb;

    /**
     * 商家ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 内容
     */
    @Field("Content")
    private String content;

    /**
     * 微信素材id
     */
    @Field("MpArticleID")
    private String mpArticleID;

    /**
     * 微信地址
     */
    @Field("MpArticleUrl")
    private String mpArticleUrl;

    /**
     * 摘要（微信素材管理）
     */
    @Field("Abstract")
    private String abstracts;

    /**
     * 标题
     */
    @Field("Title")
    private String title;

    /**
     * 摘要
     */
    @Field("Description")
    private String description;

    /**
     * 图片地址
     */
    @Field("PicUrl")
    private String picUrl;

    /**
     * 跳转到url
     */
    @Field("Url")
    private String url;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    public WeixinArticle() {
        this.createTime = LocalDateTime.now();
    }
}
