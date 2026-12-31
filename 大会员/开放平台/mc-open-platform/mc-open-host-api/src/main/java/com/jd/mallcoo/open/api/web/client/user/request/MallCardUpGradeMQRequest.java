package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

/**
 * 会员升级MQ请求
 */
@Data
public class MallCardUpGradeMQRequest {
    /** 商场ID */
    private Long mallID;
    /** 第三方CRM会员关联ID */
    private String refID_get;
    /** 变更前卡等级 */
    private String beforeGradeID;
    /** 变更后卡等级 */
    private String afterGradeID;
    /** 等级变更类型 0升级 1降级 */
    private Integer gradeType;
    /** 等级变更时间 */
    private Date gradeChangeTime;
    /** 描述 */
    private String desc;
    /** 升降级规则ID */
    private Long gradeChangeRuleID;
    /** 升降级变更类型 1自动 2手工 */
    private Integer gradeChangeType;
    /** 等级变更记录ID */
    private String gradeChangeID;
    /** 触发升级商场ID */
    private Long triggerMallID;
    /** 是否发送消息 */
    private Boolean isMessageSwitch;
    /** 发送时间 */
    private Date sendTime;
    /** 业务名称 */
    private String businessName;
    /** 业务参数 */
    private String businessParameter;
    /** 业务类型 */
    private Integer businessType;
}
