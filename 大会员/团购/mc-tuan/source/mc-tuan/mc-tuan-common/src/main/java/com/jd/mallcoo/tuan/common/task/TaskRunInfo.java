package com.jd.mallcoo.tuan.common.task;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.UUID;

@Data
public class TaskRunInfo {
    /**
     * 标识
     */
    @JsonProperty("RunId")
    private String runId;

    /**
     * 标识
     */
    @JsonProperty("InfoId")
    private String infoId;

    /**
     * 关键字
     */
    @JsonProperty("Key")
    private String key;

    /**
     * 上下文
     */
    @JsonProperty("Context")
    private Map<String, Object> context;

    /**
     * 运行时间
     */
    @JsonProperty("RunTime")
    private LocalDateTime runTime;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 过期时间
     */
    @JsonProperty("Expire")
    private int expire;

    /**
     * 重试间隔，单位秒
     */
    @JsonProperty("RetryInterval")
    private int retryInterval;

    /**
     * 重试次数
     */
    @JsonProperty("RetryCount")
    private int retryCount;

    /**
     * 是否过期
     */
    @JsonProperty("Expired")
    private boolean expired;

    @JsonProperty("Errors")
    private List<String> errors;

    @JsonProperty("Locked")
    private boolean locked;

    @JsonProperty("LockTime")
    private LocalDateTime lockTime;

    /**
     * 延迟时间毫秒数(降低task执行频率)
     */
    @JsonProperty("DelayMills")
    private int delayMills;

    public void populate(TaskInfo info, TaskTimerConfig timerConfig) {
        if (info.getIsNeedGuid()) {
            runId = createGuidTaskId(info.getKey());
        } else {
            runId = createTaskId(info.getKey(), info.getId());
        }

        infoId = info.getId();
        key = info.getKey();
        retryInterval = timerConfig.getRetryInterval();
        createTime = LocalDateTime.now();
        context = info.getContext();
        expire = timerConfig.getExpire();
        delayMills = Math.max(info.getDelayMills(), 0);

        if (timerConfig.getDelay() > 0) {
            runTime = createTime.plusSeconds(timerConfig.getDelay());
        } else {
            if (info.getCustomRunTime() != null && info.getCustomRunTime().isAfter(TimeUtil.MinValue)) {
                runTime = info.getCustomRunTime();
            } else {
                runTime = createTime;
            }
        }
    }

    public static String createTaskId(String key, String infoId) {
        return String.format("%s_%s", key, infoId);
    }

    public static String createGuidTaskId(String key) {
        return String.format("%s_%s", key, UUID.randomUUID().toString().replace("-", ""));
    }

    public LocalDateTime getExpireTime() {
        if (expire > 0) {
            return createTime.plusSeconds(expire);
        }
        return null;
    }

    /**
     * 重试10次后失败
     */
    public boolean isExpire() {
        return retryCount > 10;
    }

    @Override
    public String toString() {
        StringBuilder contextStringBuilder = null;
        if (context != null) {
            contextStringBuilder = new StringBuilder();
            for (String key : context.keySet()) {
                contextStringBuilder.append(String.format("[%s,%s],", key, context.get(key)));
            }
        }
        String contextString = contextStringBuilder == null ? null : contextStringBuilder.toString();
        return String.format("RunId:%s,InfoId:%s,Key:%s,RunTime:%s,CreateTime:%s,Expire:%d,RetryInterval:%d,Context:%s",
                runId, infoId, key, runTime, createTime, expire, retryInterval, contextString);
    }
}
