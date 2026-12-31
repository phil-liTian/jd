package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 页面埋点模型类，继承自 BaseTrack。
 * <p>用于记录页面访问相关的埋点数据。</p>
 */
@Data
public class TrackPage extends BaseTrack {

    /**
     * 页面路径
     */
    @JsonProperty("Path")
    private String Path;

    /**
     * 上一页访问时间
     */
    @JsonProperty("PrePageVisitTime")
    private String PrePageVisitTime;
}
