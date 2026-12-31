package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 小程序埋点模型类，继承自 BaseTrack。
 * <p>用于记录小程序的全局事件埋点数据。</p>
 */
@Data
public class TrackMini extends BaseTrack {

    /**
     * 小程序全局事件
     * <p>包括：小程序启动、小程序显示、小程序进入后台、小程序分享等。</p>
     */
    @JsonProperty("GlobalEvent")
    private Integer GlobalEvent;
}
