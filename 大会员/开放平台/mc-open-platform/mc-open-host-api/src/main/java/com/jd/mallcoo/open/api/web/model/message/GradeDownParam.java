package com.jd.mallcoo.open.api.web.model.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 会员降级提醒参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GradeDownParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 当前等级
     */
    @JsonProperty("CurrentGrade")
    private String currentGrade;

    /**
     * 目标等级
     */
    @JsonProperty("TargetGrade")
    private String targetGrade;

    /**
     * 降级时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("GradeDownTime")
    private Date gradeDownTime;

    /**
     * 降级规则描述
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 降级条件值
     */
    @JsonProperty("ConditionValue")
    private String conditionValue;

    /**
     * 当前进度值
     */
    @JsonProperty("CurrentValue")
    private String currentValue;

    /**
     * 消息发送时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("SendTime")
    private Date sendTime;
}
