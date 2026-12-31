package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRMessageContent;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRTemplateMessage;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * PQR场景 DTO
 */
@Data
public class PQRSceneDTO {

    @JsonProperty("ID")
    private String id;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("MallName")
    private String mallName;

    @JsonProperty("Scene")
    private String scene;

    @JsonProperty("BusinessType")
    private Integer businessType;

    @JsonProperty("BusinessTypeDesc")
    private String businessTypeDesc;

    @JsonProperty("Desc")
    private String desc;

    @JsonProperty("ReplyTitle")
    private String replyTitle;

    @JsonProperty("ReplyContent")
    private String replyContent;

    @JsonProperty("ReplyPhoto")
    private String replyPhoto;

    @JsonProperty("ReplyType")
    private Integer replyType;

    @JsonProperty("ReplyTypeDesc")
    private String replyTypeDesc;

    @JsonProperty("URL")
    private String url;

    @JsonProperty("Remarks")
    private String remarks;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("StatusDesc")
    private String statusDesc;

    @JsonProperty("Creator")
    private String creator;

    @JsonProperty("CreatorID")
    private Long creatorID;

    @JsonProperty("Updator")
    private String updator;

    @JsonProperty("UpdatorID")
    private Long updatorID;

    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @JsonProperty("ActivityID")
    private Long activityID;

    @JsonProperty("ActivityName")
    private String activityName;

    @JsonProperty("ActivityStartTime")
    private LocalDateTime activityStartTime;

    @JsonProperty("ActivityEndTime")
    private LocalDateTime activityEndTime;

    @JsonProperty("ActivityType")
    private Integer activityType;

    @JsonProperty("ActivityTypeDesc")
    private String activityTypeDesc;

    @JsonProperty("WeAppID")
    private String weAppID;

    @JsonProperty("WeAppName")
    private String weAppName;

    @JsonProperty("WeAppType")
    private Integer weAppType;

    @JsonProperty("WeAppTypeDesc")
    private String weAppTypeDesc;

    @JsonProperty("OpenModeType")
    private Integer openModeType;

    @JsonProperty("ArticleRefID")
    private Long articleRefID;

    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    @JsonProperty("QrCodeStatus")
    private Integer qrCodeStatus;

    @JsonProperty("LocationList")
    private List<String> locationList;

    @JsonProperty("ShopIDList")
    private List<Long> shopIDList;

    @JsonProperty("PQRType")
    private Integer pqrType;

    @JsonProperty("AppletMsgType")
    private Integer appletMsgType;

    @JsonProperty("TemplateMessage")
    private PQRTemplateMessageDto templateMessage;

    @JsonProperty("MessageContent")
    private PQRMessageContentDto messageContent;
}