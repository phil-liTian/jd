package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 营销活动 DTO
 */
@Data
public class PromotionDTO {

    @JsonProperty("ID")
    private Long id;

    @JsonProperty("MallID")
    private Long mallID;

    @JsonProperty("MallName")
    private String mallName;

    @JsonProperty("UsedForType")
    private Integer usedForType;

    @JsonProperty("UsedForTypeDesc")
    private String usedForTypeDesc;

    @JsonProperty("CategoryID")
    private Long categoryID;

    @JsonProperty("CategoryName")
    private String categoryName;

    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    @JsonProperty("SubCategoryName")
    private String subCategoryName;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("SubTitle")
    private String subTitle;

    @JsonProperty("Pact")
    private String pact;

    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    @JsonProperty("EndTime")
    private LocalDateTime endTime;

    @JsonProperty("ShowStartTime")
    private LocalDateTime showStartTime;

    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    @JsonProperty("PublishStartTime")
    private LocalDateTime publishStartTime;

    @JsonProperty("PublishEndTime")
    private LocalDateTime publishEndTime;

    @JsonProperty("Rank")
    private Integer rank;

    @JsonProperty("IsNeedSign")
    private Boolean isNeedSign;

    @JsonProperty("SignStartTime")
    private LocalDateTime signStartTime;

    @JsonProperty("SignEndTime")
    private LocalDateTime signEndTime;

    @JsonProperty("IsNeedAudit")
    private Boolean isNeedAudit;

    @JsonProperty("IsMerchantCreation")
    private Boolean isMerchantCreation;

    @JsonProperty("IsValid")
    private Boolean isValid;

    @JsonProperty("IsShowInList")
    private Boolean isShowInList;

    @JsonProperty("NotShowInList")
    private Boolean notShowInList;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("StatusDesc")
    private String statusDesc;

    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @JsonProperty("Creator")
    private String creator;

    @JsonProperty("CreatorID")
    private Long creatorID;

    @JsonProperty("Updater")
    private String updater;

    @JsonProperty("UpdaterID")
    private Long updaterID;

    @JsonProperty("Verson")
    private Integer verson;
}