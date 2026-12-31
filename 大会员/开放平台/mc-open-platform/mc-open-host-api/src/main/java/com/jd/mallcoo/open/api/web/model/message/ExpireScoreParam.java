package com.jd.mallcoo.open.api.web.model.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 积分过期提醒参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ExpireScoreParam {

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
     * 过期时间当天将要过期的积分总值
     */
    @JsonProperty("CurExpireScore")
    private Double curExpireScore;

    /**
     * 在过期时间前要过期的总积分
     */
    @JsonProperty("TotalExpireScore")
    private Double totalExpireScore;

    /**
     * 过期时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("ExpireTime")
    private Date expireTime;

    /**
     * 消息发送时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("SendTime")
    private Date sendTime;
}
