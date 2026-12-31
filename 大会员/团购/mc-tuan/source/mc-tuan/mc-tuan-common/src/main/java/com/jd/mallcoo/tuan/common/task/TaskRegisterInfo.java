package com.jd.mallcoo.tuan.common.task;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.function.Function;

@Data
public class TaskRegisterInfo {
    @JsonProperty("Key")
    private String key;

    @JsonProperty("TimerConfig")
    private TaskTimerConfig timerConfig;

    @JsonProperty("StorageConfig")
    private TaskStorageConfig storageConfig;

    @JsonProperty("Runner")
    public Function<TaskRunInfo, Boolean> runner;
}
