package com.jd.mallcoo.tuan.common.task;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 任务定时配置
 */
@Accessors(chain = true)
@Data
public class TaskTimerConfig {
    /**
     * 关键字
     */
    @JsonProperty("Key")
    private String key;

    /**
     * 失败重试间隔，单位秒
     */
    @JsonProperty("RetryInterval")
    private int retryInterval;

    /**
     * 首次执行延迟，单位秒
     */
    @JsonProperty("Delay")
    private int delay;

    /**
     * 任务过期时间，单位秒
     */
    @JsonProperty("Expire")
    private int expire;
}
