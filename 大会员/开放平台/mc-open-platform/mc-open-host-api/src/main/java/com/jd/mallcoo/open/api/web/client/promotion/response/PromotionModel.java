package com.jd.mallcoo.open.api.web.client.promotion.response;

import lombok.Data;

import java.util.Date;

/**
 * 促销模型
 */
@Data
public class PromotionModel {
    private Long id;
    private String name;
    private String subTitle;
    private String photo;
    private String article;
    private String pact;
    private Date startTime;
    private Date endTime;
    private Date showStartTime;
    private Date showEndTime;
    private Long categoryID;
    private Long subCategoryID;
    private Integer rank;
    private Date createTime;
    private Integer state;
    private Boolean isNeedSign;
    private Boolean isAudit;
    private Date signStartTime;
    private Date signEndTime;
    private Boolean isDeductionBonus;
    private Integer deductionBonus;
    private Integer totalCountLimit;
    private Boolean isBindMobile;
    private Boolean isNeedCardType;
    private Boolean isAllCardType;
    private String mallCardTypeName;
}