package com.jd.mallcoo.open.api.web.model.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.math.BigDecimal;
import java.util.Date;

/**
 * 会员积分变更参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ChangeScoreParam {

    /**
     * 消息类型
     */
    @JsonProperty("MessageType")
    private Integer messageType;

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
     * 当前积分
     */
    @JsonProperty("CurScore")
    private BigDecimal curScore;

    /**
     * 变动积分
     */
    @JsonProperty("ChangeScore")
    private BigDecimal changeScore;

    /**
     * 变动时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("ChangeTime")
    private Date changeTime;

    /**
     * 积分事件
     */
    @JsonProperty("ScoreEvent")
    private String scoreEvent;

    /**
     * 消息发送时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("SendTime")
    private Date sendTime;

    /**
     * 变更备注
     */
    @JsonProperty("ChangeRemark")
    private String changeRemark;
}
