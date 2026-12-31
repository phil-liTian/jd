package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 事件埋点模型类，继承自 BaseTrack。
 * <p>用于记录用户的事件行为埋点数据。</p>
 */
@Data
public class TrackEvent extends BaseTrack {

    /**
     * 图标 URL
     */
    @JsonProperty("IconUrl")
    private String IconUrl;

    /**
     * 图标名称
     */
    @JsonProperty("IconName")
    private String IconName;

    /**
     * 自定义标记
     */
    @JsonProperty("Cmrk")
    private String Cmrk;
}
