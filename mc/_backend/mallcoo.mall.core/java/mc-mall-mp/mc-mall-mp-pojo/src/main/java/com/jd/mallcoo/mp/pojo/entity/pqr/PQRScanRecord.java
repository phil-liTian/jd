package com.jd.mallcoo.mp.pojo.entity.pqr;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 带参二维码-扫码记录
 */
@Data
@Document(collection = "PQRScanRecord")
public class PQRScanRecord implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 业务类型
     */
    @Field("BusinessType")
    private Integer businessType;

    /**
     * 二维码使用场景ID（商场入口处；大厅；中庭等）
     */
    @Field("SceneID")
    private String sceneID;

    /**
     * 二维码使用场景（商场入口处；大厅；中庭等）
     */
    @Field("Scene")
    private String scene;

    /**
     * 系统自动生成（唯一，以PQR为前缀13位），用于获取微信Ticket PQR+GUID
     */
    @Field("PQRID")
    private String pqrid;

    /**
     * 投放点、商家名称（商场入口处；大厅；中庭等）
     */
    @Field("Location")
    private String location;

    /**
     * 投放点ID
     */
    @Field("LocationID")
    private Long locationID;

    /**
     * 活动类型（现有业务）
     */
    @Field("ActivityType")
    private Integer activityType;

    /**
     * 活动ID（现有业务）
     */
    @Field("ActivityID")
    private Long activityID;

    /**
     * 活动名称（现有业务）
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 活动内容（现有业务）
     */
    @Field("ActivityContent")
    private String activityContent;

    /**
     * 活动开始时间（现有业务）
     */
    @Field("ActivityStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityStartTime;

    /**
     * 活动结束（现有业务）
     */
    @Field("ActivityEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityEndTime;

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 微信OpenID
     */
    @Field("OpenID")
    private String openID;

    /**
     * 小程序OpenID
     */
    @Field("MiniProgramOpenID")
    private String miniProgramOpenID;

    /**
     * 是否是第一次关注
     */
    @Field("IsFirstTime")
    private Boolean isFirstTime;

    /**
     * 关联MallCard表
     */
    @Field("MallCardID")
    private Long mallCardID;

    /**
     * 卡ID
     */
    @Field("CardID")
    private String cardID;

    /**
     * 卡No
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场
     */
    @Field("MallName")
    private String mallName;

    /**
     * 投放商家
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 统计类型(1:链接，2:扫码)
     */
    @Field("StatisticType")
    private Integer statisticType;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;
}