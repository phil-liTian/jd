package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * APP广告
 */
@Data
@Document(collection = "APPAdvertisement")
public class APPAdvertisement implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * APP信息ID
     */
    @Field("ProjectAppID")
    private Long projectAppID;

    /**
     * APP广告名称
     */
    @Field("AdvertisementName")
    private String advertisementName;

    /**
     * 广告类型
     */
    @Field("AdvertisementType")
    private Integer advertisementType;

    /**
     * 上线时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 下线时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 动画效果
     */
    @Field("AnimationEffects")
    private Integer animationEffects;

    /**
     * 跳转地址组件ID
     */
    @Field("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 跳转地址
     */
    @Field("Url")
    private String url;

    /**
     * 广告图
     */
    @Field("AdvertisementPhoto")
    private String advertisementPhoto;

    /**
     * 背景图片
     */
    @Field("BGColor")
    private String bgColor;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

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

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}