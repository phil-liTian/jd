package com.jd.mallcoo.mp.pojo.entity.pqr;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 带参二维码-场景
 */
@Data
@Document(collection = "PQRScene")
public class PQRScene implements IEntity<String> {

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
     * 二维码使用场景（商场入口处；大厅；中庭等）
     */
    @Field("Scene")
    private String scene;

    /**
     * 打开方式
     */
    @Field("OpenModeType")
    private Integer openModeType;

    /**
     * 1部分成功 2发布成功
     */
    @Field("QrCodeStatus")
    private Integer qrCodeStatus;

    /**
     * 投放点（商场入口处；大厅；中庭等）
     */
    @Field("LocationList")
    private List<String> locationList;

    /**
     * 回复类型（1：文本；2：图文；3：多图文）
     */
    @Field("ReplyType")
    private Integer replyType;

    /**
     * 回复内容（标题）
     */
    @Field("ReplyTitle")
    private String replyTitle;

    /**
     * 回复内容（文本）
     */
    @Field("ReplyContent")
    private String replyContent;

    /**
     * 回复内容（图片）
     */
    @Field("ReplyPhoto")
    private String replyPhoto;

    /**
     * 关联素材ID（图文）
     */
    @Field("ArticleRefID")
    private Long articleRefID;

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
     * 活动开始时间（现有业务）
     */
    @Field("ActivityStartTime")
    private LocalDateTime activityStartTime;

    /**
     * 活动结束（现有业务）
     */
    @Field("ActivityEndTime")
    private LocalDateTime activityEndTime;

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
    @Field("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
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

    /**
     * 跳转url
     */
    @Field("URL")
    private String url;

    /**
     * 备注
     */
    @Field("Remarks")
    private String remarks;

    /**
     * 带参二维码类型(1:普通带参二维码；2：小程序)
     */
    @Field("PQRType")
    private Integer pqrType;

    /**
     * 小程序消息类型
     */
    @Field("AppletMsgType")
    private Integer appletMsgType;

    /**
     * 小程序类型：0|猫酷小程序，1|第三方小程序
     */
    @Field("WeAppType")
    private Integer weAppType;

    /**
     * 小程序ID
     */
    @Field("WeAppID")
    private String weAppID;

    /**
     * 小程序名称
     */
    @Field("WeAppName")
    private String weAppName;

    /**
     * 跳转链接id
     */
    @Field("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 模板消息内容
     */
    @Field("TemplateMessage")
    private PQRTemplateMessage templateMessage;

    /**
     * 消息内容【小程序卡片、文本消息内容】
     */
    @Field("MessageContent")
    private PQRMessageContent messageContent;
}