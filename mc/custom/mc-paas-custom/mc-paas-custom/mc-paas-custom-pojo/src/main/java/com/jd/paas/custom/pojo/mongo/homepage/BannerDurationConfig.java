package com.jd.paas.custom.pojo.mongo.homepage;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 轮播图时长配置
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "BannerDurationConfig")
public class BannerDurationConfig extends BaseEntity {

    /**
     * 首页顶部轮播图轮播时长(秒)
     */
    @Field("TopBannerDuration")
    private Integer topBannerDuration;

    /**
     * 首页腰部轮播图轮播时长(秒)
     */
    @Field("MiddleBannerDuration")
    private Integer middleBannerDuration;

    /**
     * 数据状态
     */
    @Field("Status")
    private Integer status;
}
