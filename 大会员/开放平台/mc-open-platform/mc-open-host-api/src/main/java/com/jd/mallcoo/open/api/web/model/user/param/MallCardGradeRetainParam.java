package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;

/**
 * 会员保级事件参数
 */
@Data
public class MallCardGradeRetainParam {
    /**
     * 第三方关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 当前会员卡Code
     */
    @JsonProperty("CurCardCode")
    private String curCardCode;

    /**
     * 当前卡等级名称
     */
    @JsonProperty("CurCardTitle")
    private String curCardTitle;

    /**
     * 目标会员卡Code
     */
    @JsonProperty("TargetCardCode")
    private String targetCardCode;

    /**
     * 目标卡等级名称
     */
    @JsonProperty("TargetCardTitle")
    private String targetCardTitle;

    /**
     * 保级时间
     */
    @JsonProperty("ExecutionTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date executionTime;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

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
}
