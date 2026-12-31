package com.jd.paas.custom.pojo.mongo.formatcontent;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 业态组图项
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FormatImageGroupItem")
public class FormatImageGroupItem extends BaseEntity {

    /**
     * 组图模块ID
     */
    @Field("ImageGroupId")
    private Long imageGroupId;

    /**
     * 缩略图地址
     */
    @Field("ThumbnailUrl")
    private String thumbnailUrl;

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
