package com.jd.paas.custom.pojo.mongo.homepage;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 顶部轮播图配置
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "TopBanner")
public class TopBanner extends BaseEntity {

    /**
     * 缩略图地址
     */
    @Field("ThumbnailUrl")
    private String thumbnailUrl;

    /**
     * 主标题(20字以内)
     */
    @Field("MainTitle")
    private String mainTitle;

    /**
     * 副标题(50字以内)
     */
    @Field("SubTitle")
    private String subTitle;

    /**
     * 打开内容类型: 0-无, 1-自定义链接, 2-小程序跳转
     */
    @Field("ContentType")
    private Integer contentType;

    /**
     * 链接地址
     */
    @Field("ContentLink")
    private String contentLink;

    /**
     * 小程序配置（JSON字符串）
     */
    @Field("MiniProgramConfig")
    private String miniProgramConfig;

    /**
     * 位置顺序
     */
    @Field("SortOrder")
    private Integer sortOrder;

    /**
     * 数据状态
     */
    @Field("Status")
    private Integer status;
}
