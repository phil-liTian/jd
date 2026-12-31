package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

/**
 * 会员保级事件请求
 */
@Data
public class MallCardGradeRetainRequest {
    /** 商场ID */
    private Long mallID;
    /** 第三方关联ID */
    private String refID;
    /** 当前会员卡Code */
    private String curCardCode;
    /** 当前卡等级名称 */
    private String curCardTitle;
    /** 目标会员卡Code */
    private String targetCardCode;
    /** 目标卡等级名称 */
    private String targetCardTitle;
    /** 保级时间 */
    private Date executionTime;
    /** 备注 */
    private String remark;
    /** 是否发送消息 */
    private Boolean isMessageSwitch;
    /** 发送时间 */
    private Date sendTime;
}
