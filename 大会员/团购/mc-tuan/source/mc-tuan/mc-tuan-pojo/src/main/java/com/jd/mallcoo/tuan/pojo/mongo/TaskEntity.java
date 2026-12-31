package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.task.TaskTimerConfig;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.UUID;

@Document(collection = "TaskEntity")
@Data
public class TaskEntity {
    /**
     * 主键
     */
    @Id
    private String id;
    /**
     * 主键
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 标识
     */
    @Field("RunId")
    private String runId;

    /**
     * 标识
     */
    @Field("InfoId")
    private String infoId;

    /**
     * 关键字
     */
    @Field("Key")
    private String key;

    /**
     * 上下文
     */
    @Field("Context")
    private Map<String, Object> context;

    /**
     * 运行时间
     */
    @Field("RunTime")
    private LocalDateTime runTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 过期时间
     */
    @Field("Expire")
    private int expire;

    /**
     * 重试间隔，单位秒
     */
    @Field("RetryInterval")
    private int retryInterval;

    /**
     * 重试次数
     */
    @Field("RetryCount")
    private int retryCount;

    /**
     * 是否过期
     */
    @Field("Expired")
    private boolean expired;

    @Field("Errors")
    private List<String> errors;

    @Field("Locked")
    private boolean locked;

    @Field("LockTime")
    private LocalDateTime lockTime;

    /**
     * 延迟时间毫秒数(降低task执行频率)
     */
    @Field("DelayMills")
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
            if (info.getCustomRunTime() != null && info.getCustomRunTime().isAfter(LocalDateTime.of(1,1,1,0,0))) {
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
