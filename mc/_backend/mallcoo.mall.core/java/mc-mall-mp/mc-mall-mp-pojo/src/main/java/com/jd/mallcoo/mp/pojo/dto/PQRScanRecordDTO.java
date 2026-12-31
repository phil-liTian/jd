package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * PQRScanRecord DTO
 */
@Data
public class PQRScanRecordDTO {

    @JsonProperty("ID")
    private String id;

    @JsonProperty("BusinessType")
    private Integer businessType;

    @JsonProperty("BusinessTypeDesc")
    private String businessTypeDesc;

    @JsonProperty("SceneID")
    private String sceneID;

    @JsonProperty("Scene")
    private String scene;

    @JsonProperty("PQRID")
    private String pqrid;

    @JsonProperty("Location")
    private String location;

    @JsonProperty("LocationID")
    private Long locationID;

    @JsonProperty("ActivityType")
    private Integer activityType;

    @JsonProperty("ActivityTypeDesc")
    private String activityTypeDesc;

    @JsonProperty("ActivityID")
    private Long activityID;

    @JsonProperty("ActivityName")
    private String activityName;

    @JsonProperty("ActivityContent")
    private String activityContent;

    @JsonProperty("ActivityStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityStartTime;

    @JsonProperty("ActivityEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityEndTime;

    @JsonProperty("UID")
    private Long uid;

    @JsonProperty("OpenID")
    private String openID;

    @JsonProperty("MiniProgramOpenID")
    private String miniProgramOpenID;

    @JsonProperty("IsFirstTime")
    private Boolean isFirstTime;

    @JsonProperty("MallCardID")
    private Long mallCardID;

    @JsonProperty("CardID")
    private String cardID;

    @JsonProperty("CardNo")
    private String cardNo;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("MallName")
    private String mallName;

    @JsonProperty("ShopID")
    private Long shopID;

    @JsonProperty("StatisticType")
    private Integer statisticType;

    @JsonProperty("StatisticTypeDesc")
    private String statisticTypeDesc;

    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;
}