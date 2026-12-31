package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ISysfunctionRes;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 图文内容
 */
@Data
public class Content implements ISysfunctionRes {

    /**
     * 标题
     */
    @Field("Title")
    @JsonProperty("Title")
    private String title;

    /**
     * 数据标题
     */
    @Field("Data_Title")
    @JsonProperty("Data_Title")
    private String dataTitle;

    /**
     * 副标题
     */
    @Field("SubTitle")
    @JsonProperty("SubTitle")
    private String subTitle;

    /**
     * 备注
     */
    @Field("Remark")
    @JsonProperty("Remark")
    private String remark;

    /**
     * 图片
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 图片（宽）
     */
    @Field("Width")
    @JsonProperty("Width")
    private Integer width;

    /**
     * 图片（高）
     */
    @Field("Height")
    @JsonProperty("Height")
    private Integer height;

    /**
     * C端展现展现的图片宽
     */
    @Field("DisplayWidth")
    @JsonProperty("DisplayWidth")
    private Integer displayWidth;

    /**
     * C端展现展现的图片高
     */
    @Field("DisplayHeight")
    @JsonProperty("DisplayHeight")
    private Integer displayHeight;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * 链接URL
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 打开方式
     *
     * <p>枚举类型: MSysfunctionList</p>
     */
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;

    /**
     * 活动开始时间
     */
    @Field("StartTime")
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @Field("EndTime")
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 倒计时结束时间
     */
    @Field("CountDownTime")
    @JsonProperty("CountDownTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime countDownTime;
}
