package com.jd.mallcoo.tuan.common.task;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 任务存储配置
 */
@Accessors(chain = true)
@Data
public class TaskStorageConfig {
    /**
     * 任务关键字
     */
    @JsonProperty("Key")
    private String key;

    /**
     * 存储实现类
     */
    @JsonProperty("StorageType")
    private String storageType;

    /**
     * 与其他任务隔离
     */
    @JsonProperty("Isolated")
    private boolean isolated;

    /**
     * 是否持久化
     */
    @JsonProperty("Durable")
    private boolean durable;
}
