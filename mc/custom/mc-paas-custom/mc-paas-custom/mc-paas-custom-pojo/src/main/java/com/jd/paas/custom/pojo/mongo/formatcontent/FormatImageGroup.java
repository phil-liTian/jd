package com.jd.paas.custom.pojo.mongo.formatcontent;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 业态组图模块
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FormatImageGroup")
public class FormatImageGroup extends BaseEntity {

    /**
     * 业态内容ID
     */
    @Field("FormatContentId")
    private Long formatContentId;

    /**
     * 模块名称
     */
    @Field("ModuleName")
    private String moduleName;

    /**
     * 轮播时长(秒)
     */
    @Field("CarouselDuration")
    private Integer carouselDuration;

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
