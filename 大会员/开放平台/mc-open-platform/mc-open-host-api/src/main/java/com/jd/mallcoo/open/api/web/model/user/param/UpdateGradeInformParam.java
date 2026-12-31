package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;

/**
 * 会员等级变更通知参数
 */
@Data
public class UpdateGradeInformParam {
    /**
     * 第三方会员ID（crm会员ID）
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 变更前卡等级（卡代码）
     */
    @JsonProperty("BeforeCardCode")
    private String beforeCardCode;

    /**
     * 变更后卡等级（卡代码）
     */
    @JsonProperty("AfterCardCode")
    private String afterCardCode;

    /**
     * 变更类型（0为升级，1为降级）
     */
    @JsonProperty("ChangeType")
    private Integer changeType;

    /**
     * 变更时间
     */
    @JsonProperty("ChangeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date changeTime;

    /**
     * 变更备注
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 升降级规则ID
     */
    @JsonProperty("GradeChangeRuleID")
    private Long gradeChangeRuleID;

    /**
     * 升降级变更类型：1代表自动升降级，2代表手工调整
     */
    @JsonProperty("GradeChangeType")
    private Integer gradeChangeType;

    /**
     * 等级变更记录ID
     */
    @JsonProperty("GradeChangeID")
    private String gradeChangeID;

    /**
     * 触发升级商场ID
     */
    @JsonProperty("TriggerMallID")
    private Long triggerMallID;

    /**
     * 是否发送消息
     */
    @JsonProperty("IsMessageSwitch")
    private Boolean isMessageSwitch;

    /**
     * 发送时间（格式是：yyyy-MM-dd HH:mm:ss）
     */
    @JsonProperty("SendTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date sendTime;

    /**
     * 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
     */
    @JsonProperty("BusinessType")
    private Integer businessType;

    /**
     * 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
     */
    @JsonProperty("BusinessName")
    private String businessName;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
     */
    @JsonProperty("BusinessParameter")
    private String businessParameter;
}
