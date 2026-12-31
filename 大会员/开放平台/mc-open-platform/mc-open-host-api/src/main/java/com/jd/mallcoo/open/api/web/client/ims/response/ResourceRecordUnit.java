package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 资源记录单元
 */
@Data
public class ResourceRecordUnit {
    private String eventSerialNo;
    private Long projectId;
    private Long groupProjectID;
    private String projectName;
    private Long userId;
    private String userCardId;
    private String userCardLevelName;
    private String mobile;
    private String name;
    private Long planId;
    private String planName;
    private String eventType;
    private String[] planSelectedResources;
    private Double totalAmount;
    private List<EventRecordUnit> eventRecords;
    private List<SendCouponUnit> coupons;
    private SendLotteryChanceUnit lotteryChance;
    private List<SendReachedChanceUnit> reachedChance;
    private List<SendGroupBuyChanceUnit> groupBuyChance;
    private Double bonus;
    private String refID;
    private Integer bonusAction;
    private Date createTime;
    private Date eventTime;
    private Date realEventTime;
}