package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalTime;

/**
 * 消息提醒时间配置
 */
@Data
public class MsgTime {

    /**
     * 提前时间
     */
    @JsonProperty("Ahead")
    private int ahead;

    /**
     * 具体通知时间（时分秒）
     */
    @JsonProperty("NoticeTime")
    private LocalTime noticeTime;
}